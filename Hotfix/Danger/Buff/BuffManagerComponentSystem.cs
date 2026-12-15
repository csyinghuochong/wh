using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ET
{
    /// <summary>单位已在地图内且坐标实际变化时移除移动 Buff；出生、切图初始化坐标不触发。</summary>
    [Event]
    public class ChangePosition_RemoveBuff : AEventClass<EventType.ChangePosition>
    {
        protected override void Run(object changePosition)
        {
            EventType.ChangePosition args = (EventType.ChangePosition)changePosition;
            Unit unit = args.Unit;
            if (unit.Position == args.OldPos.Value || unit.GetComponent<AOIEntity>() == null)
            {
                return;
            }

            unit.GetComponent<BuffManagerComponent>()?.OnMove();
        }
    }

    [Timer(TimerType.BuffTimer)]
    public class BuffTimer : ATimer<BuffManagerComponent>
    {
        public override void Run(BuffManagerComponent self)
        {
            try
            {
                self.Check();
            }
            catch (Exception e)
            {
                Log.Error($"move timer error: {self.Id}\n{e}");
            }
        }
    }

    [ObjectSystem]
    public class BuffManagerComponentAwakeSystem : AwakeSystem<BuffManagerComponent>
    {
        public override void Awake(BuffManagerComponent self)
        {
            self.m_Buffs.Clear();
            self.IsInBattle = false;
            self.SceneType = self.DomainScene().GetComponent<MapComponent>().MapTypeEnum;
        }
    }

    [ObjectSystem]
    public class BuffManagerComponentDestroySystem : DestroySystem<BuffManagerComponent>
    {
        public override void Destroy(BuffManagerComponent self)
        {
            self.OnDispose();
        }
    }

    public static class BuffManagerComponentSystem
    {

        public static void OnDispose(this BuffManagerComponent self)
        {
            int buffcnt = self.m_Buffs.Count;
            for (int i = buffcnt - 1; i >= 0; i--)
            {
                Buff buffHandler = self.m_Buffs[i];
                ObjectPool.Instance.Recycle(buffHandler);
                self.m_Buffs.RemoveAt(i);
            }
            TimerComponent.Instance?.Remove(ref self.Timer);
        }

        public static void OnDeadRemoveBuffBy(this BuffManagerComponent self, long unitId)
        {
            self.MarkFinishedFromUnit(unitId);
            self.Check();
        }

        public static void OnRetreatRemoveBuff(this BuffManagerComponent self, long unitId)
        {
            self.MarkFinishedFromUnit(unitId);
            self.Check();
        }

        private static void MarkFinishedFromUnit(this BuffManagerComponent self, long unitId)
        {
            for (int i = 0; i < self.m_Buffs.Count; i++)
            {
                Buff buff = self.m_Buffs[i];
                if (buff.BuffState == BuffState.Finished)
                {
                    continue;
                }

                if (GetFromUnitId(buff) == unitId)
                {
                    buff.IsTimeEnd = false;
                    MarkInterrupt(buff);
                }
            }
        }

        private static void MarkInterrupt(Buff buff)
        {
            buff.BuffState = BuffState.Finished;
            buff.IsInterrupt = true;
        }

        private static long GetFromUnitId(Buff buff)
        {
            if (buff.TheUnitFrom != null)
            {
                return buff.TheUnitFrom.Id;
            }

            return buff.BuffData.UnitIdFrom;
        }

        /// <summary>先移出列表再 OnFinished。到期或 IsInterrupt 才放 Skill_Remove。</summary>
        private static void FinishAndRemoveBuff(this BuffManagerComponent self, Buff buffHandler, int index, bool notice)
        {
            int buffId = buffHandler.BuffData.BuffId;
            if (notice)
            {
                M2C_UnitBuffRemove m2C_UnitBuffUpdate = self.m2C_UnitBuffRemove;
                m2C_UnitBuffUpdate.UnitIdBelongTo = self.GetParent<Unit>().Id;
                m2C_UnitBuffUpdate.BuffID = buffHandler.MBuff.Id;
                MessageHelper.BroadcastBuff(self.GetParent<Unit>(), m2C_UnitBuffUpdate, buffHandler.MBuff, self.SceneType);
            }

            buffHandler.BuffState = BuffState.Finished;
            self.m_Buffs.RemoveAt(index);
            buffHandler.OnFinished(buffHandler.IsInterrupt);
            ObjectPool.Instance.Recycle(buffHandler);
            self.AddBuffRecord(0, buffId);
        }

        /// <summary>Id_Mutex / Group_Mutex。同 Id 由 Type_Add 处理。</summary>
        private static bool NeedMutexRemove(LDSkill_Battle_Buff incoming, LDSkill_Battle_Buff existing)
        {
            if (incoming.Id == existing.Id)
            {
                return false;
            }

            if (ContainsId(incoming.Id_Mutex, existing.Id) || ContainsId(existing.Id_Mutex, incoming.Id))
            {
                return true;
            }

            return StateTypeEnum.IdsOverlap(incoming.Group_Mutex, existing.Group)
                   || StateTypeEnum.IdsOverlap(existing.Group_Mutex, incoming.Group);
        }

        private static bool ContainsId(int[] ids, int id)
        {
            if (ids == null || id <= 0)
            {
                return false;
            }

            for (int i = 0; i < ids.Length; i++)
            {
                if (ids[i] == id)
                {
                    return true;
                }
            }

            return false;
        }

        public static void OnRemoveBuffItem(this BuffManagerComponent self, Buff buffHandler)
        {
            M2C_UnitBuffRemove m2C_UnitBuffUpdate = self.m2C_UnitBuffRemove;
            m2C_UnitBuffUpdate.UnitIdBelongTo = self.GetParent<Unit>().Id;
            m2C_UnitBuffUpdate.BuffID = buffHandler.MBuff.Id;
            MessageHelper.BroadcastBuff(self.GetParent<Unit>(), m2C_UnitBuffUpdate, buffHandler.MBuff, self.SceneType);

            buffHandler.BuffState = BuffState.Finished;
            buffHandler.OnFinished(true);
            int buffId = buffHandler.BuffData.BuffId;
            ObjectPool.Instance.Recycle(buffHandler);
            self.AddBuffRecord(0, buffId);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="self"></param>
        /// <param name="operate">1新增 0移除</param>
        /// <param name="buffHandler"></param>
        public static void AddBuffRecord(this BuffManagerComponent self, int operate, int buffId)
        {
            ////先屏蔽掉
            //if (buffId <= 0)
            //{
            //    return;
            //}
        }

        public static void OnRevive(this BuffManagerComponent self)
        {
            MapComponent mapComponent = self.DomainScene().GetComponent<MapComponent>();
        }

        /// <summary>死亡清除配置指定的 Buff 并执行消失技能，不执行时间结束技能；同时结束本次战斗状态。</summary>
        public static void OnDead(this BuffManagerComponent self, Unit attack)
        {
            self.IsInBattle = false;
            Unit unit = self.GetParent<Unit>();
            if (unit.Type == UnitType.Player)
            {
                unit.GetComponent<NumericComponent>().ApplyValue(NumericType.PlayerBattleEndTime, 0);
            }
            self.RemoveByCondition(config => config.Remove_Dead == 1);
        }

        /// <summary>实际移动时只清除 Remove_Move=1 的 Buff，不推进其他 Buff 的 Tick。</summary>
        public static void OnMove(this BuffManagerComponent self)
        {
            self.RemoveByCondition(config => config.Remove_Move == 1);
        }

        /// <summary>玩家攻击或受击后刷新 5 秒脱战时间；宠物、技能体的攻击归到主人，不修改怪物 AI 的战斗状态。</summary>
        public static void RefreshPlayerBattle(Unit source)
        {
            if (source == null || source.IsDisposed)
            {
                return;
            }

            Unit player = source.Type == UnitType.Player ? source : source.GetParent<UnitComponent>().Get(source.MasterId);
            if (player == null || player.IsDisposed || player.Type != UnitType.Player)
            {
                return;
            }

            NumericComponent numeric = player.GetComponent<NumericComponent>();
            if (numeric.GetAsInt(NumericType.Now_Dead) != 0)
            {
                return;
            }

            BuffManagerComponent buffs = player.GetComponent<BuffManagerComponent>();
            numeric.ApplyValue(NumericType.PlayerBattleEndTime, TimeHelper.ServerNow() + 5000);
            buffs.OnBattleEnter();
            buffs.AddTimer();
        }

        /// <summary>首次进战时移除对应 Buff；怪物由 AI 调用，玩家由攻击或受击触发。</summary>
        public static void OnBattleEnter(this BuffManagerComponent self)
        {
            if (self.IsInBattle)
            {
                return;
            }

            self.IsInBattle = true;
            self.RemoveByCondition(config => config.Remove_Battle_Enter == 1);
        }

        /// <summary>首次脱战时移除对应 Buff；怪物由 AI 调用，玩家在最后攻击或受击 5 秒后调用。</summary>
        public static void OnBattleLeave(this BuffManagerComponent self)
        {
            if (!self.IsInBattle)
            {
                return;
            }

            self.IsInBattle = false;
            Unit unit = self.GetParent<Unit>();
            if (unit.Type == UnitType.Player)
            {
                unit.GetComponent<NumericComponent>().ApplyValue(NumericType.PlayerBattleEndTime, 0);
            }
            self.RemoveByCondition(config => config.Remove_Battle_Leave == 1);
        }

        /// <summary>会话离线时按配置清除，保留的 Buff 继续沿用原计时。</summary>
        public static void OnLogout(this BuffManagerComponent self)
        {
            self.RemoveByCondition(config => config.Remove_Logout == 1);
        }

        private static void RemoveByCondition(this BuffManagerComponent self, Func<LDSkill_Battle_Buff, bool> condition)
        {
            if (self.m_Buffs.Count == 0)
            {
                return;
            }

            // 回调可能同步清除其它 Buff，快照实例标识，避免列表变化或对象池复用导致重复清除。
            var removals = self.m_Buffs.Where(buff => buff.BuffState != BuffState.Finished && condition(buff.MBuff)).Reverse()
                .Select(buff => (Buff: buff, InstanceId: buff.InstanceId)).ToArray();
            foreach (var removal in removals)
            {
                Buff buff = removal.Buff;
                int index = self.m_Buffs.IndexOf(buff);
                if (index < 0 || buff.InstanceId != removal.InstanceId)
                {
                    continue;
                }

                // 条件清除只触发 Skill_Remove，不冒充自然到期。
                buff.IsTimeEnd = false;
                MarkInterrupt(buff);
                self.FinishAndRemoveBuff(buff, index, true);
            }

            if (self.m_Buffs.Count == 0 && !(self.GetParent<Unit>().Type == UnitType.Player && self.IsInBattle))
            {
                TimerComponent.Instance.Remove(ref self.Timer);
            }
        }

        public static void BuffRemoveByUnit(this BuffManagerComponent self, long unitId, int buffId)
        {
            for (int i = 0; i < self.m_Buffs.Count; i++)
            {
                Buff buffHandler = self.m_Buffs[i];
                if (buffHandler.BuffState == BuffState.Finished || buffHandler.MBuff.Id != buffId)
                {
                    continue;
                }

                if (unitId == 0 || GetFromUnitId(buffHandler) == unitId)
                {
                    MarkInterrupt(buffHandler);
                }
            }
            self.Check();
        }


        public static void AddTimer(this BuffManagerComponent self)
        {
            if (self.Timer == 0)
            {
                self.Timer = TimerComponent.Instance.NewRepeatedTimer(100, TimerType.BuffTimer, self);
            }
        }


        /// <summary>先校验配置，缺失时打印并跳过；再处理互斥、新建或刷新 BUFF。新实例保存等级，延时刷新沿用原等级。</summary>
        public static bool BuffFactory(this BuffManagerComponent self, BuffData buffData, Unit from, Skill_TreeEditor skillHandler, bool notice = true, bool ignoreImmune = false, long intervalMs = 0, int buffLevel = 1, long delayMs = 0, long beginTime = 0)
        {
            if (buffLevel <= 0 || delayMs < 0)
            {
                return false;
            }

            if (buffData.BuffId <= 0)
            {
                Log.Error("buffData.BuffId <= 0");
                return false;
            }

            Unit unit = self.GetParent<Unit>();
            if (!LDSkill_Battle_BuffCategory.Instance.Contain(buffData.BuffId))
            {
                Console.WriteLine($"Buff config missing: buff={buffData.BuffId} skill={buffData.SkillId} target={unit.Id}, skip buff");
                return false;
            }

            buffData.Spellcaster = from.GetComponent<UnitInfoComponent>().UnitName;
            LDSkill_Battle_Buff ldSkillBuff = LDSkill_Battle_BuffCategory.Instance.Get(buffData.BuffId);
            if (!ignoreImmune && self.IsControlImmune(ldSkillBuff))
            {
                if (Log.IsDebugEnabled)
                {
                    Log.Debug($"IsControlImmune unit={unit.Id} buff={ldSkillBuff.Id}");
                }
                return false;
            }

            List<Buff> nowAllBuffList = self.m_Buffs;
            for (int i = nowAllBuffList.Count - 1; i >= 0; i--)
            {
                Buff oldBuff = nowAllBuffList[i];
                if (oldBuff.BuffState == BuffState.Finished)
                {
                    continue;
                }

                if (NeedMutexRemove(ldSkillBuff, oldBuff.MBuff))
                {
                    MarkInterrupt(oldBuff);
                }
            }

            int addType = ldSkillBuff.Type_Add;
            int addParam = ldSkillBuff.Type_Add_Param;
            if (addType == BuffAddType.Coexist_3 && addParam > 0)
            {
                self.MarkSameIdBuffs(ldSkillBuff.Id, addParam - 1);
            }

            self.Check();

            Buff buffHandler = null;
            int operateType = 1;
            if (beginTime <= 0)
            {
                beginTime = TimeHelper.ServerNow();
            }

            switch (addType)
            {
                case BuffAddType.Stack_1:
                    buffHandler = self.FindSameIdBuff(ldSkillBuff.Id);
                    if (buffHandler == null)
                    {
                        buffHandler = self.AddNewBuff(buffData, from, skillHandler, ldSkillBuff, intervalMs, buffLevel, delayMs, beginTime);
                        break;
                    }

                    // 达到上限不再加层或执行加层效果，避免刷新技能重复累加属性。
                    if (buffHandler.BuffData.StackCount == int.MaxValue
                        || (addParam > 0 && buffHandler.BuffData.StackCount >= addParam))
                    {
                        return true;
                    }

                    buffHandler.BuffData.StackCount++;
                    buffHandler.BuffEndTime = buffData.BuffEndTime;
                    buffHandler.BuffData.BuffEndTime = buffData.BuffEndTime;
                    // 只更新到期时间；原来源、等级、数据及延时/周期触发进度继续沿用。
                    if (!buffHandler.ExecuteBuffSkill(ldSkillBuff.Skill_Refresh))
                    {
                        return true;
                    }
                    operateType = 4;
                    break;
                case BuffAddType.Replace_0:
                case BuffAddType.Extend_2:
                    buffHandler = self.FindSameIdBuff(ldSkillBuff.Id);
                    if (buffHandler != null)
                    {
                        long instanceId = buffHandler.InstanceId;
                        self.RefreshBuff(buffHandler, buffData, from, ldSkillBuff, intervalMs, delayMs, beginTime);
                        if (buffHandler.InstanceId != instanceId)
                        {
                            return true;
                        }
                        operateType = 3;
                    }
                    else
                    {
                        buffHandler = self.AddNewBuff(buffData, from, skillHandler, ldSkillBuff, intervalMs, buffLevel, delayMs, beginTime);
                    }
                    break;
                default:
                    buffHandler = self.AddNewBuff(buffData, from, skillHandler, ldSkillBuff, intervalMs, buffLevel, delayMs, beginTime);
   
                    break;
            }

            // Init/零延迟技能可能已经移除本实例，不再广播失效实例的添加消息。
            if (buffHandler == null || buffHandler.IsDisposed || buffHandler.BuffState == BuffState.Finished
                || !self.m_Buffs.Contains(buffHandler))
            {
                return true;
            }

            if (notice)
            {
                M2C_UnitBuffUpdate m2C_UnitBuffUpdate = self.m2C_UnitBuffUpdate;
                m2C_UnitBuffUpdate.UnitIdBelongTo = unit.Id;
                m2C_UnitBuffUpdate.BuffID = ldSkillBuff.Id;
                m2C_UnitBuffUpdate.BuffOperateType = operateType;
                m2C_UnitBuffUpdate.BuffEndTime = buffHandler.BuffEndTime;
                m2C_UnitBuffUpdate.StackCount = buffHandler.BuffData.StackCount;
                m2C_UnitBuffUpdate.TargetPostion.Clear();
                m2C_UnitBuffUpdate.TargetPostion.Add(buffHandler.TargetPosition.x);
                m2C_UnitBuffUpdate.TargetPostion.Add(buffHandler.TargetPosition.y);
                m2C_UnitBuffUpdate.TargetPostion.Add(buffHandler.TargetPosition.z);
                m2C_UnitBuffUpdate.Spellcaster = from.GetComponent<UnitInfoComponent>().UnitName;
                m2C_UnitBuffUpdate.UnitType = from.Type;
                m2C_UnitBuffUpdate.UnitConfigId = from.ConfigId;
                m2C_UnitBuffUpdate.SkillId = buffData.SkillId;
                m2C_UnitBuffUpdate.UnitIdFrom = from.Id;
                if (unit.GetComponent<AOIEntity>() == null)
                {
                    Log.Error($"unit.GetComponent<AOIEntity>() == null  {unit.Type} {unit.ConfigId}  {unit.Id}  {unit.IsDisposed}");
                    return true;
                }
                MessageHelper.BroadcastBuff(unit, m2C_UnitBuffUpdate, ldSkillBuff, self.SceneType);
            }

            return true;
        }

        private static Buff AddNewBuff(this BuffManagerComponent self, BuffData buffData, Unit from, Skill_TreeEditor skillHandler, LDSkill_Battle_Buff ldSkillBuff, long intervalMs, int buffLevel, long delayMs, long beginTime)
        {
            Buff buffHandler = self.AddChild<Buff>();
            buffHandler.BuffLevel = buffLevel;
            self.m_Buffs.Insert(0, buffHandler);
            buffHandler.OnInit(buffData, from, skillHandler, intervalMs, delayMs, beginTime);
            self.AddTimer();
            self.AddBuffRecord(1, buffHandler.BuffData.BuffId);
            if (!buffHandler.ExecuteBuffSkill(ldSkillBuff.Skill_Init))
            {
                return null;
            }

            long instanceId = buffHandler.InstanceId;
            buffHandler.OnUpdate();
            if (buffHandler.InstanceId != instanceId || buffHandler.IsDisposed)
            {
                return null;
            }
            return buffHandler;
        }

        private static void RefreshBuff(this BuffManagerComponent self, Buff buffHandler, BuffData buffData, Unit from, LDSkill_Battle_Buff ldSkillBuff, long intervalMs, long delayMs, long beginTime)
        {
            buffData.StackCount = buffHandler.BuffData.StackCount;
            buffHandler.BuffData = buffData;
            buffHandler.TheUnitFrom = from;
            buffHandler.BeginTime = beginTime;
            buffHandler.IsTimeEnd = false;
            buffHandler.IsInterrupt = false;
            buffHandler.IsTrigger = false;
            buffHandler.InterValTime = intervalMs;
            buffHandler.DelayTriggerTime = buffHandler.BeginTime + delayMs;
            buffHandler.InterValTimeBegin = buffHandler.DelayTriggerTime + (intervalMs > 0 ? intervalMs : 0);
            if (ldSkillBuff.Type_Add == BuffAddType.Replace_0 || buffData.BuffEndTime > 0)
            {
                buffHandler.BuffEndTime = buffData.BuffEndTime;
            }
            // 替换和延长复用原实例，不重放附加技能或覆盖原等级，保证恢复公式与首次附加一致。
            if (buffHandler.ExecuteBuffSkill(ldSkillBuff.Skill_Refresh))
            {
                buffHandler.OnUpdate();
            }
        }

        public static Buff FindSameIdBuff(this BuffManagerComponent self, int buffId)
        {
            for (int i = 0; i < self.m_Buffs.Count; i++)
            {
                Buff buff = self.m_Buffs[i];
                if (buff.BuffState != BuffState.Finished && buff.MBuff.Id == buffId)
                {
                    return buff;
                }
            }

            return null;
        }

        private static void MarkSameIdBuffs(this BuffManagerComponent self, int buffId, int keep)
        {
            int remain = 0;
            for (int i = 0; i < self.m_Buffs.Count; i++)
            {
                Buff buff = self.m_Buffs[i];
                if (buff.BuffState != BuffState.Finished && buff.MBuff.Id == buffId)
                {
                    remain++;
                }
            }

            for (int i = self.m_Buffs.Count - 1; i >= 0 && remain > keep; i--)
            {
                Buff buff = self.m_Buffs[i];
                if (buff.BuffState == BuffState.Finished || buff.MBuff.Id != buffId)
                {
                    continue;
                }

                buff.BuffState = BuffState.Finished;
                buff.IsInterrupt = true;
                remain--;
            }
        }



        public static bool IsSkillImmune(this BuffManagerComponent self, int skillid)
        {
            int buffcnt = self.m_Buffs.Count;
            for (int i = 0; i < buffcnt; i++)
            {
               
            }


            return false;
        }

        /// <summary>
        /// Immune_Group 对上 Group：整条 buff 加不上。
        /// Immune 只挡状态；Control 全部被免疫才整条加不上。
        /// </summary>
        public static bool IsControlImmune(this BuffManagerComponent self, LDSkill_Battle_Buff incoming)
        {
            if (incoming == null)
            {
                return false;
            }

            int buffcnt = self.m_Buffs.Count;
            bool hasGroup = incoming.Group != null && incoming.Group.Length > 0;
            if (hasGroup)
            {
                for (int i = 0; i < buffcnt; i++)
                {
                    Buff buff = self.m_Buffs[i];
                    if (buff == null || buff.BuffState == BuffState.Finished || buff.MBuff == null)
                    {
                        continue;
                    }

                    if (StateTypeEnum.IdsOverlap(buff.MBuff.Immune_Group, incoming.Group))
                    {
                        return true;
                    }
                }
            }

            return self.IsAllControlImmune(incoming.Control);
        }

        public static bool HasImmuneId(this BuffManagerComponent self, int id)
        {
            if (id <= 0)
            {
                return false;
            }

            int buffcnt = self.m_Buffs.Count;
            for (int i = 0; i < buffcnt; i++)
            {
                Buff buff = self.m_Buffs[i];
                if (buff == null || buff.BuffState == BuffState.Finished)
                {
                    continue;
                }

                int[] immune = buff.MBuff?.Immune;
                if (immune == null)
                {
                    continue;
                }

                for (int j = 0; j < immune.Length; j++)
                {
                    if (immune[j] == id)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        public static bool IsAllControlImmune(this BuffManagerComponent self, int[] control)
        {
            if (control == null || control.Length == 0)
            {
                return false;
            }

            bool any = false;
            for (int i = 0; i < control.Length; i++)
            {
                int id = control[i];
                if (id <= 0)
                {
                    continue;
                }

                any = true;
                if (!self.HasImmuneId(id))
                {
                    return false;
                }
            }

            return any;
        }

        public static long GetActiveImmuneMask(this BuffManagerComponent self)
        {
            long mask = 0;
            int buffcnt = self.m_Buffs.Count;
            for (int i = 0; i < buffcnt; i++)
            {
                Buff buff = self.m_Buffs[i];
                if (buff == null || buff.BuffState == BuffState.Finished)
                {
                    continue;
                }

                mask |= StateTypeEnum.FromControl(buff.MBuff?.Immune);
            }

            return mask;
        }

        public static int GetBuffNumber(this BuffManagerComponent self, int buffId)
        {
            int number = 0;
            int buffcnt = self.m_Buffs.Count;
            for (int i = buffcnt - 1; i >= 0; i--)
            {
                Buff buff = self.m_Buffs[i];
                if (buff.BuffState != BuffState.Finished && buff.BuffData.BuffId == buffId)
                {
                    number += buff.BuffData.StackCount;
                }
            }
            return number;
        }

        public static bool HaveBuff(this BuffManagerComponent self, int buffId)
        {
            return self.GetBuffNumber(buffId) > 0;
        }

        public static int GetBuffSourceNumber(this BuffManagerComponent self, long formId, int buffId)
        {
            int buffnumber = 0;
            int bufflist = self.m_Buffs.Count;

            for (int i = bufflist - 1; i >= 0; i--)
            {
                Buff buff = self.m_Buffs[i];
                if (buff.BuffState == BuffState.Finished || buff.BuffData.BuffId != buffId)
                {
                    continue;
                }
                if (formId != 0 && formId != GetFromUnitId(buff))
                {
                    continue;
                }
                buffnumber += buff.BuffData.StackCount;
            }
            return buffnumber;
        }

        /// <summary>先更新再结束；触发技能可能移动并同步移除 Buff，只继续处理仍在列表中的原实例。</summary>
        public static void Check(this BuffManagerComponent self)
        {
            // 先结算玩家脱战，再推进 Buff；无 Buff 的战斗玩家也保留计时，怪物仍由 AI 决定脱战。
            Unit unit = self.GetParent<Unit>();
            if (unit.Type == UnitType.Player && self.IsInBattle
                && unit.GetComponent<NumericComponent>().GetAsLong(NumericType.PlayerBattleEndTime) <= TimeHelper.ServerNow())
            {
                self.OnBattleLeave();
            }

            int buffcnt = self.m_Buffs.Count;
            for (int i = buffcnt - 1; i >= 0; i--)
            {
                if (i >= self.m_Buffs.Count)
                {
                    continue;
                }

                Buff buffHandler = self.m_Buffs[i];
                long instanceId = buffHandler.InstanceId;
                if (buffHandler.BuffState != BuffState.Finished)
                {
                    buffHandler.OnUpdate();
                }

                if (self.m_Buffs.Count == 0)
                {
                    break;
                }
                if (self.IsDisposed)
                {
                    return;
                }

                if (buffHandler.InstanceId != instanceId || buffHandler.BuffState != BuffState.Finished)
                {
                    continue;
                }

                int index = i < self.m_Buffs.Count && self.m_Buffs[i] == buffHandler ? i : self.m_Buffs.IndexOf(buffHandler);
                if (index >= 0)
                {
                    self.FinishAndRemoveBuff(buffHandler, index, true);
                }
            }
            if (self.m_Buffs.Count == 0 && !(unit.Type == UnitType.Player && self.IsInBattle))
            {
                TimerComponent.Instance?.Remove(ref self.Timer);
            }
        }

        public static List<IntStringPair> GetMessageBuff(this BuffManagerComponent self)
        {
            List<IntStringPair> Buffs = new List<IntStringPair>();
            for (int i = 0; i < self.m_Buffs.Count; i++)
            {
                Buff buffHandler = self.m_Buffs[i];
                LDSkill_Battle_Buff ldSkillBuff = buffHandler.MBuff;
                if (ldSkillBuff == null)
                {
                    continue;
                }
                Buffs.Add(new IntStringPair()
                {
                    KeyId = ldSkillBuff.Id,
                    Value = $"{buffHandler.BuffData.SkillId}_{buffHandler.BuffData.Spellcaster}",
                    Value2 = $"{buffHandler.BuffEndTime}_{buffHandler.BuffData.StackCount}"
                }); ;
            }
            return Buffs;
        }

        /// <summary>保存后暂停计时；源 Buff 保留到传送成功销毁，失败时仍可恢复原实例。</summary>
        public static void BeforeTransfer(this BuffManagerComponent self, int transfer)
        {
            self.SaveBuffs(transfer == 1);
            TimerComponent.Instance.Remove(ref self.Timer);
        }

        /// <summary>保存原实例和触发时刻；切图清除延后至目标提交成功执行，源角色保留以供失败回滚。</summary>
        public static void SaveBuffs(this BuffManagerComponent self, bool changeScene)
        {
            Unit unit = self.GetParent<Unit>();
            if (unit.Type != UnitType.Player)
            {
                return;
            }
            RoleInfoComponentServer unitInfoComponentServer = unit.GetComponent<RoleInfoComponentServer>();
            unitInfoComponentServer.Buffs.Clear();
            for (int i = 0; i < self.m_Buffs.Count; i++)
            {
                Buff buffHandler = self.m_Buffs[i];
                if (buffHandler.BuffState == BuffState.Finished
                    || (!changeScene && buffHandler.MBuff.Remove_Logout == 1))
                {
                    continue;
                }

                BuffData data = buffHandler.BuffData;
                data.BuffEndTime = buffHandler.BuffEndTime;
                unitInfoComponentServer.Buffs.Add(new BuffTransferData
                {
                    BuffId = data.BuffId,
                    BuffLevel = buffHandler.BuffLevel,
                    StackCount = data.StackCount,
                    SkillId = data.SkillId,
                    UnitIdFrom = data.UnitIdFrom,
                    Spellcaster = data.Spellcaster,
                    BuffEndTime = data.BuffEndTime,
                    BeginTime = buffHandler.BeginTime,
                    InterValTime = buffHandler.InterValTime,
                    InterValTimeBegin = buffHandler.InterValTimeBegin,
                    DelayTriggerTime = buffHandler.DelayTriggerTime,
                    CustomData = (string[])buffHandler.CustomData.Clone(),
                    RemoveOnRestore = changeScene && buffHandler.MBuff.Remove_ChangeScene == 1,
                });
            }
        }

        /// <summary>传送提交成功后恢复实例；切图、安全区及恢复时已过期的实例执行消失技能，不重放初始化或时间结束技能。</summary>
        public static void RestoreBuffs(this BuffManagerComponent self)
        {
            Unit unit = self.GetParent<Unit>();
            RoleInfoComponentServer roleInfo = unit.GetComponent<RoleInfoComponentServer>();
            long now = TimeHelper.ServerNow();
            // 切图沿用数值组件携带的脱战期限，不重新触发进战移除。
            self.IsInBattle = unit.GetComponent<NumericComponent>().GetAsLong(NumericType.PlayerBattleEndTime) > now;
            foreach (BuffTransferData saved in roleInfo.Buffs)
            {
                BuffData data = new BuffData
                {
                    BuffId = saved.BuffId,
                    SkillId = saved.SkillId,
                    UnitIdFrom = saved.UnitIdFrom,
                    Spellcaster = saved.Spellcaster,
                    BuffEndTime = saved.BuffEndTime,
                    StackCount = saved.StackCount,
                };
                LDSkill_Battle_Buff config = LDSkill_Battle_BuffCategory.Instance.Get(data.BuffId);
                Buff buff = self.AddChild<Buff>();
                buff.BuffData = data;
                buff.BuffLevel = saved.BuffLevel;
                buff.MBuff = config;
                buff.TheUnitFrom = unit.GetParent<UnitComponent>().Get(data.UnitIdFrom);
                buff.BuffEndTime = data.BuffEndTime;
                buff.BeginTime = saved.BeginTime;
                buff.InterValTime = saved.InterValTime;
                buff.InterValTimeBegin = saved.InterValTimeBegin;
                buff.DelayTriggerTime = saved.DelayTriggerTime;
                Array.Copy(saved.CustomData, buff.CustomData, buff.CustomData.Length);
                buff.IsTimeEnd = false;
                buff.IsInterrupt = saved.RemoveOnRestore || (data.BuffEndTime > 0 && data.BuffEndTime <= now)
                    || (self.SceneType == MapTypeEnum.MainCityScene && config.Remove_SafeArea == 1);
                // 待清除实例不能被其它消失技能刷新复用；回调新加的同 ID Buff 应按新实例处理。
                buff.BuffState = buff.IsInterrupt ? BuffState.Finished : BuffState.Running;
                buff.IsTrigger = false;
                buff.IsExecutingTrigger = false;
                self.m_Buffs.Add(buff);
            }

            roleInfo.Buffs.Clear();
            // 先建好全部实例，避免移除技能增删 Buff 时影响快照恢复；源角色未提交时不执行这些回调。
            var restoredBuffs = self.m_Buffs.Select(buff => (Buff: buff, InstanceId: buff.InstanceId)).ToArray();
            foreach (var removal in restoredBuffs.Where(restored => restored.Buff.IsInterrupt))
            {
                int index = self.m_Buffs.IndexOf(removal.Buff);
                if (index >= 0 && removal.Buff.InstanceId == removal.InstanceId)
                {
                    self.FinishAndRemoveBuff(removal.Buff, index, false);
                }
            }

            // 只对恢复后仍存活的原实例补控制状态，新建 Buff 已由初始化入口处理。
            foreach (var restored in restoredBuffs)
            {
                if (restored.Buff.InstanceId == restored.InstanceId && self.m_Buffs.Contains(restored.Buff))
                {
                    restored.Buff.ApplyBuffControl();
                }
            }

            if (self.m_Buffs.Count > 0 || self.IsInBattle)
            {
                self.AddTimer();
            }
        }
    }
}
