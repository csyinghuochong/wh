using System;
using UnityEngine;

namespace ET
{
    /// <summary>服务端技能体 100ms 心跳，转调 OnUpdate。</summary>
    [Timer(TimerType.SkillEntityTimer)]
    public class SkillEntityTimer : ATimer<SkillEntityComponent>
    {
        /// <summary>定时器回调：驱动飞行、延时、作用、追踪与消亡技能。</summary>
        public override void Run(SkillEntityComponent self)
        {
            try
            {
                self.OnUpdate();
            }
            catch (Exception e)
            {
                Log.Error($"SkillEntity timer error: {self.Id}\n{e}");
            }
        }
    }

    /// <summary>技能体挂上 Unit 时的占位 Awake，真正初始化走 Init。</summary>
    [ObjectSystem]
    public class SkillEntityComponentAwake : AwakeSystem<SkillEntityComponent>
    {
        /// <summary>组件创建，逻辑在 Init。</summary>
        public override void Awake(SkillEntityComponent self)
        {
        }
    }

    /// <summary>技能体销毁时摘掉心跳。</summary>
    [ObjectSystem]
    public class SkillEntityComponentDestroy : DestroySystem<SkillEntityComponent>
    {
        /// <summary>移除 SkillEntityTimer，避免 Unit 删后还 Tick。</summary>
        public override void Destroy(SkillEntityComponent self)
        {
            TimerComponent.Instance?.Remove(ref self.Timer);
        }
    }

    /// <summary>Skill_1 创建 / Skill_2 延时 / Skill_3 作用 / Skill_4 追到 / Skill_5 消亡。</summary>
    public static class SkillEntityComponentSystem
    {
        /// <summary>贴身判定距离（米），追踪飞到此距离停下。</summary>
        private const float CollideReach = 0.5f;

        /// <summary>
        /// 创建后初始化：时间轴、出生点、记录创建快照（MoveType/Track/StartTime），飞行类抬到人物高度+1。
        /// </summary>
        public static void Init(
            this SkillEntityComponent self,
            Skill_TreeEditor skillHandler,
            long masterId,
            LDSummon summonConfig,
            SummonRuntimeData runtime)
        {
            long now = TimeHelper.ServerNow();
            self.Masterid = masterId;
            self.BuffState = BuffState.Running;
            self.SkillHandler = skillHandler;
            self.SummonConfig = summonConfig;
            self.Runtime = runtime ?? new SummonRuntimeData();
            self.BeginTime = now;
            self.PassTime = 0;
            self.LastMoveTime = now;
            self.MovedDistance = 0;
            self.IsExecutingSkill = false;
            self.ActionPath.Clear();

            Unit unit = self.GetParent<Unit>();
            self.StartPosition = unit != null ? unit.Position : default;
            self.FlyDirection = unit != null ? unit.Rotation * Vector3.forward : Vector3.forward;
            self.FlyDirection.y = 0f;
            if (self.FlyDirection.sqrMagnitude > 1e-6f)
            {
                self.FlyDirection.Normalize();
            }
            else
            {
                self.FlyDirection = Vector3.forward;
            }

            SummonRuntimeData rt = self.Runtime;
            if (summonConfig.Distance_Max == 0)
            {
                rt.MoveType = SkillEntityMoveType.Still_0;
            }
            self.BuffEndTime = now + (rt.MaxDurationMs > 0 ? rt.MaxDurationMs : 60000);
            self.InterValTime = rt.IntervalMs;
            self.DelayTriggerTime = now + rt.DelayMs;
            self.InterValTimeBegin = self.DelayTriggerTime + (self.InterValTime > 0 ? self.InterValTime : 0);
            self.Timer = TimerComponent.Instance.NewRepeatedTimer(100, TimerType.SkillEntityTimer, self);

            if (unit != null)
            {
                UnitInfoComponent unitInfo = unit.GetComponent<UnitInfoComponent>();
                unitInfo.SkillEntityMoveType = rt.MoveType;
                unitInfo.SkillEntityTrackTargetId = rt.TrackTargetId;
                unitInfo.SkillEntityStartTime = now;
            }

            if (unit != null && rt.MoveType != SkillEntityMoveType.Still_0)
            {
                Unit caster = unit.GetParent<UnitComponent>()?.Get(masterId) ?? FlyHeightHelper.GetCaster(unit);
                unit.Position = FlyHeightHelper.Apply(unit.Position, caster, null, self.StartPosition.y, 0f);
            }
        }

