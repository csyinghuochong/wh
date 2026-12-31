using System.Collections.Generic;
using UnityEngine;

namespace ET
{
    public static class Skill_TreeEditorSystem
    {
        /// <summary>以服务端创建时间为起点，Time_1（秒）确定首次生效门槛，Time_3 确定生命周期。</summary>
        public static void OnInit(this Skill_TreeEditor self, SkillInfo skillcmd, Unit theUnitFrom)
        {
            self.SkillInfo = skillcmd;
            self.HurtIds.Clear();
            self.SweepPath.Clear();
            self.LdSkillConf = LDSkill_BattleCategory.Instance.Get(skillcmd.RealSkillID);
            self.TheUnitFrom = theUnitFrom;
            self.SkillState = SkillState.Running;
            self.SkillBeginTime = TimeHelper.ServerNow();
            self.treeLogicExecuted = false;
            self.PendingSkillCD = false;
            self.GuideIntervalMs = 0;

            LDSkill_Battle ldSkill = self.LdSkillConf;
            double firstDelay = ldSkill.Time_1;
            if (firstDelay < 0)
            {
                firstDelay = 0;
            }

            self.SkillExcuteHurtTime = self.SkillBeginTime + (long)(1000 * firstDelay);

            double endSec = ldSkill.Time_3 > 0 ? ldSkill.Time_3 : 1;
            self.SkillEndTime = self.SkillBeginTime + (long)(1000 * endSec);

            // 引导从 Time_1 开始跳伤，持续 Skill_Time，包含结束时刻；Time_3 不截断最后一跳。
            long guideIntervalMs = 0;
            if (ldSkill.Type1 == SkillTypeEnum.SkillTypeGuide_3 && ldSkill.Time_Interval > 0 && ldSkill.Skill_Time > 0)
            {
                guideIntervalMs = (long)(1000 * ldSkill.Time_Interval);
            }

            if (guideIntervalMs > 0)
            {
                self.GuideIntervalMs = guideIntervalMs;
                long guideEndTime = self.SkillExcuteHurtTime + (long)(1000 * ldSkill.Skill_Time);
                if (self.SkillEndTime < guideEndTime)
                {
                    self.SkillEndTime = guideEndTime;
                }
            }

            self.ActionPosition = new Vector3(skillcmd.PosX, skillcmd.PosY, skillcmd.PosZ);
            self.ICheckShape = self.CreateCheckShape(self.SkillInfo.TargetAngle);

            //if (SkillDispatcherComponent.EnableSkillTimingLog && ldSkill.Id == 1001 && (Options.Instance.Console == 1 || Log.IsDebugEnabled))
            //{
            //    Log.Console($"[技能计时][服务端][开始] 时间={TimeHelper.DateTimeNow():HH:mm:ss.fff} skill={ldSkill.Id} caster={theUnitFrom.Id} target={skillcmd.TargetID}");
            //}
        }

        /// <summary>已结束或打断的技能不再执行；到达 Time_1 先启动一次个人 CD，再推进子弹、技能树或引导跳伤。</summary>
        public static void OnUpdate(this Skill_TreeEditor self)
        {
            if (self.SkillState == SkillState.Finished)
            {
                return;
            }

            long serverNow = TimeHelper.ServerNow();
            if (self.TheUnitFrom == null || self.TheUnitFrom.IsDisposed)
            {
                self.SetSkillState(SkillState.Finished);
                return;
            }

            if (self.PendingSkillCD && serverNow >= self.SkillBeginTime + (long)(1000 * System.Math.Max(0, self.LdSkillConf.Time_1)))
            {
                self.PendingSkillCD = false;
                self.TheUnitFrom.GetComponent<SkillManagerComponent>().AddSkillCD(self.SkillInfo.SkillID, self.LdSkillConf, true);
            }

            if (self.GuideIntervalMs > 0)
            {
                self.UpdateGuideHurt(serverNow);
                return;
            }

            if (serverNow >= self.SkillEndTime)
            {
                self.SetSkillState(SkillState.Finished);
                return;
            }

            if (serverNow < self.SkillExcuteHurtTime)
            {
                return;
            }

            SkillInfo skillInfo = self.SkillInfo;
            self.treeLogicExecuted = false;
            self.ExecuteSkillTreeOnce();
            // 执行中可能死亡清场并将实例还池；不能覆盖回收后新施法的时间和状态。
            if (self.SkillInfo != skillInfo)
            {
                return;
            }
            self.treeLogicExecuted = true;
            self.SkillExcuteHurtTime = self.SkillEndTime;
        }

