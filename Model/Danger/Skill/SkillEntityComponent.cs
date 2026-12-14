namespace ET
{
    /// <summary>CREATE_SUMMON / UNIT_ADD_SUMMON 运行时参数。</summary>
    public class SummonRuntimeData
    {
        public int SummonId;
        /// <summary>旧版 UNIT_ADD_SUMMON「作用类型」。</summary>
        public int ActionType;
        /// <summary>0静止 1直线 2追踪。</summary>
        public int MoveType;
        /// <summary>追踪目标 UnitId；0 沿用技能树当前目标，-1 明确不追踪。</summary>
        public long TrackTargetId;
        public bool DeleteOnBlock;
        /// <summary>追到目标后删除。</summary>
        public bool DeleteOnTrackReach;
        public long MaxDurationMs;
        /// <summary>作用延迟（毫秒），只推后延时与周期技能，不增加最大持续时间。</summary>
        public long DelayMs;
        public long IntervalMs;
        public int MaxActionCount;
        public bool TriggerOnCreate;
        /// <summary>Skill_1 创建技能。</summary>
        public int CreateSkillId;
        public int CreateSkillLevel;
        /// <summary>Skill_2 延时技能，作用延迟后执行一次。</summary>
        public int DelaySkillId;
        public int DelaySkillLevel;
        /// <summary>Skill_3 间隔/碰撞技能。</summary>
        public int ActionSkillId;
        public int ActionSkillLevel;
        /// <summary>Skill_4 追到技能。</summary>
        public int TrackSkillId;
        public int TrackSkillLevel;
        public int DestroyMode;
        /// <summary>Skill_5 消亡技能。</summary>
        public int DestroySkillId;
        public int DestroySkillLevel;
        public bool DestroyOnCount;
        public bool DestroyOnMasterDead;
        public bool DestroyOnTargetDead;
        public bool LockTarget;
        public int ActionCount;
        public bool TrackSkillFired;
    }

    /// <summary>技能体服务端运行时。客户端表现见 Unity SkillEntityComponent。</summary>
    public class SkillEntityComponent : Entity, IAwake, IDestroy
    {
        public BuffState BuffState;
        public long Timer;
        /// <summary>创建时刻 ServerNow。</summary>
        public long BeginTime;
        /// <summary>已运行毫秒：Now - BeginTime。</summary>
        public long PassTime;
        /// <summary>到期时刻，超时走 Skill_5。</summary>
        public long BuffEndTime;
        /// <summary>Skill_3 间隔毫秒，与 Buff 同一套轴。</summary>
        public long InterValTime;
        /// <summary>下一次 Skill_3 可触发的绝对时间。</summary>
        public long InterValTimeBegin;
        /// <summary>延时技能的绝对触发时刻（毫秒）；0 表示已处理。</summary>
        public long DelayTriggerTime;
        /// <summary>技能回调执行期间禁止同步重入本次 Tick。</summary>
        public bool IsExecutingSkill;
        /// <summary>上次移动推进到的服务端时刻（毫秒），和当前位置一起进入创建快照。</summary>
        public long LastMoveTime;
        /// <summary>已走过的 XZ 距离（米）；直线为离出生点的距离，追踪为累计路程。</summary>
        public double MovedDistance;
        public long Masterid;
        public Skill_TreeEditor SkillHandler;
        public LDSummon SummonConfig;
        public SummonRuntimeData Runtime;
        /// <summary>出生点（人物脚底），XZ 飞行起点；Y 作飞行高度回退。</summary>
        public UnityEngine.Vector3 StartPosition;
        /// <summary>直线飞行方向（XZ）。</summary>
        public UnityEngine.Vector3 FlyDirection;
        /// <summary>作用延迟结束后、上次 Skill_3 作用以来的实际飞行折线；作用后从当前位置重新记录。</summary>
        public System.Collections.Generic.List<UnityEngine.Vector3> ActionPath = new System.Collections.Generic.List<UnityEngine.Vector3>();
    }
}
