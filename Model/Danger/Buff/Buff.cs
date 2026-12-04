
using System.Collections.Generic;
using UnityEngine;

namespace ET
{
    /// <summary>切图、下线保存的 Buff 数据；保留绝对结束时间和下一次触发时间，不重新执行初始化技能。</summary>
    public class BuffTransferData
    {
        public int BuffId;
        /// <summary>创建该实例时配置的 BUFF 等级，切图、下线后继续用于关联技能的 level。</summary>
        public int BuffLevel = 1;
        public int SkillId;
        public long UnitIdFrom;
        public string Spellcaster;
        public long BuffEndTime;
        public long BeginTime;
        public long InterValTime;
        public long InterValTimeBegin;
    }

    public  class Buff : Entity, IAwake
    {
        /// <summary>
        /// Buff当前状态
        /// </summary>
        public BuffState BuffState;

        /// <summary>
        /// 最多持续到什么时候
        /// </summary>
        public long BuffEndTime;

        /// <summary>
        /// Buff数据
        /// </summary>
        public BuffData BuffData;

        /// <summary>创建时传入的 BUFF 等级；该实例的附加、刷新、触发和移除技能统一使用此值。</summary>
        public int BuffLevel = 1;

        public LDSkill_Battle_Buff MBuff;

        /// <summary>
        /// 来自哪个Unit
        /// </summary>
        public Unit TheUnitFrom;

        /// <summary>寄居 Unit：Buff → BuffManager → Unit。不存字段。</summary>
        public Unit TheUnitBelongto => this.GetParent<BuffManagerComponent>()?.GetParent<Unit>();

        public bool IsTrigger;
        public long BeginTime;
        public long PassTime;

        public Vector3 TargetPosition;

        public long InterValTime;
        public long InterValTimeBegin;

        /// <summary>OnUpdate 判定到期后为 true，OnFinished 发 Skill_TimeEnd。</summary>
        public bool IsTimeEnd;

        /// <summary>被驱散/顶掉/技能移除。切场景、到期、死亡不加。到期另看 IsTimeEnd，同样放消失技能。</summary>
        public bool IsInterrupt;
    }
}