        /// <summary>Skill_1：创建时立刻打一发创建技能（CreateSkillId，否则旧版 TriggerOnCreate 用 ActionSkillId）。</summary>
        public static void FireCreateSkill(this SkillEntityComponent self)
        {
            Unit unit = self.GetParent<Unit>();
            SummonRuntimeData rt = self.Runtime;
            if (unit == null || rt == null)
            {
                return;
            }

            int skillId = rt.CreateSkillId > 0 ? rt.CreateSkillId : (rt.TriggerOnCreate ? rt.ActionSkillId : 0);
            int level = rt.CreateSkillId > 0 ? rt.CreateSkillLevel : rt.ActionSkillLevel;
            if (!self.ExecuteSkill(skillId, level))
            {
                return;
            }
            self.FireDelaySkill(TimeHelper.ServerNow());
        }

        /// <summary>运行中改追踪目标，并更新后续进入视野时下发的创建快照。</summary>
        public static void SetTrackTarget(this SkillEntityComponent self, Unit target, bool lockTarget)
        {
            if (self.Runtime == null)
            {
                self.Runtime = new SummonRuntimeData();
            }

            self.Runtime.TrackTargetId = target?.Id ?? 0;
            self.Runtime.LockTarget = lockTarget;
            Unit unit = self.GetParent<Unit>();
            if (unit == null)
            {
                return;
            }

            unit.GetComponent<UnitInfoComponent>().SkillEntityTrackTargetId = self.Runtime.TrackTargetId;
        }

        /// <summary>
        /// 心跳：飞 → Skill_2 延时一次 → Skill_3 间隔 → Skill_4 追到 → 到期/次数/死亡则 Skill_5 删除。
        /// 最大持续时间从创建起算，不随作用延迟增加；达到最大路程只停飞，不结束生命周期。
        /// </summary>
        public static void OnUpdate(this SkillEntityComponent self)
        {
            if (self.BuffState == BuffState.Finished || self.IsExecutingSkill)
            {
                return;
            }

            Unit unit = self.GetParent<Unit>();
            SummonRuntimeData rt = self.Runtime;
            if (unit == null || unit.IsDisposed || rt == null)
            {
                self.BuffState = BuffState.Finished;
                return;
            }

            long now = TimeHelper.ServerNow();
            self.PassTime = now - self.BeginTime;
            UnitComponent uc = unit.GetParent<UnitComponent>();
            Unit master = uc?.Get(self.Masterid);
            Unit trackTarget = ResolveTrackTarget(self, uc, rt);

            Fly(self, unit, rt, trackTarget, master, now);
            if (!self.FireDelaySkill(now))
            {
                return;
            }

            // Skill_3：任意运动类型都在延迟之后按间隔作用，次数不包含延时技能。
            if (self.InterValTime > 0 && rt.ActionSkillId > 0
                && (rt.MaxActionCount <= 0 || rt.ActionCount < rt.MaxActionCount))
            {
                long endTime = self.BuffEndTime > 0 ? self.BuffEndTime : long.MaxValue;
                if (self.InterValTimeBegin <= now && self.InterValTimeBegin <= endTime)
                {
                    self.InterValTimeBegin += self.InterValTime;
                    rt.ActionCount++;
                    if (!self.ExecuteSkill(rt.ActionSkillId, rt.ActionSkillLevel, sweepAction: true))
                    {
                        return;
                    }
                    self.ActionPath.Clear();
                    self.ActionPath.Add(unit.Position);
                }
            }

            if (self.BuffState == BuffState.Finished)
            {
                return;
            }

            // Skill_4：追到目标一次
            if (rt.MoveType == SkillEntityMoveType.Track_2 && !rt.TrackSkillFired && Reached(unit, trackTarget))
            {
                rt.TrackSkillFired = true;
                if (rt.TrackSkillId > 0)
                {
                    if (!self.ExecuteSkill(rt.TrackSkillId, rt.TrackSkillLevel, true))
                    {
                        return;
                    }
                }

                if (self.BuffState == BuffState.Finished)
                {
                    return;
                }

                if (rt.DeleteOnTrackReach)
                {
                    FinishAndRemove(self, unit);
                    return;
                }
            }

            bool timeEnd = self.BuffEndTime > 0 && now >= self.BuffEndTime;
            bool countEnd = rt.DestroyOnCount && rt.MaxActionCount > 0 && rt.ActionCount >= rt.MaxActionCount;
            bool masterDead = rt.DestroyOnMasterDead && IsDead(master);
            bool targetDead = rt.DestroyOnTargetDead && rt.TrackTargetId > 0 && IsDead(trackTarget);
            if (timeEnd || countEnd || masterDead || targetDead)
            {
                FinishAndRemove(self, unit);
            }
        }

