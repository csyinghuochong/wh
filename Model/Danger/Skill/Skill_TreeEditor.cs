using System.Collections.Generic;
using UnityEngine;

namespace ET
{
    /// <summary>
    /// Skill handler that runs logic from SkillEditor TreeSave.xml.
    /// </summary>
    public class Skill_TreeEditor : Entity
    {
        public bool treeLogicExecuted;

        /// <summary>主动施法到达 Time_1 时启动个人 CD；生效前打断则随实例清除，关联技能不设置。</summary>
        public bool PendingSkillCD;

        public List<long> HurtIds = new List<long>();

        public SkillState SkillState;

        public LDSkill_Battle LdSkillConf;

        public long SkillBeginTime;
        public long SkillEndTime;

        /// <summary>下次可执行树逻辑/跳伤的时间戳（毫秒）。</summary>
        public long SkillExcuteHurtTime;

        /// <summary>引导跳伤间隔（毫秒）；&lt;=0 表示非周期引导。</summary>
        public long GuideIntervalMs;

        public Vector3 ActionPosition;

        public Unit TheUnitFrom;

        public Unit TheUnitTarget;

        public Shape ICheckShape;

        /// <summary>移动技能体本次作用扫过的路径；空列表沿用当前位置检测，For 重选目标时保留同一路径。</summary>
        public List<Vector3> SweepPath = new List<Vector3>();

        public SkillInfo SkillInfo;
    }
}
