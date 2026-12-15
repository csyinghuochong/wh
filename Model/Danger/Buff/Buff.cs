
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
        /// <summary>实例叠加层数；切图、下线后保持，关联技能按层数作用和撤销。</summary>
        public int StackCount = 1;
        public int SkillId;
        public long UnitIdFrom;
        public string Spellcaster;
        public long BuffEndTime;
        public long BeginTime;
        public long InterValTime;
        public long InterValTimeBegin;
        /// <summary>延时技能的绝对触发时间（毫秒）；0 表示已处理，跨切图保留，不重复触发。</summary>
        public long DelayTriggerTime;
        /// <summary>技能编辑器 VALUE1~VALUE5；单位只保存 ID 字符串，随 BUFF 快照传递。</summary>
        public string[] CustomData = new string[5];
        /// <summary>本次切图按配置清除；随原属性一起送到目标，在传送提交成功后执行移除技能。</summary>
        public bool RemoveOnRestore;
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

        /// <summary>技能编辑器 VALUE1~VALUE5；单位保存 ID，不持有 Unit 引用，跨关联技能回调读取。</summary>
        public string[] CustomData = new string[5];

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
        /// <summary>正在执行附加、刷新、延时或周期技能；同步回调不得重入同一实例的 Tick。</summary>
        public bool IsExecutingTrigger;
        public long BeginTime;
        public long PassTime;

        public Vector3 TargetPosition;

        public long InterValTime;
        public long InterValTimeBegin;
        /// <summary>延时技能的绝对触发时间（毫秒）；0 表示本轮已处理。</summary>
        public long DelayTriggerTime;

        /// <summary>OnUpdate 判定到期后为 true，OnFinished 发 Skill_TimeEnd。</summary>
        public bool IsTimeEnd;

        /// <summary>非自然到期的实际移除需要执行消失技能；编辑器明确禁用消失技能时为 false。</summary>
        public bool IsInterrupt;
    }
}