        /// <summary>
        /// 按本段耗时推进 XZ 位置；直线保持初始方向，追踪从当前位置转向目标并累计实际路程。
        /// 到 Distance_Max 精确截断最后一段，仅发送停飞位置，不删除技能体或停止作用计时。
        /// </summary>
        private static void Fly(SkillEntityComponent self, Unit unit, SummonRuntimeData rt, Unit trackTarget, Unit master, long now)
        {
            long moveTime = Math.Min(now, self.BuffEndTime);
            long previousMoveTime = self.LastMoveTime;
            long elapsed = Math.Max(0, moveTime - self.LastMoveTime);
            self.LastMoveTime = moveTime;
            double maxDistance = self.SummonConfig.Distance_Max;
            if (rt.MoveType == SkillEntityMoveType.Still_0 || elapsed == 0
                || (maxDistance >= 0 && self.MovedDistance >= maxDistance))
            {
                return;
            }

            float speed = self.SummonConfig.Speed > 0
                ? (float)self.SummonConfig.Speed
                : unit.GetComponent<NumericComponent>().GetAsFloat(NumericType.Speed_Current_15);
            if (speed <= 0f)
            {
                speed = 1f;
            }

            double move = speed * (elapsed * 0.001);
            if (maxDistance >= 0)
            {
                move = Math.Min(move, maxDistance - self.MovedDistance);
            }
            Vector3 next;
            Vector3 dir;
            float fallbackY = self.StartPosition.y;

            if (rt.MoveType == SkillEntityMoveType.Track_2)
            {
                if (trackTarget == null || trackTarget.IsDisposed)
                {
                    return;
                }

                float dx = trackTarget.Position.x - unit.Position.x;
                float dz = trackTarget.Position.z - unit.Position.z;
                float total = (float)Math.Sqrt(dx * dx + dz * dz);
                if (total <= 1e-4f)
                {
                    return;
                }

                dir = new Vector3(dx / total, 0f, dz / total);
                move = Math.Min(move, Math.Max(0f, total - CollideReach));
                next = unit.Position + dir * (float)move;
                float progress = (float)((self.MovedDistance + move) / (self.MovedDistance + total));
                next.y = FlyHeightHelper.GetFlyY(master, trackTarget, fallbackY, Math.Min(1f, progress));
            }
            else
            {
                dir = self.FlyDirection;
                if (dir.sqrMagnitude <= 1e-6f)
                {
                    return;
                }

                dir.Normalize();
                next = unit.Position + dir * (float)move;
                next.y = FlyHeightHelper.GetStartY(master, fallbackY);
            }

            // Position 变更可能立即触发 AOI 创建快照，先写好与新坐标对应的路程和朝向。
            self.MovedDistance += move;
            bool reachedLimit = maxDistance >= 0 && self.MovedDistance >= maxDistance;
            if (reachedLimit)
            {
                self.MovedDistance = maxDistance;
            }
            unit.Rotation = Quaternion.LookRotation(dir, Vector3.up);
            Vector3 previousPosition = unit.Position;
            unit.Position = next;
            self.RecordActionPath(previousPosition, previousMoveTime, speed);
            if (reachedLimit)
            {
                unit.SendStop(MoveStopType.SyncPosition);
            }
        }

        /// <summary>仅记录 Skill_3 生效后的飞行段；跨越作用延迟时截断起点，保留转弯路径供下一次作用检测。</summary>
        private static void RecordActionPath(this SkillEntityComponent self, Vector3 previousPosition, long previousMoveTime, float speed)
        {
            SummonRuntimeData rt = self.Runtime;
            if (rt.MoveType == SkillEntityMoveType.Still_0 || rt.ActionSkillId <= 0 || self.InterValTime <= 0)
            {
                return;
            }

            long activeTime = self.BeginTime + rt.DelayMs;
            if (self.LastMoveTime < activeTime)
            {
                self.ActionPath.Clear();
                return;
            }

            Unit unit = self.GetParent<Unit>();
            if (self.ActionPath.Count == 0)
            {
                if (previousMoveTime < activeTime && self.LastMoveTime > previousMoveTime)
                {
                    double segmentLength = Math.Sqrt(XZSqr(previousPosition, unit.Position));
                    if (segmentLength > 0d)
                    {
                        double delayedDistance = speed * ((activeTime - previousMoveTime) * 0.001d);
                        float progress = (float)Math.Min(1d, delayedDistance / segmentLength);
                        previousPosition += (unit.Position - previousPosition) * progress;
                    }
                }
                self.ActionPath.Add(previousPosition);
            }

            if (XZSqr(self.ActionPath[self.ActionPath.Count - 1], unit.Position) > 0f)
            {
                self.ActionPath.Add(unit.Position);
            }
        }