        /// <summary>引导在 Time_1 到 Time_1 + Skill_Time 内按间隔执行技能树，生命周期至少保留到 Time_3。</summary>
        static void UpdateGuideHurt(this Skill_TreeEditor self, long serverNow)
        {
            long guideEndTime = self.SkillBeginTime + (long)(1000 * System.Math.Max(0, self.LdSkillConf.Time_1))
                    + (long)(1000 * self.LdSkillConf.Skill_Time);
            if (self.SkillExcuteHurtTime > guideEndTime)
            {
                if (serverNow >= self.SkillEndTime)
                {
                    self.SetSkillState(SkillState.Finished);
                }
                return;
            }

            if (serverNow < self.SkillExcuteHurtTime)
            {
                return;
            }

            SkillInfo skillInfo = self.SkillInfo;
            self.treeLogicExecuted = false;
            self.ExecuteSkillTreeOnce();
            if (self.SkillInfo != skillInfo)
            {
                return;
            }
            self.treeLogicExecuted = true;
            self.SkillExcuteHurtTime += self.GuideIntervalMs;
            if (self.SkillExcuteHurtTime > guideEndTime && serverNow >= self.SkillEndTime)
            {
                self.SetSkillState(SkillState.Finished);
            }
        }

        static void ExecuteSkillTreeOnce(this Skill_TreeEditor self)
        {
            //if (SkillDispatcherComponent.EnableSkillTimingLog && self.LdSkillConf.Id == 1001 && (Options.Instance.Console == 1 || Log.IsDebugEnabled))
            //{
            //    Log.Console($"[技能计时][服务端][触发] 时间={TimeHelper.DateTimeNow():HH:mm:ss.fff} skill={self.LdSkillConf.Id} caster={self.TheUnitFrom.Id} target={self.SkillInfo.TargetID}");
            //}

            if (LDSkillHelper.IsBulletSkill(self.LdSkillConf))
            {
                self.LaunchBullet();
                return;
            }

            self.CollectSkillTargets();
            if (SkillEditorTreeRegistry.TryGetTree(self.LdSkillConf.Id, out SkillEditorSkillLogic logic))
            {
                SkillEditorTreeExecutor.Execute(self, logic);
            }
        }

        /// <summary>Time_1 只发射子弹；选目标 / 技能树放到命中时，对齐技能体 FireSkill1。</summary>
        static void LaunchBullet(this Skill_TreeEditor self)
        {
            Unit caster = self.TheUnitFrom;
            if (caster == null || caster.IsDisposed || self.LdSkillConf == null)
            {
                return;
            }

            Scene scene = caster.DomainScene();
            if (scene?.GetComponent<UnitComponent>() == null)
            {
                return;
            }

            long targetId = 0;
            Unit target = null;
            if (self.SkillInfo != null && self.SkillInfo.TargetID > 0)
            {
                target = scene.GetComponent<UnitComponent>().Get(self.SkillInfo.TargetID);
                if (target != null && !target.IsDisposed)
                {
                    targetId = target.Id;
                }
                else
                {
                    target = null;
                }
            }

            Vector3 forward;
            if (target != null)
            {
                forward = target.Position - caster.Position;
                forward.y = 0f;
            }
            else if (self.SkillInfo != null)
            {
                forward = Quaternion.Euler(0f, self.SkillInfo.TargetAngle, 0f) * Vector3.forward;
            }
            else
            {
                forward = caster.Rotation * Vector3.forward;
            }

            forward.y = 0f;
            if (forward.sqrMagnitude <= 1e-6f)
            {
                forward = caster.Rotation * Vector3.forward;
                forward.y = 0f;
            }

            if (forward.sqrMagnitude <= 1e-6f)
            {
                forward = Vector3.forward;
            }

            Quaternion rotation = Quaternion.LookRotation(forward.normalized, Vector3.up);
            Unit bullet = UnitFactory.CreateBullet(scene, caster.Id, self.LdSkillConf.Id, caster.Position, rotation, targetId, self.SkillInfo);
            if (bullet == null)
            {
                Log.Error($"LaunchBullet 创建失败 skill={self.LdSkillConf.Id} caster={caster.Id}");
            }
        }

        public static void OnAddHurtIds(this Skill_TreeEditor self, long unitid)
        {
            self.HurtIds.Add(unitid);
            // 范围辅助技能在实际选中目标时通知战斗组件，覆盖没有手动目标的群体治疗。
            PlayerBattleComponentSystem.OnSkillTarget(self.TheUnitFrom, self.LdSkillConf,
                self.TheUnitFrom.GetParent<UnitComponent>().Get(unitid));
        }

