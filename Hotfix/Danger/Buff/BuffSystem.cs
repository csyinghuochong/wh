using System.Collections.Generic;
using UnityEngine;

namespace ET
{
    /// <summary>
    /// 属性类Buff
    /// </summary>
    public static class BuffSystem 
    {
      


        public static void OnInit(this Buff self,BuffData buffData, Unit theUnitFrom, Skill_TreeEditor skillHandler = null, long intervalMs = 0, long delayMs = 0, long beginTime = 0)
        {
            self.OnBaseBuffInit(buffData, theUnitFrom, intervalMs, delayMs, beginTime);
        }

        public static void OnBaseBuffInit(this Buff self, BuffData buffData, Unit theUnitFrom, long intervalMs = 0, long delayMs = 0, long beginTime = 0)
        {
            System.Array.Clear(self.CustomData, 0, self.CustomData.Length);
            self.PassTime = 0;
            self.IsTrigger = false;
            self.IsExecutingTrigger = false;
            self.IsTimeEnd = false;
            self.IsInterrupt = false;
            buffData.StackCount = 1;
            self.BuffData = buffData;
            self.TheUnitFrom = theUnitFrom;
            self.BuffState = BuffState.Running;
            self.BeginTime = beginTime > 0 ? beginTime : TimeHelper.ServerNow();
            self.MBuff = LDSkill_Battle_BuffCategory.Instance.Get(buffData.BuffId);
            self.BuffEndTime = buffData.BuffEndTime;
            self.InterValTime = intervalMs;
            // Init 不延后；Delay 到点执行一次，周期作用从 Delay 后再等待一个间隔。
            self.DelayTriggerTime = self.BeginTime + delayMs;
            self.InterValTimeBegin = self.DelayTriggerTime + (self.InterValTime > 0 ? self.InterValTime : 0);
            self.ApplyBuffControl();
        }

        /// <summary>
        /// 返回毫秒
        /// </summary>
        /// <param name="theUnitBelongto"></param>
        /// <param name="skillBuffConfig"></param>
        /// <returns></returns>
        public static int CheckBuffTime(this Buff self, Unit theUnitBelongto, LDSkill_Battle_Buff ldSkillBuff)
        {

            return 0;
        }


        /// <summary>先处理一次延时技能，再推进周期技能，最后判断到期；回调前先更新触发标记，禁止同步重入重复执行。</summary>
        public static void OnUpdate(this Buff self)
        {
            if (self.BuffState == BuffState.Finished || self.IsExecutingTrigger)
            {
                return;
            }

            NumericComponent heroCom = self.TheUnitBelongto.GetComponent<NumericComponent>();
            if (heroCom == null)
            {
                Log.Warning("RoleBuff_Attribute.heroCom == null");
                self.BuffState = BuffState.Finished;
                return;
            }

            long serverTime = TimeHelper.ServerNow();
            self.PassTime = serverTime - self.BeginTime;

            if (self.DelayTriggerTime > 0 && self.DelayTriggerTime <= serverTime)
            {
                self.DelayTriggerTime = 0;
                if (self.MBuff.Skill_Delay > 0 && !self.ExecuteBuffSkill(self.MBuff.Skill_Delay, self.BuffData.StackCount))
                {
                    return;
                }
                if (self.DelayTriggerTime > 0)
                {
                    return;
                }
            }

            // 到点打一发 Trigger；定时器 100ms，一次只跳一格
            if (self.InterValTime > 0 && self.MBuff != null && self.MBuff.Skill_Trigger > 0)
            {
                long endTime = self.BuffEndTime > 0 ? self.BuffEndTime : long.MaxValue;
                if (self.InterValTimeBegin <= serverTime && self.InterValTimeBegin <= endTime)
                {
                    self.InterValTimeBegin += self.InterValTime;
                    if (!self.ExecuteBuffSkill(self.MBuff.Skill_Trigger, self.BuffData.StackCount))
                    {
                        return;
                    }
                }
            }

            if (self.BuffEndTime > 0 && serverTime >= self.BuffEndTime)
            {
                self.IsTimeEnd = true;
                self.BuffState = BuffState.Finished;
            }
        }