        /// <summary>延时到点只执行一次；超过最大持续时间的延时技能不补放，零延迟在创建技能后执行。</summary>
        private static bool FireDelaySkill(this SkillEntityComponent self, long now)
        {
            if (self.DelayTriggerTime <= 0 || self.DelayTriggerTime > now || self.DelayTriggerTime > self.BuffEndTime)
            {
                return true;
            }

            self.DelayTriggerTime = 0;
            if (self.Runtime.DelaySkillId <= 0)
            {
                return true;
            }
            return self.ExecuteSkill(self.Runtime.DelaySkillId, self.Runtime.DelaySkillLevel);
        }

        /// <summary>回调前保护重入，回调后只推进仍存活的原实例；各类技能使用各自配置的等级。</summary>
        private static bool ExecuteSkill(this SkillEntityComponent self, int skillId, int level, bool isTrackSkill = false, bool sweepAction = false)
        {
            Unit unit = self.GetParent<Unit>();
            long instanceId = self.InstanceId;
            bool wasExecuting = self.IsExecutingSkill;
            self.IsExecutingSkill = true;
            try
            {
                Unit target = ResolveTrackTarget(self, unit.GetParent<UnitComponent>(), self.Runtime);
                SkillManagerComponentSystem.ExecuteLinkedSkill(skillId, unit, target ?? unit,
                    skillLevel: level, isTrackSkill: isTrackSkill, sweepPath: sweepAction ? self.ActionPath : null);
            }
            finally
            {
                if (self.InstanceId == instanceId)
                {
                    self.IsExecutingSkill = wasExecuting;
                }
            }

            return self.InstanceId == instanceId && !self.IsDisposed && !unit.IsDisposed && self.BuffState != BuffState.Finished;
        }

        /// <summary>Skill_5：停心跳、打消亡技能、从场景删 Unit。</summary>
        private static void FinishAndRemove(SkillEntityComponent self, Unit unit)
        {
            if (self.BuffState == BuffState.Finished)
            {
                return;
            }

            self.BuffState = BuffState.Finished;
            TimerComponent.Instance?.Remove(ref self.Timer);

            int destroySkillId = self.Runtime?.DestroySkillId ?? 0;
            if (destroySkillId > 0)
            {
                Unit target = ResolveTrackTarget(self, unit.GetParent<UnitComponent>(), self.Runtime);
                SkillManagerComponentSystem.ExecuteLinkedSkill(destroySkillId, unit, target ?? unit,
                    skillLevel: self.Runtime.DestroySkillLevel);
            }

            unit.GetParent<UnitComponent>()?.Remove(unit.Id);
        }

        /// <summary>解析追踪目标：-1 明确不追踪；其余未找到时沿用技能树当前目标。</summary>
        private static Unit ResolveTrackTarget(SkillEntityComponent self, UnitComponent uc, SummonRuntimeData rt)
        {
            if (rt.TrackTargetId == -1)
            {
                return null;
            }

            if (rt.TrackTargetId > 0)
            {
                Unit t = uc?.Get(rt.TrackTargetId);
                if (t != null && !t.IsDisposed)
                {
                    return t;
                }
            }

            Unit fallback = self.SkillHandler?.TheUnitTarget;
            return fallback != null && !fallback.IsDisposed ? fallback : null;
        }

        /// <summary>XZ 距离是否已进入贴身范围。</summary>
        private static bool Reached(Unit unit, Unit trackTarget)
        {
            return unit != null && trackTarget != null && !trackTarget.IsDisposed
                   && XZSqr(unit.Position, trackTarget.Position) <= CollideReach * CollideReach + 0.01f;
        }

        /// <summary>Unit 为空、已销毁、Now_Dead 或 HP≤0 视为死亡。</summary>
        private static bool IsDead(Unit unit)
        {
            if (unit == null || unit.IsDisposed)
            {
                return true;
            }

            NumericComponent n = unit.GetComponent<NumericComponent>();
            return n != null && (n.GetAsInt(NumericType.Now_Dead) == 1 || n.GetAsLong(NumericType.HP_Current_8) <= 0);
        }

        /// <summary>XZ 平面距离平方，忽略高度。</summary>
        private static float XZSqr(Vector3 a, Vector3 b)
        {
            float dx = a.x - b.x;
            float dz = a.z - b.z;
            return dx * dx + dz * dz;
        }
    }
}