        /// <summary>
        /// Collect targets for SkillEditor tree (v0 targets). Does not trigger hurt/buff - tree nodes handle that.
        /// </summary>
        public static void CollectSkillTargets(this Skill_TreeEditor self, Unit targetCaster = null)
        {
            if (self.TheUnitFrom.IsDisposed)
            {
                return;
            }

            self.HurtIds.Clear();

            UnitComponent unitComponent = self.TheUnitFrom.GetParent<UnitComponent>();
            if (unitComponent == null)
            {
                return;
            }

            // NeedTarget 控制施法是否需要目标；范围技能仍按配置形状收集全部受击单位。
            if (self.LdSkillConf.Range_Type != SkillRangeType.SkillRangeSingle_0)
            {
                self.CollectSkillTargetsInShape(unitComponent, targetCaster);
                return;
            }

            // 技能体关联技能的单体筛选也按原施法者判断阵营、队伍和过滤条件。
            Unit caster = targetCaster ?? self.TheUnitFrom;
            if (self.LdSkillConf.NeedTarget == (int)SkillNeedTargetType.NeedTarget_1)
            {
                Unit targetUnit = unitComponent.Get(self.SkillInfo.TargetID);
                if (self.IsSkillTarget(caster, targetUnit))
                {
                    self.TheUnitTarget = targetUnit;
                    self.OnAddHurtIds(targetUnit.Id);
                }

                return;
            }

            if (self.LdSkillConf.NeedTarget == (int)SkillNeedTargetType.NeedTargetOrForce_2)
            {
                Unit targetUnit = unitComponent.Get(self.SkillInfo.TargetID);
                if (self.IsSkillTarget(caster, targetUnit))
                {
                    self.TheUnitTarget = targetUnit;
                    self.OnAddHurtIds(targetUnit.Id);
                }
                else
                {
                    self.CollectSkillTargetsInShape(unitComponent, targetCaster);
                }

                return;
            }

            if (self.LdSkillConf.Range_Type == SkillRangeType.SkillRangeSingle_0)
            {
                Unit targetUnit = unitComponent.Get(self.SkillInfo.TargetID);
                if (self.IsSkillTarget(caster, targetUnit))
                {
                    self.TheUnitTarget = targetUnit;
                    self.OnAddHurtIds(targetUnit.Id);
                }

                return;
            }

            self.CollectSkillTargetsInShape(unitComponent, targetCaster);
        }

        /// <summary>沿用原施法者筛选及排序；仅技能体范围敌人回调的默认 target 仍为自身时，改按技能体位置排序。</summary>
        private static void CollectSkillTargetsInShape(this Skill_TreeEditor self, UnitComponent unitComponent, Unit targetCaster)
        {
            Unit caster = targetCaster ?? self.TheUnitFrom;
            List<Unit> entities = unitComponent.GetAll();
            List<Unit> targets = new List<Unit>();
            for (int i = entities.Count - 1; i >= 0; i--)
            {
                Unit uu = entities[i];

                if (!self.CheckShape(uu.Position))
                {
                    continue;
                }

                if (!self.IsSkillTarget(caster, uu))
                {
                    continue;
                }

                targets.Add(uu);
            }

            Unit sortCaster = caster;
            if (self.TheUnitFrom.Type == UnitType.Summon && self.TheUnitTarget == self.TheUnitFrom
                && self.LdSkillConf.Range_Type != SkillRangeType.SkillRangeSingle_0
                && self.LdSkillConf.Target_Type == LDSkillTargetType.Enemy_4)
            {
                sortCaster = self.TheUnitFrom;
            }

            List<Unit> sortedTargets = LDSkillHelper.SortSkillTargets(sortCaster, targets, self.LdSkillConf);
            for (int i = 0; i < sortedTargets.Count; i++)
            {
                self.OnAddHurtIds(sortedTargets[i].Id);
            }
        }

        public static bool SkillCanAttackUnit(this Skill_TreeEditor self, Unit uu)
        {
            return self.IsSkillTarget(self.TheUnitFrom, uu);
        }