        /// <summary>次数在进入回调前确定；延时和周期按层数执行，期间移除或结束原实例则停止余下层，禁止重入同一 Tick。</summary>
        public static bool ExecuteBuffSkill(this Buff self, int skillId, int count = 1)
        {
            long instanceId = self.InstanceId;
            bool wasExecuting = self.IsExecutingTrigger;
            self.IsExecutingTrigger = true;
            try
            {
                for (int i = 0; i < count; i++)
                {
                    SkillManagerComponentSystem.ExecuteLinkedSkill(skillId, self.TheUnitFrom, self.TheUnitBelongto,
                        isBuffSkill: true, skillLevel: self.BuffLevel);
                    if (self.InstanceId != instanceId || self.IsDisposed || self.TheUnitBelongto == null
                        || self.TheUnitBelongto.IsDisposed || self.BuffState == BuffState.Finished)
                    {
                        return false;
                    }
                }
            }
            finally
            {
                if (self.InstanceId == instanceId)
                {
                    self.IsExecutingTrigger = wasExecuting;
                }
            }

            return self.InstanceId == instanceId && !self.IsDisposed && self.TheUnitBelongto != null
                && !self.TheUnitBelongto.IsDisposed && self.BuffState != BuffState.Finished;
        }

        /// <param name="interrupt">实际移除且需要消失技能时为 true；编辑器禁用消失技能时为 false。自然到期另看 IsTimeEnd。</param>
        public static void OnFinished(this Buff self, bool interrupt = false)
        {
            self.RemoveBuffControl();
            if (self.MBuff == null)
            {
                return;
            }

            // 每层先执行时间结束，再撤销该层；实例已从列表移出，回调新增同 ID Buff 不影响本次结算层数。
            int count = self.BuffData.StackCount;
            for (int i = 0; i < count; i++)
            {
                if (self.TheUnitBelongto == null || self.TheUnitBelongto.IsDisposed)
                {
                    return;
                }
                if (self.IsTimeEnd && self.MBuff.Skill_TimeEnd > 0)
                {
                    SkillManagerComponentSystem.ExecuteLinkedSkill(self.MBuff.Skill_TimeEnd, self.TheUnitFrom, self.TheUnitBelongto, isBuffSkill: true, skillLevel: self.BuffLevel);
                }

                // 自然到期和按配置清除都执行消失技能；编辑器显式禁用时跳过。
                if ((self.IsTimeEnd || interrupt) && self.MBuff.Skill_Remove > 0 && !self.TheUnitBelongto.IsDisposed)
                {
                    SkillManagerComponentSystem.ExecuteLinkedSkill(self.MBuff.Skill_Remove, self.TheUnitFrom, self.TheUnitBelongto, isBuffSkill: true, skillLevel: self.BuffLevel);
                }
            }
        }

        public static void ApplyBuffControl(this Buff self)
        {
            long mask = StateTypeEnum.FromControl(self.MBuff?.Control);
            if (mask == 0)
            {
                return;
            }

            BuffManagerComponent buffManager = self.TheUnitBelongto?.GetComponent<BuffManagerComponent>();
            long immune = buffManager?.GetActiveImmuneMask() ?? 0;
            mask &= ~immune;
            if (mask == 0)
            {
                return;
            }

            if (Log.IsDebugEnabled)
            {
                long remain = self.BuffEndTime - TimeHelper.ServerNow();
                Log.Debug($"ApplyBuffControl unit={self.TheUnitBelongto.Id} buff={self.BuffData.BuffId} mask={mask} remainMs={remain}");
            }

            self.TheUnitBelongto?.GetComponent<StateComponent>()?.StateTypeAdd(mask);
        }

        public static void RemoveBuffControl(this Buff self)
        {
            long mask = StateTypeEnum.FromControl(self.MBuff?.Control);
            if (mask == 0 || self.TheUnitBelongto == null)
            {
                return;
            }

            long still = 0;
            BuffManagerComponent buffManager = self.TheUnitBelongto.GetComponent<BuffManagerComponent>();
            if (buffManager != null)
            {
                for (int i = 0; i < buffManager.m_Buffs.Count; i++)
                {
                    Buff other = buffManager.m_Buffs[i];
                    if (other == null || other.Id == self.Id)
                    {
                        continue;
                    }

                    still |= StateTypeEnum.FromControl(other.MBuff?.Control);
                }
            }

            long remove = mask & ~still;
            if (remove != 0)
            {
                if (Log.IsDebugEnabled)
                {
                    Log.Debug($"RemoveBuffControl unit={self.TheUnitBelongto.Id} buff={self.BuffData.BuffId} remove={remove} still={still}");
                }
                self.TheUnitBelongto.GetComponent<StateComponent>()?.StateTypeRemove(remove);
            }
        }
    }
}
