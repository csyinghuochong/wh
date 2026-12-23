using System.Collections.Generic;
#if SERVER
using MongoDB.Bson.Serialization.Attributes;
#endif


namespace ET
{

    public class TaskComponentServer: Entity, IAwake, ITransfer, IDestroy, IUnitCache, IDeserialize
    {
        public int OnLineTime = 0;

        /// <summary>Task_2 日活/成就进行中。Bson 仍写 RoleTaskList，兼容旧存档。</summary>
#if SERVER
        [BsonElement("RoleTaskList")]
#endif
        public List<TaskPro> RoleTaskList_2 = new List<TaskPro>();

        /// <summary>Task_2 已领取。Bson 仍写 RoleComoleteTaskList，兼容旧存档。</summary>
#if SERVER
        [BsonElement("RoleComoleteTaskList")]
#endif
        public List<int> RoleComoleteTaskList_2 = new List<int>();

        /// <summary>Task_1 NPC 对话任务进行中（可接/已接/待交）。</summary>
        public List<TaskPro> RoleTaskList_1 = new List<TaskPro>();

        /// <summary>Task_1 已交付。</summary>
        public List<int> RoleComoleteTaskList_1 = new List<int>();

        /// <summary>
        /// 每个前置任务最终选中了哪个后继。例如记录 (100, 102)，表示前置 100 的后继选中了 102。
        /// 随机在前置交付时记录，任选在后继接取成功时记录；放弃和重登保留，全开不记录。
        /// </summary>
        public List<TaskBranchPro> TaskBranches = new List<TaskBranchPro>();

        /// <summary>已随机的下一条公会打工。0=今日打工次数已用完。</summary>
        public int NextUnionWorkTaskId;

        [BsonIgnore]
        public M2C_TaskUpdate M2C_TaskUpdate = new M2C_TaskUpdate();

        /// <summary>任务事件批处理深度；&gt;0 时 TriggerTaskEvent 只合并不推送</summary>
        [BsonIgnore]
        public int TaskEventBatchDepth;

        /// <summary>任务扣除和提交标记修改结束后再统一刷新背包条件。</summary>
        [BsonIgnore]
        public bool TaskItemsPending;

        /// <summary>批处理合并表：key=(conditionType, param2)，value=累加的 param1</summary>
        [BsonIgnore]
        public Dictionary<(int, int), int> TaskEventCoalesce = new Dictionary<(int, int), int>();

        /// <summary>本次进度变更涉及到的 Group，Flush 时按组推送 Task_2</summary>
        [BsonIgnore]
        public HashSet<int> PendingTaskUpdateGroups = new HashSet<int>();
    }
}