        /// <summary>服务端收集作用目标时先校验阵营，再排除指定来源的有效 BUFF；来源使用保存的 ID，不依赖施法者仍在场。</summary>
        private static bool IsSkillTarget(this Skill_TreeEditor self, Unit caster, Unit target)
        {
            if (!LDSkillHelper.IsValidTarget(caster, target, self.LdSkillConf))
            {
                return false;
            }

            int[] buffIds = self.LdSkillConf.Target_Buff_Filter;
            string sourceConfig = self.LdSkillConf.Target_Buff_Filter_Param;
            BuffManagerComponent manager = target.GetComponent<BuffManagerComponent>();
            if (buffIds == null || string.IsNullOrWhiteSpace(sourceConfig) || manager == null)
            {
                return true;
            }

            // 来源按 | 切分依次对应，不足时沿用最后一项；保留空项以免后面的规则错位。
            string[] sourceParams = sourceConfig.Split('|');
            long now = TimeHelper.ServerNow();
            for (int i = 0; i < buffIds.Length; i++)
            {
                if (buffIds[i] <= 0)
                {
                    continue;
                }

                string sourceParam = sourceParams[System.Math.Min(i, sourceParams.Length - 1)].Trim();
                long sourceId = sourceParam == "caster.parent" ? self.TheUnitFrom.MasterId : 0;
                if (sourceParam != "-1" && sourceId <= 0)
                {
                    continue;
                }

                for (int j = 0; j < manager.m_Buffs.Count; j++)
                {
                    Buff buff = manager.m_Buffs[j];
                    if (buff.IsDisposed || buff.BuffState == BuffState.Finished || buff.BuffData.BuffId != buffIds[i]
                        || (buff.BuffEndTime > 0 && buff.BuffEndTime <= now))
                    {
                        continue;
                    }

                    if (sourceParam == "-1" || buff.BuffData.UnitIdFrom == sourceId)
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        public static bool CheckShape(this Skill_TreeEditor self, Vector3 t_positon)
        {
            return self.ICheckShape.Contains(t_positon)
                || SkillSweepHelper.Contains(self.ICheckShape, self.SweepPath, t_positon);
        }

        /*范围类型
   0-单体
   1-圆形
   2-扇形
   3-基准点为一头的矩形
   4-基准点为中心的矩形*/
        public static Shape CreateCheckShape(this Skill_TreeEditor self, int targetAngle)
        {
            Shape ishape = null;

            switch (self.LdSkillConf.Range_Type)
            {
                case SkillRangeType.SkillRangeCicle_1:
                case SkillRangeType.SkillRangeSingle_0:
                    ishape = new Circle();
                    (ishape as Circle).s_position = self.ActionPosition;
                    (ishape as Circle).range = (float)(self.LdSkillConf.Range_Type_Param1);
                    break;
                case SkillRangeType.SkillRangeFan_2:
                    ishape = new Fan();
                    // 普通、子弹及关联技能统一以执行该技能的施法者脚下为扇形顶点。
                    (ishape as Fan).s_position = self.TheUnitFrom.Position;
                    (ishape as Fan).s_rotation = Quaternion.Euler(0, targetAngle, 0);
                    (ishape as Fan).skill_distance = (float)(self.LdSkillConf.Range_Type_Param1);
                    (ishape as Fan).skill_angle = (float)(self.LdSkillConf.Range_Type_Param2) * 0.5f;
                    break;
                case SkillRangeType.SkillRangeRectangle_3:
                    ishape = new Rectangle();
                    (ishape as Rectangle).s_position = self.ActionPosition;
                    (ishape as Rectangle).s_forward = (Quaternion.Euler(0, targetAngle, 0) * Vector3.forward).normalized;
                    // 参数1为前方长度，参数2为总宽度，与客户端范围计算保持一致。
                    (ishape as Rectangle).x_range = (float)(self.LdSkillConf.Range_Type_Param2) * 0.5f;
                    (ishape as Rectangle).z_range = (float)(self.LdSkillConf.Range_Type_Param1);
                    break;
                case SkillRangeType.SkillRangeRectangle_4:
                    ishape = new Rectangle_2();
                    (ishape as Rectangle_2).s_position = self.ActionPosition;
                    (ishape as Rectangle_2).s_forward = (Quaternion.Euler(0, targetAngle, 0) * Vector3.forward).normalized;
                    (ishape as Rectangle_2).x_range = (float)(self.LdSkillConf.Range_Type_Param1) * 0.5f;
                    (ishape as Rectangle_2).z_range = (float)(self.LdSkillConf.Range_Type_Param2);
                    break;
            }

            return ishape;
        }

        public static void SetSkillState(this Skill_TreeEditor self, SkillState skillState)
        {
            self.SkillState = skillState;
        }

        public static SkillState GetSkillState(this Skill_TreeEditor self)
        {
            return self.SkillState;
        }

        /// <summary>Time_1 尚未到点，技能树还没生效。</summary>
        public static bool IsBeforeTime1(this Skill_TreeEditor self)
        {
            if (self == null || self.LdSkillConf == null || self.IsFinished())
            {
                return false;
            }

            long delayMs = (long)(1000 * self.LdSkillConf.Time_1);
            if (delayMs < 0)
            {
                delayMs = 0;
            }

            return TimeHelper.ServerNow() < self.SkillBeginTime + delayMs;
        }

        public static bool IsFinished(this Skill_TreeEditor self)
        {
            return self.SkillState == SkillState.Finished;
        }

        public static void OnFinished(this Skill_TreeEditor self)
        {
            self.PendingSkillCD = false;
            self.ICheckShape = null;
            self.SweepPath.Clear();
            self.SkillInfo = null;
            self.GuideIntervalMs = 0;
            self.treeLogicExecuted = false;
        }
    }
}
