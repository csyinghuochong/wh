using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ET
{
    [ObjectSystem]
    public class TaskComponentAwakeSystem : AwakeSystem<TaskComponentServer>
    {
        public override void Awake(TaskComponentServer self)
        {
            self.EnsureTaskLists();
            self.TaskItemsPending = false;
            self.TaskEventBatchDepth = 0;
            if (self.TaskEventCoalesce == null)
            {
                self.TaskEventCoalesce = new Dictionary<(int, int), int>();
            }
            else
            {
                self.TaskEventCoalesce.Clear();
            }

            if (self.PendingTaskUpdateGroups == null)
            {
                self.PendingTaskUpdateGroups = new HashSet<int>();
            }
            else
            {
                self.PendingTaskUpdateGroups.Clear();
            }
        }
    }

    [ObjectSystem]
    public class TaskComponentDestroySystem : DestroySystem<TaskComponentServer>
    {
        public override void Destroy(TaskComponentServer self)
        {
        }
    }

    [ObjectSystem]
    public class TaskComponentDeserializeSystem : DeserializeSystem<TaskComponentServer>
    {
        public override void Deserialize(TaskComponentServer self)
        {
            self.EnsureTaskLists();
            self.TaskItemsPending = false;
            self.TaskEventBatchDepth = 0;
            if (self.TaskEventCoalesce == null)
            {
                self.TaskEventCoalesce = new Dictionary<(int, int), int>();
            }
            else
            {
                self.TaskEventCoalesce.Clear();
            }

            if (self.PendingTaskUpdateGroups == null)
            {
                self.PendingTaskUpdateGroups = new HashSet<int>();
            }
            else
            {
                self.PendingTaskUpdateGroups.Clear();
            }
        }
    }

    public static class TaskComponentServerSystem
    {
        public static void EnsureTaskLists(this TaskComponentServer self)
        {
            if (self.RoleTaskList_2 == null)
            {
                self.RoleTaskList_2 = new List<TaskPro>();
            }

            if (self.RoleComoleteTaskList_2 == null)
            {
                self.RoleComoleteTaskList_2 = new List<int>();
            }

            if (self.RoleTaskList_1 == null)
            {
                self.RoleTaskList_1 = new List<TaskPro>();
            }

            if (self.RoleComoleteTaskList_1 == null)
            {
                self.RoleComoleteTaskList_1 = new List<int>();
            }
            if (self.TaskBranches == null)
            {
                self.TaskBranches = new List<TaskBranchPro>();
            }
        }

        public static int GetMainTaskNumber(this TaskComponentServer self)
        {
            return 0;
        }

        public static void Check(this TaskComponentServer self)
        {
            self.OnLineTime++;
            self.OnLineTime(1);
        }

        public static bool IsTaskComplete_2(this TaskComponentServer self, int taskid)
        {
            return self.RoleComoleteTaskList_2.IndexOf(taskid) >= 0;
        }

        public static bool IsTaskComplete(this TaskComponentServer self, int taskid)
        {
            return self.IsTaskComplete_2(taskid) || self.RoleComoleteTaskList_1.Contains(taskid);
        }


        //对话之类的任务由客户端触发完成
        public static void OnTaskNotice(this TaskComponentServer self, C2M_TaskNoticeRequest request)
        {
            int taskid = request.TaskId;
            int taskTable = request.TaskTable;
            bool isTask1 = taskTable == TaskTableType.Task_1
                    || (taskTable != TaskTableType.Task_2 && TaskHelper.IsTask1(taskid));
            if (isTask1)
            {
                TaskPro taskPro = self.GetTaskById_1(taskid);
                if (taskPro == null || taskPro.taskStatus != (int)TaskStatuEnum.Accepted)
                {
                    return;
                }

                LDTask_1 ldTask = LDTask_1Category.Instance.Get(taskid);
                self.CompleteTask1Progress(taskPro, ldTask);
                self.SendToUpdateTask(new HashSet<int>());
                return;
            }

            if (!LDTask_2Category.Instance.Contain(taskid) || LDTask_2Category.Instance.Get(taskid).Is_Close == 1)
            {
                return;
            }

            for (int i = 0; i < self.RoleTaskList_2.Count; i++)
            {
                if (self.RoleTaskList_2[i].taskID == taskid)
                {
                    self.RoleTaskList_2[i].taskTargetNum_1 = 1;
                    self.RoleTaskList_2[i].taskStatus = (int)TaskStatuEnum.Completed;
                }
            }
        }

        /// <summary>
        /// 放弃任务
        /// </summary>
        /// <param name="self"></param>
        /// <param name="taskId"></param>
        public static int OnRecvGiveUpTask(this TaskComponentServer self, int taskId, int taskTable = TaskTableType.Task_2)
        {
            bool isTask1 = taskTable == TaskTableType.Task_1
                    || (taskTable != TaskTableType.Task_2 && TaskHelper.IsTask1(taskId));
            if (isTask1)
            {
                return self.GiveUpTask_1(taskId);
            }

            for (int i = self.RoleTaskList_2.Count - 1; i >= 0; i--)
            {
                if (self.RoleTaskList_2[i].taskID != taskId)
                {
                    continue;
                }
                self.RoleTaskList_2.RemoveAt(i);
                break;
            }
            return ErrorCode.ERR_Success;
        }

        /// <summary>
        /// 放弃后从列表移除，保留随机结果和任选记录，只能按原解锁结果重接。
        /// </summary>
        public static int GiveUpTask_1(this TaskComponentServer self, int taskId)
        {
            TaskPro exist = self.GetTaskById_1(taskId);
            if (exist == null
                || exist.taskStatus == (int)TaskStatuEnum.UnActive
                || exist.taskStatus == (int)TaskStatuEnum.Commited || !TaskHelper.IsTask1(taskId))
            {
                return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
            }

            BagComponentServer bag = self.GetParent<Unit>().GetComponent<BagComponentServer>();
            List<RewardItem> costs = TaskHelper.GetTask1DestroyItems(exist, LDTask_1Category.Instance.Get(taskId), false, bag.GetItemByLoc);
            if (!self.RemoveTask1(exist, bag, costs))
            {
                return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
            }
            self.SendToUpdateTask(new HashSet<int>());
            return ErrorCode.ERR_Success;
        }

        /// <summary>
        /// 追踪 / 取消追踪。trackStatus：0 取消，1 追踪。只改已接或已完成的任务。
        /// </summary>
        public static int OnTrackTask(this TaskComponentServer self, int taskId, int taskTable, int trackStatus)
        {
            if (trackStatus != 0 && trackStatus != 1)
            {
                return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Invalid_Data);
            }

            TaskPro taskPro = null;
            if (taskTable == TaskTableType.Task_1)
            {
                taskPro = self.GetTaskById_1(taskId);
            }
            else if (taskTable == TaskTableType.Task_2)
            {
                taskPro = self.GetTaskById_2(taskId);
            }
            else
            {
                return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Invalid_Data);
            }

            if (taskPro == null
                || taskPro.taskStatus == (int)TaskStatuEnum.UnActive
                || taskPro.taskStatus == (int)TaskStatuEnum.Commited)
            {
                return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
            }

            taskPro.TrackStatus = trackStatus;
            if (taskTable == TaskTableType.Task_1)
            {
                self.SendToUpdateTask(new HashSet<int>());
            }
            else if (LDTask_2Category.Instance != null && LDTask_2Category.Instance.Contain(taskId))
            {
                self.SendToUpdateTask(LDTask_2Category.Instance.Get(taskId).Group);
            }
            else
            {
                self.SendToUpdateTask();
            }

            return ErrorCode.ERR_Success;
        }

        /// <summary>
        /// 接取任务
        /// </summary>
        /// <param name="self"></param>
        /// <param name="request"></param>
        /// <param name="response"></param>
        /// <returns></returns>
        public static (TaskPro, int) OnAcceptedTask(this TaskComponentServer self, int taskId)
        {
            if (taskId == 0 || !LDTask_2Category.Instance.Contain(taskId)
                || LDTask_2Category.Instance.Get(taskId).Is_Close == 1)
            {
                return (null, LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail));
            }
            Unit unit = self.GetParent<Unit>();
            bool canget = true; // self.CheckTaskOn(taskId);
            if (!canget)
            {
                Log.Debug($"CanNotGetTask: {unit.DomainZone()} {unit.Id} {taskId}");
                return (null, LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail));
            }
            if (self.IsHaveTask_2(taskId))
            {
                return(null, LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Task_Not_Complete));
            }
            TaskPro taskPro = self.CreateTask_2(taskId);
            return (taskPro, ErrorCode.ERR_Success);
        }

        public static TaskPro GetTaskById_1(this TaskComponentServer self, int taskid)
        {
            for (int i = self.RoleTaskList_1.Count - 1; i >= 0; i--)
            {
                if (self.RoleTaskList_1[i].taskID == taskid)
                {
                    return self.RoleTaskList_1[i];
                }
            }
            return null;
        }

        public static bool IsHaveTask_1(this TaskComponentServer self, int taskId)
        {
            if (self.RoleComoleteTaskList_1.Contains(taskId))
            {
                return true;
            }

            TaskPro exist = self.GetTaskById_1(taskId);
            return exist != null && exist.taskStatus != TaskStatuEnum.UnActive;
        }

        /// <summary>
        /// 创建或重接时按当前配置初始化子任务。没有要求时直接进入待交付状态。
        /// </summary>
        public static TaskPro CreateTask_1(this TaskComponentServer self, int taskid)
        {
            TaskPro task = self.GetTaskById_1(taskid);
            if (task == null)
            {
                task = new TaskPro { taskID = taskid };
                self.RoleTaskList_1.Add(task);
            }
            task.taskStatus = TaskStatuEnum.Accepted;
            task.Requirements.Clear();
            if (TaskHelper.IsTask1(taskid))
            {
                self.InitTask1Progress(task, LDTask_1Category.Instance.Get(taskid));
            }
            return task;
        }

        /// <summary>
        /// Task_1 手动与自动接取共用。先校验接取条件，再汇总子任务 Accept_Reward，一批入包成功后创建进度并确认任选分支。
        /// 接取奖励沿用普通奖励格式和 Item.BagType 分页，任务物品 IfBag=1、BagType=2 时进入任务背包。
        /// NpcId 必须对上表里的 NPC_Accept（表填 0 则不校验 NPC）。已接取请求不重复发奖，登录恢复进度也不发奖。
        /// </summary>
        public static (TaskPro, int) OnAcceptedTask_1(this TaskComponentServer self, int taskId, int npcId)
        {
            if (taskId == 0 || LDTask_1Category.Instance == null || !LDTask_1Category.Instance.Contain(taskId))
            {
                return (null, LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Invalid_Data));
            }

            LDTask_1 ldTask = LDTask_1Category.Instance.Get(taskId);
            if (self.IsHaveTask_1(taskId))
            {
                return (null, LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Task_Not_Complete));
            }

            TaskPro exist = self.GetTaskById_1(taskId);

            if (ldTask.NPC_Accept != 0 && ldTask.NPC_Accept != npcId)
            {
                return (null, LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail));
            }

            Unit unit = self.GetParent<Unit>();
            RoleInfo roleInfo = unit.GetComponent<RoleInfoComponentServer>().RoleInfo;
            if (!TaskHelper.CheckTask1AcceptLevel(ldTask, roleInfo.Lv)
                || !TaskHelper.CheckTask1AcceptOccupation(ldTask.Accept, roleInfo.Occ))
            {
                return (null, LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail));
            }

            if (!self.CanAcceptTask_1(ldTask, exist))
            {
                return (null, LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail));
            }

            // 同时接取所有子任务，先汇总整批奖励，避免后一个子任务背包不足时前面已经发放。
            List<RewardItem> acceptRewards = new List<RewardItem>();
            for (int index = 1; index <= TaskHelper.Task1RequirementCount; index++)
            {
                LDTask_1_Requirement requirement = TaskHelper.GetTask1Requirement(ldTask, index);
                if (requirement == null || string.IsNullOrEmpty(requirement.Accept_Reward))
                {
                    continue;
                }
                acceptRewards.AddRange(ItemNewHelper.GetRewardItems(requirement.Accept_Reward));
            }
            foreach (RewardItem reward in acceptRewards)
            {
                if (!ItemNewHelper.CheckValiedItem(reward) || reward.ItemNum <= 0 || !ItemTradeStatus.CanGrant(reward.ItemFlags))
                {
                    return (null, LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Invalid_Data));
                }
            }
            if (acceptRewards.Count > 0
                && !unit.GetComponent<BagComponentServer>().OnAddItemData(acceptRewards, $"{ItemGetWay.TaskReward}_{taskId}"))
            {
                return (null, LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Bag_Full));
            }

            TaskPro taskPro = self.CreateTask_1(taskId);
            // 创建成功后才确认任选分支，参数或接取条件失败时不关闭其他选项。
            self.SelectTaskBranch_1(taskId);
            return (taskPro, ErrorCode.ERR_Success);
        }

        /// <summary>
        /// 复用共享规则，按每个前置任务的分支记录校验，关闭的任选分支无法通过直接发包接取。
        /// </summary>
        public static bool CanAcceptTask_1(this TaskComponentServer self, LDTask_1 ldTask, TaskPro exist)
        {
            return TaskHelper.CanAcceptTask_1(ldTask, exist, self.RoleComoleteTaskList_1, self.TaskBranches);
        }

        /// <summary>
        /// 无 NPC 后继沿用自动接取流程。任选后继还须 Is_Auto_Accept=1，按前置 Next_Id 顺序逐个尝试，成功一条即锁定同组分支。
        /// 等级独立任务仍须配置自动接取和等级下限；初始任务由客户端入口接取。
        /// 仅为本次新接的任务开启追踪，调用方通过初始化、交付回包或任务更新同步结果。
        /// </summary>
        public static bool AutoAcceptTasks_1(this TaskComponentServer self)
        {
            List<int> candidates = new List<int>();
            foreach (int completedId in self.RoleComoleteTaskList_1)
            {
                if (!LDTask_1Category.Instance.Contain(completedId))
                {
                    continue;
                }
                LDTask_1 parent = LDTask_1Category.Instance.Get(completedId);
                if (parent.Next_Id == null)
                {
                    continue;
                }
                foreach (int nextId in parent.Next_Id)
                {
                    if (!LDTask_1Category.Instance.Contain(nextId))
                    {
                        continue;
                    }
                    LDTask_1 next = LDTask_1Category.Instance.Get(nextId);
                    if (parent.Next_Id_Type == TaskNextType.Choose && next.Is_Auto_Accept != 1)
                    {
                        continue;
                    }
                    if (!candidates.Contains(nextId))
                    {
                        candidates.Add(nextId);
                    }
                }
            }
            foreach (LDTask_1 config in LDTask_1Category.Instance.GetAll().Values)
            {
                if (config.Is_Auto_Accept == 1 && config.Accept_Lv_Min > 0 && !candidates.Contains(config.Id))
                {
                    candidates.Add(config.Id);
                }
            }

            bool accepted = false;
            int initialTaskId = LDGlobalValueCategory.Instance.GetInt(GlobalValueKey.Global_Initial_Task);
            foreach (int taskId in candidates)
            {
                LDTask_1 config = LDTask_1Category.Instance.Get(taskId);
                if (config.NPC_Accept != 0 || config.Id == initialTaskId || self.IsHaveTask_1(config.Id))
                {
                    continue;
                }

                (TaskPro task, int error) = self.OnAcceptedTask_1(config.Id, 0);
                if (error != ErrorCode.ERR_Success)
                {
                    continue;
                }
                task.TrackStatus = 1;
                accepted = true;
            }
            return accepted;
        }

        /// <summary>手动或自动接取成功时，保存所有已交付任选前置的选择。放弃任务不删除记录，重登后继续关闭其他分支。</summary>
        private static void SelectTaskBranch_1(this TaskComponentServer self, int taskId)
        {
            foreach (int completedId in self.RoleComoleteTaskList_1)
            {
                if (!LDTask_1Category.Instance.Contain(completedId))
                {
                    continue;
                }
                LDTask_1 parent = LDTask_1Category.Instance.Get(completedId);
                if (parent.Next_Id_Type != TaskNextType.Choose || !TaskHelper.Task1PointsTo(parent, taskId)
                    || TaskHelper.GetTask1Branch(self.TaskBranches, completedId) != null)
                {
                    continue;
                }
                self.TaskBranches.Add(new TaskBranchPro { ParentTaskId = completedId, SelectedTaskId = taskId });
            }
        }

        /// <summary>
        /// 前置任务交付成功后解锁后继。0 全开、2 任选均由已交付记录解锁；任选等接取成功后再确认选择。
        /// 1 随机只在此处抽一次，并按前置任务保存结果，另一条链推进、查询、放弃或重登都不重抽。
        /// 随机候选仅排除无效、重复、已接和已领奖的任务，不按玩家当前等级或职业改变随机结果。
        /// </summary>
        public static void UnlockNextTasks_1(this TaskComponentServer self, LDTask_1 ldTask)
        {
            if (ldTask == null || ldTask.Next_Id == null || ldTask.Next_Id_Type != TaskNextType.Random
                || TaskHelper.GetTask1Branch(self.TaskBranches, ldTask.Id) != null)
            {
                return;
            }

            List<int> nextIds = new List<int>();
            foreach (int nextId in ldTask.Next_Id)
            {
                if (nextId <= 0 || !LDTask_1Category.Instance.Contain(nextId) || self.IsHaveTask_1(nextId)
                    || self.RoleComoleteTaskList_1.Contains(nextId) || nextIds.Contains(nextId))
                {
                    continue;
                }
                nextIds.Add(nextId);
            }
            if (nextIds.Count == 0)
            {
                return;
            }

            self.TaskBranches.Add(new TaskBranchPro
            {
                ParentTaskId = ldTask.Id,
                SelectedTaskId = nextIds[RandomHelper.RandomNumber(0, nextIds.Count)],
            });
        }

        public static TaskPro OnGetDailyTask(this TaskComponentServer self, int taskId)
        {
            TaskPro taskPro = self.CreateTask_2(taskId);
            return taskPro;
        }

        public static string GetMainTaskId(this TaskComponentServer self)
        {
            return "无";
        }

        public static List<TaskPro> GetTaskList_2(this TaskComponentServer self, int taskType)
        { 
            List<TaskPro> taskPros = new List<TaskPro>();
            for (int i = 0; i < self.RoleTaskList_2.Count; i++)
            {
                TaskPro taskPro = self.RoleTaskList_2[i];
                if (taskPro.GetTaskGroupType() != (int)taskType)
                {
                    continue;
                }
                taskPros.Add(taskPro);
            }
            return taskPros;
        }

        public static bool IsItemTask(this TaskComponentServer self, int monsterid)
        {
            int taskId = 0;
            switch (monsterid)
            {
                case 41001008:
                    taskId = 30010013; //矿工的袋子
                    break;
                case 41001010:
                    taskId = 30010010;//解毒草
                    break;
                case 41002001:
                    taskId = 30020102;//清水
                    break;
                default:
                    break;
            }

            for (int i = 0; i < self.RoleTaskList_2.Count; i++)
            {
                if (self.RoleTaskList_2[i].taskID == taskId)
                {
                    return self.RoleTaskList_2[i].taskStatus == (int)TaskStatuEnum.Accepted;
                }
            }
            return false;
        }

        public static bool IsHaveTask_2(this TaskComponentServer self, int taskId)
        {
            if (self.RoleComoleteTaskList_2.Contains(taskId))
            {
                return true;
            }
            for (int i = 0; i < self.RoleTaskList_2.Count; i++)
            {
                if (self.RoleTaskList_2[i].taskID == taskId)
                {
                    return true;
                }
            }
            return false;
        }

        public static TaskPro CreateTask_2(this TaskComponentServer self, int taskid)
        {
            TaskPro taskPro = new TaskPro();
            taskPro.taskID = taskid;
            taskPro.taskTargetNum_1 = 0;
            taskPro.taskStatus = self.RoleComoleteTaskList_2.Contains(taskid)
                    ? (int)TaskStatuEnum.Commited
                    : (int)TaskStatuEnum.Accepted;
            self.RoleTaskList_2.Add(taskPro);
            self.RefreshRoleLevelTaskProgress(taskPro);
            return taskPro;
        }

        /// <summary>创建任务及初始化回包前，按当前角色等级校正可记账的未完成等级条件，并判断是否完成。</summary>
        public static void RefreshRoleLevelTaskProgress(this TaskComponentServer self, TaskPro taskPro)
        {
            if (taskPro.taskStatus != TaskStatuEnum.Accepted)
            {
                return;
            }

            LDTask_2 ldTask = LDTask_2Category.Instance.Get(taskPro.taskID);
            if (ldTask.Condition_Type != TastConditionType.PlayerLv_1 || ldTask.Param2 != 0
                || !TaskHelper.ShouldRecordTaskProgress(self.RoleTaskList_2, self.RoleComoleteTaskList_2, taskPro))
            {
                return;
            }

            int roleLevel = self.GetParent<Unit>().GetComponent<RoleInfoComponentServer>().RoleInfo.Lv;
            ApplyConditionProgress(taskPro, ldTask.Condition_Type, ldTask.Param1, roleLevel);
        }

        public static List<TaskPro> GetTrackTaskList_2(this TaskComponentServer self)
        {
            List<TaskPro> taskPros = new List<TaskPro>();
            for (int i = self.RoleTaskList_2.Count - 1; i >= 0; i--)
            {
                if (self.RoleTaskList_2[i].TrackStatus == 1)
                {
                    taskPros.Add(self.RoleTaskList_2[i]);
                }
            }
            return taskPros;
        }

        public static TaskPro GetTaskById_2(this TaskComponentServer self, int taskid)
        {
            for (int i = self.RoleTaskList_2.Count - 1; i >= 0; i--)
            {
                if (self.RoleTaskList_2[i].taskID == taskid)
                {
                    return self.RoleTaskList_2[i];
                }
            }
            return null;
        }

        public static int GetPointProgressCurrent(this TaskComponentServer self, LDTask_2 ldTask)
        {
            if (ldTask == null)
            {
                return 0;
            }

            Unit unit = self.GetParent<Unit>();
            if (TaskHelper.IsActivityTask(ldTask))
            {
                RoleDailyDataComponentServer dailyData = unit?.GetComponent<RoleDailyDataComponentServer>();
                if (dailyData == null)
                {
                    return 0;
                }

                return ldTask.Condition_Type == TastConditionType.WeekActivityNumber_132
                        ? dailyData.GetWeeklyActivePoint()
                        : dailyData.GetDailyActivePoint();
            }

            if (TaskHelper.IsExtraCurrencyTask(ldTask))
            {
                RoleInfo roleInfo = unit?.GetComponent<RoleInfoComponentServer>()?.RoleInfo;
                int itemId = TaskHelper.GetConditionInspect(ldTask.Condition_Type);
                return (int)RoleCurrencyHelper.Get(roleInfo, itemId);
            }

            return 0;
        }
        
        public static int CheckGiveItemTask (this TaskComponentServer self, int TargetType, int[] Target, int[] TargetValue, long BagInfoID, TaskPro taskPro)
        {
            Unit unit = self.GetParent<Unit>();
            ////收集道具的任务
            //if (TargetType == (int)TastConditionType.ItemID_Number_2)
            //{
            //    BagComponentServer bagComponentServer = unit.GetComponent<BagComponentServer>();
            //    int needid = Target[0];
            //    int neednumber = TargetValue[0];
            //    int curnumber = (int)bagComponentServer.GetItemNumber(ItemBigType.Type_Item, needid);
            //    if (curnumber < neednumber)
            //    {
            //        return ErrorCode.ERR_ItemNotEnoughError;
            //    }

            //    bagComponentServer.OnCostItemData($"{needid};{neednumber}", ItemLocType.ItemLocBag, ItemGetWay.TaskCountry  );
            //    return ErrorCode.ERR_Success;
            //}
            return taskPro.taskStatus == (int)(TaskStatuEnum.Completed)? ErrorCode.ERR_Success : LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
            //return ErrorCode.ERR_Success; 
        }

        static void AppendCommitRewards(List<RewardItem> rewardOut, List<RewardItem> rewardItems)
        {
            if (rewardOut == null || rewardItems == null)
            {
                return;
            }

            for (int i = 0; i < rewardItems.Count; i++)
            {
                rewardOut.Add(rewardItems[i]);
            }
        }

        //领取奖励
        public static int OnCommitTask_2(this TaskComponentServer self, C2M_TaskCommitRequest request, List<RewardItem> rewardOut)
        {
            int taskid = request.TaskId;
            Unit unit = self.GetParent<Unit>();
            RoleInfoComponentServer roleInfoComponent = unit.GetComponent<RoleInfoComponentServer>();
            BagComponentServer bagComponentServer = unit.GetComponent<BagComponentServer>();
            TaskPro taskPro = self.GetTaskById_2(taskid);
            if (taskPro == null)
            {
                return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
            }

            if (taskPro.taskStatus == (int)TaskStatuEnum.Commited)
            {
                return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
            }

            if (!UnionHelper.IsUnionWorkTask(taskid) && self.RoleComoleteTaskList_2.Contains(taskid))
            {
                return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
            }

            LDTask_2 commitLdTask = LDTask_2Category.Instance.Get(taskid);
            if (commitLdTask.Is_Close == 1)
            {
                return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
            }

            if (TaskHelper.IsPointProgressTask(commitLdTask))
            {
                int curPoint = self.GetPointProgressCurrent(commitLdTask);
                if (curPoint < commitLdTask.Param1)
                {
                    return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
                }
            }
            else if (taskPro.taskStatus != (int)TaskStatuEnum.Completed)
            {
                return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
            }

            List<RewardItem> rewardItems = TaskHelper.GetTaskRewardItems(roleInfoComponent.RoleInfo.Occ, taskid);
            if (!bagComponentServer.CanAddItemData(rewardItems))
            {
                return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Bag_Full);
            }

            int checkError = 0;/// self.CheckGiveItemTask(0, null, 0, request.BagInfoID,taskPro);
            if (checkError != ErrorCode.ERR_Success)
            {
                return checkError;
            }
            
            //for (int i = self.RoleTaskList_2.Count - 1; i >= 0; i--)
            //{
            //    if (self.RoleTaskList_2[i].taskID == taskid)
            //    {
            //        self.RoleTaskList_2.RemoveAt(i);
            //    }
            //}
            taskPro.taskStatus = (int)TaskStatuEnum.Commited;
            if (UnionHelper.IsUnionWorkTask(taskid) || !self.RoleComoleteTaskList_2.Contains(taskid))
            {
                self.RoleComoleteTaskList_2.Add(taskid);
            }

            TaskRewardHelper.GrantTaskCommitRewards(unit, rewardItems);
            AppendCommitRewards(rewardOut, rewardItems);
            int exp = ExpHelper.EvaluateRewardFormula(
                    commitLdTask.Exp_Role_Param1,
                    commitLdTask.Exp_Role_Param2,
                    commitLdTask.Exp_Role_Param3,
                    roleInfoComponent.RoleInfo.Lv);
            if (exp > 0)
            {
                // 统一入口先结算经验和升级，再推送经验余额供客户端刷新。
                roleInfoComponent.UpdateRoleData(UserDataType.Exp, exp.ToString(), getWay: ItemGetWay.TaskReward, itemId: ExpId.Role);
            }

            if (UnionHelper.IsUnionWorkTask(taskid))
            {
                self.RollNextUnionWorkTaskId();
            }

            self.SendToUpdateTask(commitLdTask.Group);
            return ErrorCode.ERR_Success;
        }

        public static int OnCommitTask_1(this TaskComponentServer self, C2M_TaskCommitRequest request, List<RewardItem> rewardOut)
        {
            int taskid = request.TaskId;
            if (LDTask_1Category.Instance == null || !LDTask_1Category.Instance.Contain(taskid))
            {
                return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Invalid_Data);
            }

            Unit unit = self.GetParent<Unit>();
            RoleInfoComponentServer roleInfoComponent = unit.GetComponent<RoleInfoComponentServer>();
            BagComponentServer bagComponentServer = unit.GetComponent<BagComponentServer>();
            TaskPro taskPro = self.GetTaskById_1(taskid);
            if (taskPro == null)
            {
                return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
            }

            if ((taskPro.taskStatus != TaskStatuEnum.Accepted && taskPro.taskStatus != TaskStatuEnum.Completed)
                || self.RoleComoleteTaskList_1.Contains(taskid))
            {
                return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
            }

            LDTask_1 ldTask = LDTask_1Category.Instance.Get(taskid);
            int finishNpc = TaskHelper.GetTask1FinishNpc(ldTask);
            if (finishNpc != 0 && request.NpcId != finishNpc)
            {
                return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
            }

            // 领主任务奖励前重新核对背包和每个已交付标记，不能仅信旧的 Completed。
            self.RefreshTask1Items(taskPro, ldTask);
            if (taskPro.taskStatus != TaskStatuEnum.Completed)
            {
                return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Task_Not_Complete);
            }

            List<RewardItem> rewardItems = TaskHelper.GetTaskRewardItems_1(roleInfoComponent.RoleInfo.Occ, taskid, request.RewardIndex, true);
            if (rewardItems == null)
            {
                return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Invalid_Data);
            }

            // 共用解析在末尾依次追加 Gold_1、Gold_2；服务端按非绑金币(4)、绑定金币(5)发放。
            int fixedRewardIndex = rewardItems.Count - (ldTask.Gold_1 > 0 ? 1 : 0) - (ldTask.Gold_2 > 0 ? 1 : 0);
            if (ldTask.Gold_1 > 0)
            {
                rewardItems[fixedRewardIndex++].ItemID = ResourceItemId.Gold;
            }
            if (ldTask.Gold_2 > 0)
            {
                rewardItems[fixedRewardIndex].ItemID = ResourceItemId.BindGold;
            }

            // 技能点是固定奖励，按 Skill_Point_Param3 发放 Item 10，不参与任选奖励。
            if (ldTask.Skill_Point_Param3 > 0)
            {
                rewardItems.Add(new RewardItem()
                {
                    ItemType = ItemBigType.Type_Item,
                    ItemID = ResourceItemId.Sp,
                    ItemNum = ldTask.Skill_Point_Param3,
                    ItemFlags = ItemTradeStatus.Tradable,
                });
            }

            List<RewardItem> costs = TaskHelper.GetTask1DestroyItems(taskPro, ldTask, true, bagComponentServer.GetItemByLoc);
            if (!TaskHelper.CanReceiveTask1Rewards(rewardItems, costs, bagComponentServer.GetItemByLoc, bagComponentServer.GetBagLeftCell))
            {
                return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Bag_Full);
            }
            if (!self.RemoveTask1(taskPro, bagComponentServer, costs))
            {
                return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
            }
            taskPro.taskStatus = (int)TaskStatuEnum.Commited;
            if (!self.RoleComoleteTaskList_1.Contains(taskid))
            {
                self.RoleComoleteTaskList_1.Add(taskid);
            }

            TaskRewardHelper.GrantTaskCommitRewards(unit, rewardItems);
            AppendCommitRewards(rewardOut, rewardItems);
            int exp = ExpHelper.EvaluateRewardFormula(
                    ldTask.Exp_Role_Param1,
                    ldTask.Exp_Role_Param2,
                    ldTask.Exp_Role_Param3,
                    roleInfoComponent.RoleInfo.Lv);
            if (exp > 0)
            {
                // 统一入口先结算经验和升级，再推送经验余额供客户端刷新。
                roleInfoComponent.UpdateRoleData(UserDataType.Exp, exp.ToString(), getWay: ItemGetWay.TaskReward, itemId: ExpId.Role);
            }

            self.UnlockNextTasks_1(ldTask);
            // 前置交付后立即接取符合条件的无NPC任务，随本次任务列表更新一并推送。
            self.AutoAcceptTasks_1();
            self.SendToUpdateTask(new HashSet<int>());
            return ErrorCode.ERR_Success;
        }

        /// <summary>
        /// 转职
        /// </summary>
        /// <param name="self"></param>
        public static void OnChangeOccTwo(this TaskComponentServer self)
        {
        }

        /// <summary>
        /// 制造
        /// </summary>
        public static void OnMakeItem(this TaskComponentServer self)
        {
           
        }

        /// <summary>
        /// 宠物洗练
        /// </summary>
        /// <param name="self"></param>
        public static void OnPetXiLian(this TaskComponentServer self, PetInfo rolePetInfo)
        {
           
        }

        public static void OnPetHeCheng(this TaskComponentServer self, PetInfo rolePetInfo)
        {
            int combat = PetHelper.PetPingFen(rolePetInfo);
        }

        /// <summary>
        /// 获得宠物
        /// </summary>
        /// <param name="self"></param>
        public static void OnGetPet(this TaskComponentServer self, PetInfo rolePetInfo)
        {
        }

        /// <summary>
        /// 道具洗练（次数）
        /// </summary>
        public static void OnEquipXiLian(this TaskComponentServer self, int times)
        {
        }

        /// <summary>
        /// 宠物蛋孵化
        /// </summary>
        public static void OnPetEggOpen(this TaskComponentServer self, int eggItemId)
        {
        }

        /// <summary>
        /// 打造装备
        /// </summary>
        public static void OnMakeEquip(this TaskComponentServer self, int quality)
        {
            
        }


        public static void OnConsignShangJia(this TaskComponentServer self)
        {
            self.TriggerTaskEvent(TastConditionType.ConsignShangJiaCount_842, 1, 0);
        }

        /// <summary>
        /// 111/112 按本次金额累计。113 累计充值天数：同一游戏日只记 1 次。
        /// </summary>
        public static void OnRechargeDay(this TaskComponentServer self, int rechargeNumber = 0, bool newRechargeDay = false)
        {
            if (rechargeNumber > 0)
            {
                self.TriggerTaskEvent(TastConditionType.DayRechageNumber_111, rechargeNumber, 0);
                self.TriggerTaskEvent(TastConditionType.DayTotalRecharge_112, rechargeNumber, 0);
            }

            if (newRechargeDay)
            {
                self.TriggerTaskEvent(TastConditionType.RechageDayNumber_113, 1, 0);
            }
        }

        /// <summary>
        /// 宠物天梯胜利（仅任务进度；发奖走 DungeonSettlementHelper）
        /// </summary>
        public static void OnPetTianTiWin(this TaskComponentServer self)
        {
        }

        /// <summary>
        /// 宠物天梯排名
        /// </summary>
        public static void OnPetTianTiRank(this TaskComponentServer self, int rankId)
        {
        }

        /// <summary>
        /// 宠物副本通关（仅任务进度；发奖/宠物记录走 DungeonSettlementHelper）
        /// </summary>
        public static void OnPetFubenWin(this TaskComponentServer self, int petFubenId)
        {
        }

        /// <summary>
        /// 组队副本结算任务侧
        /// </summary>
        public static void OnTeamDungeonSettle(this TaskComponentServer self, int sceneId, int hurtRate)
        {
            self.OnPassTeamFuben();
        }

        /// <summary>在线时长，一分钟一次。</summary>
        public static void OnLineTime(this TaskComponentServer self, int time)
        {
            self.NotifyCondition(TastConditionType.ToDayOnLineTime_105, self.OnLineTime, time);
            self.TriggerTaskEvent(TastConditionType.TaskOnLineTime_106, time, 0);
        }

        /// <summary>
        /// 道具回收
        /// </summary>
        /// <param name="self"></param>
        public static void OnItemHuiShow(this TaskComponentServer self, int itemNumber)
        {
        }

        /// <summary>
        /// 消耗金币
        /// </summary>
        /// <param name="self"></param>
        public static void OnCostCoin(this TaskComponentServer self, int costCoin)
        {
            if (costCoin >= 0)
                return;
        }

        public static void OnHomeLevel(this TaskComponentServer self, int homeLv, int delta = 0)
        {
            self.NotifyCondition(TastConditionType.HomeLevel_861, homeLv, delta);
        }

        /// <summary>
        /// 121 战力：覆盖为历史最高战力。
        /// 122 战力提升：只累计历史最高被抬高的部分。接取时进度为 0，相当于以当时的最高值为初始值，回落不记。
        /// </summary>
        public static void OnCombatToValue(this TaskComponentServer self, int maxCombat, int delta = 0)
        {
            self.NotifyCondition(TastConditionType.CombatRechage_121, maxCombat, 0);
            if (delta > 0)
            {
                self.NotifyCondition(TastConditionType.CombatIncrease_122, maxCombat, delta);
            }
        }

        /// <summary>
        /// 通关副本
        /// </summary>
        /// <param name="self"></param>
        /// <param name="difficulty"></param>
        /// <param name="chapterid"></param>
        /// <param name="star"></param>
        public static void OnPassFuben(this TaskComponentServer self, int difficulty, int chapterid, int star)
        {
        }

        public static void OnWinCampBattle(this TaskComponentServer self)
        {
        }

        public static void OnPassTeamFuben(this TaskComponentServer self)
        {
        }

        public static void OnOpenBox(this TaskComponentServer self)
        {
        }

        public static void OnFuMo(this TaskComponentServer self, int quality)
        {
        }

        public static void OnQiangHua(this TaskComponentServer self, int qiangHuaLevel)
        {
        }

        public static void OnJoinUnion(this TaskComponentServer self)
        {
            self.TriggerTaskEvent(TastConditionType.JionUnion_880, 1, 0);
        }

        public static void OnWearEquip(this TaskComponentServer self)
        {
            self.TriggerTaskEvent(TastConditionType.WearEquip_401, 1, 0);
        }

        /// <summary>发言已通过聊天服校验。910 任意频道，911 按 ChannelId。</summary>
        public static void OnSendChat(this TaskComponentServer self, int channelId)
        {
            self.TriggerTaskEvent(TastConditionType.SendChat_910, 1, 0);
            self.TriggerTaskEvent(TastConditionType.SendChannelChat_911, 1, channelId);
        }

        /// <summary>好友申请已写入对方申请列表。</summary>
        public static void OnSendFriendRequest(this TaskComponentServer self)
        {
            self.TriggerTaskEvent(TastConditionType.SendFriendRequest, 1, 0);
        }

        public static void OnFriendPassFuben(this TaskComponentServer self)
        {
            
        }

        public static void OnPetMineBattle(this TaskComponentServer self, int result)
        {
        }

        public static void OnDuiHuanGold(this TaskComponentServer self, int diamond)
        {
           
        }

        public static void OnCombatRank(this TaskComponentServer self, int rankId)
        {
            
        }

        public static void OnBattleUseItem(this TaskComponentServer self)
        {
           
        }

        public static void OnPetUseSkillBook(this TaskComponentServer self)
        {
          
        }

        public static void OnPetXiLianCrystal(this TaskComponentServer self)
        {
           
        }

        public static async ETTask UpdateUnionRaceRank(this TaskComponentServer self)
        {
            Unit unit = self.GetParent<Unit>();
            RoleInfoComponentServer roleInfo = unit.GetComponent<RoleInfoComponentServer>();
            await ETTask.CompletedTask;
        }

        public static void OnConsignBuy(this TaskComponentServer self, BagInfo bagInfo)
        {
            if (bagInfo.ItemType == ItemBigType.Type_Item && bagInfo.ItemID == ResourceItemId.Gold)
            {
                self.TriggerTaskEvent(TastConditionType.ConsignBuyCoinCount_841, bagInfo.ItemNum, 0);
            }
            else
            {
                self.TriggerTaskEvent(TastConditionType.ConsignBuyItemCount_840, 1, 0);
            }
        }

        //击杀怪物可触发多种类型的任务
        public static void OnKillUnit(this TaskComponentServer self, Unit bekill, int sceneType)
        {
            if (bekill == null || bekill.IsDisposed)
                return;

            Unit unit = self.GetParent<Unit>();
            if (bekill.Type == UnitType.Player && sceneType == MapTypeEnum.Battle)
            {
           
            }
            if (bekill.Type == UnitType.Player && sceneType == MapTypeEnum.UnionRace)
            {
            
                self.UpdateUnionRaceRank().Coroutine();
            }

            if (bekill.Type == UnitType.Monster)
            {
                int unitconfigId = bekill.ConfigId;
                LDMonster ldMonster = LDMonsterCategory.Instance.Get(unitconfigId);
                int monsterType = ldMonster.Type;
                Scene domainScene = unit.DomainScene();
                MapComponent mapComponent = domainScene.GetComponent<MapComponent>();
                int fubenDifficulty = FubenDifficulty.None;
                if (mapComponent.MapTypeEnum == (int)MapTypeEnum.LocalDungeon)
                {
                    fubenDifficulty = domainScene.GetComponent<LocalDungeonComponent>().FubenDifficulty;
                }

                self.TriggerTaskEvent(TastConditionType.KillMonsterByNumber_210, 1, 0);
                if (monsterType == MonsterTypeEnum.Elite)
                {
                    self.TriggerTaskEvent(TastConditionType.KillEliteMonster_212, 1, 0);
                }
                else if (monsterType == MonsterTypeEnum.Boss)
                {
                    self.TriggerTaskEvent(TastConditionType.KillBossMonster_213, 1, 0);
                }
                else
                {
                    self.TriggerTaskEvent(TastConditionType.KillNormalMonster_211, 1, 0);
                }

                self.TriggerTaskEvent(TastConditionType.KillMonsterShowNumber_215, 1, unitconfigId);
                self.TriggerTaskEvent(TastConditionType.KillMonsterNoShowNumber_216, 1, unitconfigId);
                // 217 同 215：击杀配置的怪物 ID 时推进，不额外按怪物类型筛选。
                self.TriggerTaskEvent(TastConditionType.KillMonsterLord_217, 1, unitconfigId);
            }
        }

        //等级更新
        public static void OnUpdateLevel(this TaskComponentServer self, int rolelv)
        {
            self.NotifyCondition(TastConditionType.PlayerLv_1, rolelv);
        }

        public static void OnUpdateVipLevel(this TaskComponentServer self, int vipLevel)
        {
            self.NotifyCondition(TastConditionType.VipLevel_5, vipLevel);
        }


        /// <summary>
        /// 每次登录：清无效任务，缺的 Group 补建；新建等级任务读取当前等级，其余进度仍按事件更新。
        /// 101/102 只在 OnDailyReset。
        /// </summary>
        public static void OnLogin(this TaskComponentServer self)
        {
            for (int i = self.RoleTaskList_2.Count - 1; i >= 0; i--)
            {
                if (!LDTask_2Category.Instance.Contain(self.RoleTaskList_2[i].taskID))
                {
                    self.RoleTaskList_2.RemoveAt(i);
                }
            }

            if (LDTask_1Category.Instance != null)
            {
                for (int i = self.RoleTaskList_1.Count - 1; i >= 0; i--)
                {
                    TaskPro taskPro = self.RoleTaskList_1[i];
                    if (!LDTask_1Category.Instance.Contain(taskPro.taskID)
                        || taskPro.taskStatus == (int)TaskStatuEnum.Commited
                        || self.RoleComoleteTaskList_1.Contains(taskPro.taskID))
                    {
                        self.RoleTaskList_1.RemoveAt(i);
                        continue;
                    }
                    if (taskPro.taskStatus == TaskStatuEnum.Accepted || taskPro.taskStatus == TaskStatuEnum.Completed)
                    {
                        self.InitTask1Progress(taskPro, LDTask_1Category.Instance.Get(taskPro.taskID));
                    }
                }

                for (int i = self.RoleComoleteTaskList_1.Count - 1; i >= 0; i--)
                {
                    if (!LDTask_1Category.Instance.Contain(self.RoleComoleteTaskList_1[i]))
                    {
                        self.RoleComoleteTaskList_1.RemoveAt(i);
                    }
                }
            }

            self.ClearUnionWorkOnlineTasks(false);
            self.InitAllTaskGroups();
        }


        //OnDailyReset 每日数据重置在这处理。  每次登录走onlogin
        /// <summary>
        /// 101 累计登录天数、102 今日登录。只在日清时调用：跨天登录(1)、在线 5 点(2)、首次初始化(0)。
        /// 同天重登、C2M_TaskOnLogin 不会进 OnDailyReset，因此不会重复加。
        /// </summary>
        public static void TriggerDailyLoginTaskEvents(this TaskComponentServer self)
        {
            self.TriggerTaskEvent(TastConditionType.LoginDayNymber_101, 1, 0);
            self.TriggerTaskEvent(TastConditionType.LoginToday_102, 1, 0);
        }

        //收集道具
        public static void OnGetItemForWarehouse(this TaskComponentServer self, int itemId)
        {
        }

        //累计获得道具数量
        public static void OnGetItemNumber(this TaskComponentServer self, int getWay, int itembigType,  int itemId,int itemNumber)
        {
            if (itemId == 1 || (getWay != ItemGetWay.ReceieMail && getWay != ItemGetWay.PaiMaiSell))
            {
            }
        }

        /// <summary>只重算本次背包变动涉及的要求。提交时延迟到扣除和标记都成功后统一刷新。</summary>
        public static void OnGetItem_2(this TaskComponentServer self, int itemType, int itemId)
        {
            if (self.TaskEventBatchDepth > 0)
            {
                self.TaskItemsPending = true;
                return;
            }
            if (self.RefreshAllTask1Items(itemType, itemId))
            {
                self.SendToUpdateTask(new HashSet<int>());
            }
        }

        // Begin → 合并 Trigger；End → Flush。怕漏 End 时请用 using (self.TaskEventBatch()) { ... }
        /// <summary>
        /// 任务事件批处理作用域，离开 using 自动 End/Flush。仅限 Component 内部 OnXxx 使用。
        /// </summary>
        public static TaskEventBatchScope TaskEventBatch(this TaskComponentServer self)
        {
            return new TaskEventBatchScope(self);
        }

        /// <summary>
        /// 开始任务事件批处理。优先用 TaskEventBatch() + using。
        /// </summary>
        public static void BeginTaskEventBatch(this TaskComponentServer self)
        {
            self.TaskEventBatchDepth++;
        }

        /// <summary>
        /// 结束任务事件批处理（支持嵌套）。优先用 TaskEventBatch() + using。
        /// </summary>
        public static void EndTaskEventBatch(this TaskComponentServer self)
        {
            if (self.TaskEventBatchDepth <= 0)
            {
                return;
            }
            self.TaskEventBatchDepth--;
            if (self.TaskEventBatchDepth == 0)
            {
                if (self.TaskItemsPending)
                {
                    self.TaskItemsPending = false;
                    self.RefreshAllTask1Items();
                    self.SendToUpdateTask(new HashSet<int>());
                }
                self.FlushTaskEventBatch();
            }
        }

        /// <summary>
        /// 数值变化时推进任务。覆盖写 current，累计加 delta，由 Task_Condition.Type 决定。
        /// </summary>
        public static void NotifyCondition(this TaskComponentServer self, int conditionType, int current, int delta = 0)
        {
            bool overrideMode = GetConditionMode(conditionType) == TaskConditionMode.Override;
            if (!overrideMode && delta <= 0)
            {
                return;
            }

            self.TriggerTaskEvent(conditionType, overrideMode ? current : delta, 0);
        }

        public static void TriggerTaskEvent(this TaskComponentServer self, int conditionType, int param1, int param2)
        {
            self.ApplyTaskEvent(conditionType, param1, param2);
        }

        private static int GetConditionMode(int conditionType)
        {
            if (LDTask_ConditionCategory.Instance == null || !LDTask_ConditionCategory.Instance.Contain(conditionType))
            {
                return TaskConditionMode.Accumulate;
            }

            return LDTask_ConditionCategory.Instance.Get(conditionType).Type;
        }

        private static void ApplyConditionProgress(TaskPro taskPro, int conditionType, int targetValue, int value)
        {
            if (GetConditionMode(conditionType) == TaskConditionMode.Override)
            {
                taskPro.taskTargetNum_1 = value;
            }
            else
            {
                taskPro.taskTargetNum_1 += value;
            }

            bool completed = taskPro.taskTargetNum_1 >= targetValue;
            taskPro.taskStatus = completed ? (int)TaskStatuEnum.Completed : (int)TaskStatuEnum.Accepted;
        }

        /// <summary>普通事件按配置覆盖或累加当前要求，更新完成标记后再判断整个任务。</summary>
        private static void ApplyTask1SlotProgress(TaskPro taskPro, LDTask_1 ldTask, TaskRequirementPro progress, LDTask_1_Requirement requirement, int value)
        {
            progress.Progress = GetConditionMode(requirement.Condition_Type) == TaskConditionMode.Override ? value : progress.Progress + value;
            progress.Completed = progress.Progress >= Math.Max(1, requirement.Param1);
            taskPro.RefreshTask1Status(ldTask);
        }

        private static void CompleteTask1Progress(this TaskComponentServer self, TaskPro taskPro, LDTask_1 ldTask)
        {
            foreach (TaskRequirementPro progress in taskPro.Requirements)
            {
                LDTask_1_Requirement requirement = TaskHelper.GetTask1Requirement(ldTask, progress.RequirementIndex);
                if (requirement == null || TaskHelper.IsTask1ItemCondition(requirement.Condition_Type))
                {
                    continue;
                }

                progress.Progress = Math.Max(1, requirement.Param1);
                progress.Completed = true;
            }

            taskPro.RefreshTask1Status(ldTask);
        }

        /// <summary>
        /// 只给已接取的 Task_1 记事件进度。物品条件由背包和单独提交入口处理。
        /// </summary>
        private static bool ApplyTask1Progress(this TaskComponentServer self, int conditionType, int param1, int param2)
        {
            if (TaskHelper.IsTask1ItemCondition(conditionType))
            {
                return false;
            }
            bool changed = false;
            for (int i = 0; i < self.RoleTaskList_1.Count; i++)
            {
                TaskPro taskPro = self.RoleTaskList_1[i];
                if (taskPro.taskStatus != (int)TaskStatuEnum.Accepted)
                {
                    continue;
                }

                if (!LDTask_1Category.Instance.Contain(taskPro.taskID))
                {
                    continue;
                }

                LDTask_1 ldTask = LDTask_1Category.Instance.Get(taskPro.taskID);
                foreach (TaskRequirementPro progress in taskPro.Requirements)
                {
                    LDTask_1_Requirement requirement = TaskHelper.GetTask1Requirement(ldTask, progress.RequirementIndex);
                    if (requirement == null || requirement.Condition_Type != conditionType || requirement.Param2 != param2)
                    {
                        continue;
                    }

                    ApplyTask1SlotProgress(taskPro, ldTask, progress, requirement, param1);
                    changed = true;
                }
            }
            return changed;
        }

        private static void FlushTaskEventBatch(this TaskComponentServer self)
        {
            if (self.TaskEventCoalesce.Count == 0)
            {
                return;
            }

            self.PendingTaskUpdateGroups.Clear();
            self.FlushTaskEventBatch_2();
            bool updateTask1 = self.FlushTaskEventBatch_1();
            self.TaskEventCoalesce.Clear();
            self.FlushPendingTaskUpdates(updateTask1);
        }

        private static bool FlushTaskEventBatch_1(this TaskComponentServer self)
        {
            bool changed = false;
            for (int i = 0; i < self.RoleTaskList_1.Count; i++)
            {
                TaskPro taskPro = self.RoleTaskList_1[i];
                if (taskPro.taskStatus != (int)TaskStatuEnum.Accepted)
                {
                    continue;
                }

                if (!LDTask_1Category.Instance.Contain(taskPro.taskID))
                {
                    continue;
                }

                LDTask_1 ldTask = LDTask_1Category.Instance.Get(taskPro.taskID);
                foreach (TaskRequirementPro progress in taskPro.Requirements)
                {
                    LDTask_1_Requirement requirement = TaskHelper.GetTask1Requirement(ldTask, progress.RequirementIndex);
                    if (requirement == null)
                    {
                        continue;
                    }

                    if (TaskHelper.IsTask1ItemCondition(requirement.Condition_Type)
                        || !self.TaskEventCoalesce.TryGetValue((requirement.Condition_Type, requirement.Param2), out int delta))
                    {
                        continue;
                    }

                    ApplyTask1SlotProgress(taskPro, ldTask, progress, requirement, delta);
                    changed = true;
                }
            }

            return changed;
        }

        private static void FlushTaskEventBatch_2(this TaskComponentServer self)
        {
            for (int i = 0; i < self.RoleTaskList_2.Count; i++)
            {
                TaskPro taskPro = self.RoleTaskList_2[i];
                if (taskPro.taskStatus >= (int)TaskStatuEnum.Completed)
                {
                    continue;
                }

                LDTask_2 ldTask = LDTask_2Category.Instance.Get(taskPro.taskID);
                if (!self.TaskEventCoalesce.TryGetValue((ldTask.Condition_Type, ldTask.Param2), out int delta))
                {
                    continue;
                }

                if (!TaskHelper.ShouldRecordTaskProgress(self.RoleTaskList_2, self.RoleComoleteTaskList_2, taskPro))
                {
                    continue;
                }

                ApplyConditionProgress(taskPro, ldTask.Condition_Type, ldTask.Param1, delta);
                self.PendingTaskUpdateGroups.Add(ldTask.Group);
            }
        }

        private static void ApplyTaskEvent(this TaskComponentServer self, int conditionType, int param1, int param2)
        {
            self.PendingTaskUpdateGroups.Clear();
            self.ApplyTask2Progress(conditionType, param1, param2);
            bool updateTask1 = self.ApplyTask1Progress(conditionType, param1, param2);
            self.FlushPendingTaskUpdates(updateTask1);
        }

        private static void ApplyTask2Progress(this TaskComponentServer self, int conditionType, int param1, int param2)
        {
            for (int i = 0; i < self.RoleTaskList_2.Count; i++)
            {
                TaskPro taskPro = self.RoleTaskList_2[i];
                LDTask_2 ldTask = LDTask_2Category.Instance.Get(taskPro.taskID);
                if (ldTask.Condition_Type != conditionType)
                {
                    continue;
                }
                if (ldTask.Param2 != param2 && !TaskHelper.IsOnlineTimeCondition(conditionType))
                {
                    continue;
                }
                if (taskPro.taskStatus >= (int)TaskStatuEnum.Completed)
                {
                    continue;
                }
                if (!TaskHelper.ShouldRecordTaskProgress(self.RoleTaskList_2, self.RoleComoleteTaskList_2, taskPro))
                {
                    continue;
                }

                ApplyConditionProgress(taskPro, ldTask.Condition_Type, ldTask.Param1, param1);
                self.PendingTaskUpdateGroups.Add(ldTask.Group);
            }
        }

        private static void FlushPendingTaskUpdates(this TaskComponentServer self, bool updateTask1)
        {
            if (self.PendingTaskUpdateGroups.Count == 0 && !updateTask1)
            {
                return;
            }

            self.SendToUpdateTask(self.PendingTaskUpdateGroups);
        }

        /// <summary>
        /// 是否已有指定 Group（日常/周常等）任务；兼容旧数据 TaskType 未写入的情况。
        /// </summary>
        public static bool HasTaskByGroup(this TaskComponentServer self, int taskGroup)
        {
            for (int i = 0; i < self.RoleTaskList_2.Count; i++)
            {
                TaskPro taskPro = self.RoleTaskList_2[i];
                if (taskPro.GetTaskGroupType() == taskGroup)
                {
                    return true;
                }

                if (!LDTask_2Category.Instance.Contain(taskPro.taskID))
                {
                    continue;
                }

                if (LDTask_2Category.Instance.Get(taskPro.taskID).Group == taskGroup)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// 按 Group 全开：同一子组每条条件可能不同，必须各自记账。有新建时推送客户端。
        /// 打工组不自动建，只能 C2M_UnionWorkStartRequest。
        /// </summary>
        public static void InitTasksByType(this TaskComponentServer self, int taskType)
        {
            if (!UnionHelper.IsAutoInitTaskGroup(taskType))
            {
                return;
            }

            List<int> taskIds = TaskHelper.GenerateTaskListByType(taskType);
            if (taskIds.Count == 0)
            {
                return;
            }

            HashSet<int> existing = new HashSet<int>();
            for (int i = 0; i < self.RoleTaskList_2.Count; i++)
            {
                existing.Add(self.RoleTaskList_2[i].taskID);
            }

            bool created = false;
            for (int i = 0; i < taskIds.Count; i++)
            {
                int taskId = taskIds[i];
                if (existing.Contains(taskId))
                {
                    continue;
                }
                self.CreateTask_2(taskId);
                created = true;
            }

            if (created)
            {
                self.SendToUpdateTask(taskType);
            }
        }

        public static void InitTasksByResetType(this TaskComponentServer self, int resetType)
        {
            List<int> groupIds = TaskHelper.GetGroupIdsByResetType(resetType);
            for (int i = 0; i < groupIds.Count; i++)
            {
                if (!UnionHelper.IsAutoInitTaskGroup(groupIds[i]))
                {
                    continue;
                }

                self.InitTasksByType(groupIds[i]);
            }
        }

        /// <summary>
        /// 所有 Task_Group 默认全开（日常/周常/成就 Type0）。已有的不重复建。
        /// 某个 Group 在 Task 表没有行会打 Error，方便对表。
        /// </summary>
        public static void InitAllTaskGroups(this TaskComponentServer self)
        {
            if (LDTask_GroupCategory.Instance == null)
            {
                return;
            }

            foreach (LDTask_Group group in LDTask_GroupCategory.Instance.GetAll().Values)
            {
                if (!UnionHelper.IsAutoInitTaskGroup(group.Id))
                {
                    continue;
                }

                if (TaskHelper.GenerateTaskListByType(group.Id).Count == 0)
                {
                    Log.Warning($"InitAllTaskGroups: Task_Group={group.Id} 在 Task 表没有任务");
                    continue;
                }

                self.InitTasksByType(group.Id);
            }
        }

        /// <summary>
        /// 按 Task_Group.Type 清进行中 + 已领取。打工 Type=1 日清会清完成记录，方便第二天再接；
        /// 不会在随后的 Init 里自动接取。
        /// </summary>
        public static void ClearTasksByResetType(this TaskComponentServer self, int resetType)
        {
            HashSet<int> completedTaskIds = new HashSet<int>(self.RoleComoleteTaskList_2);
            for (int i = self.RoleTaskList_2.Count - 1; i >= 0; i--)
            {
                if (!LDTask_2Category.Instance.Contain(self.RoleTaskList_2[i].taskID))
                {
                    self.RoleTaskList_2.RemoveAt(i);
                    continue;
                }

                LDTask_2 ldTask = LDTask_2Category.Instance.Get(self.RoleTaskList_2[i].taskID);
                if (TaskHelper.GetGroupResetType(ldTask.Group) != resetType)
                {
                    continue;
                }

                if (completedTaskIds.Contains(ldTask.Id))
                {
                    self.RoleComoleteTaskList_2.Remove(ldTask.Id);
                    completedTaskIds.Remove(ldTask.Id);
                }

                self.RoleTaskList_2.RemoveAt(i);
            }

            for (int i = self.RoleComoleteTaskList_2.Count - 1; i >= 0; i--)
            {
                int taskId = self.RoleComoleteTaskList_2[i];
                if (!LDTask_2Category.Instance.Contain(taskId))
                {
                    continue;
                }

                if (TaskHelper.GetGroupResetType(LDTask_2Category.Instance.Get(taskId).Group) == resetType)
                {
                    self.RoleComoleteTaskList_2.RemoveAt(i);
                }
            }
        }


        public static void ClearTypeTask(this TaskComponentServer self, int taskType)
        {
            HashSet<int> completedTaskIds = new HashSet<int>(self.RoleComoleteTaskList_2);
            for (int i = self.RoleTaskList_2.Count - 1; i >= 0; i--)
            {
                if (self.RoleTaskList_2[i].GetTaskGroupType() != taskType)
                {
                    continue;
                }
                int taskId = self.RoleTaskList_2[i].taskID;
                if (completedTaskIds.Contains(taskId))
                {
                    self.RoleComoleteTaskList_2.Remove(taskId);
                    completedTaskIds.Remove(taskId);
                }
                self.RoleTaskList_2.RemoveAt(i);
            }
        }

        /// <summary>
        /// 周任务：清掉 Type=2，再按组重新接。周活跃和每周进入次数不在这里清。
        /// </summary>
        public static void OnWeeklyReset(this TaskComponentServer self, bool notice)
        {
            self.ClearTasksByResetType(TaskGroupResetType.Weekly);
            self.InitTasksByResetType(TaskGroupResetType.Weekly);
            if (!notice)
            {
                return;
            }

            List<int> weeklyGroups = TaskHelper.GetGroupIdsByResetType(TaskGroupResetType.Weekly);
            if (weeklyGroups.Count == 0)
            {
                return;
            }

            HashSet<int> groups = new HashSet<int>();
            for (int i = 0; i < weeklyGroups.Count; i++)
            {
                groups.Add(weeklyGroups[i]);
            }

            self.SendToUpdateTask(groups);
        }

        public static List<TaskPro> GetClientShowTaskList_2(this TaskComponentServer self)
        {
            return TaskHelper.GetClientShowTaskList_2(self.RoleTaskList_2, self.RoleComoleteTaskList_2);
        }

        public static void SendToUpdateTask(this TaskComponentServer self, HashSet<int> groupIds = null)
        {
            self.SendToUpdateTaskCore(groupIds);
        }

        public static void SendToUpdateTask(this TaskComponentServer self, int groupId)
        {
            if (groupId <= 0)
            {
                self.SendToUpdateTaskCore(null);
                return;
            }

            HashSet<int> groups = new HashSet<int>();
            groups.Add(groupId);
            self.SendToUpdateTaskCore(groups);
        }

        /// <summary>
        /// NPC 对话完成：只处理 Task_1。Task_2 成就是独立进度，不走本协议。
        /// </summary>
        public static void OnNpcTalkComplete(this TaskComponentServer self, int npcId)
        {
            bool task1Changed = false;
            for (int k = 0; k < self.RoleTaskList_1.Count; k++)
            {
                TaskPro taskPro = self.RoleTaskList_1[k];
                if (taskPro.taskStatus != (int)TaskStatuEnum.Accepted || !TaskHelper.IsTask1(taskPro.taskID))
                {
                    continue;
                }

                LDTask_1 ldTask = LDTask_1Category.Instance.Get(taskPro.taskID);
                foreach (TaskRequirementPro progress in taskPro.Requirements)
                {
                    LDTask_1_Requirement requirement = TaskHelper.GetTask1Requirement(ldTask, progress.RequirementIndex);
                    if (requirement == null
                        || requirement.Condition_Type != TastConditionType.TalkToNpc_200
                        || requirement.Param2 != npcId)
                    {
                        continue;
                    }

                    progress.Progress = Math.Max(1, requirement.Param1);
                    progress.Completed = true;
                    taskPro.RefreshTask1Status(ldTask);
                    task1Changed = true;
                }
            }

            if (task1Changed)
            {
                self.SendToUpdateTask();
            }
        }

        /// <summary>
        /// RoleTaskList_1 始终全量。
        /// groupIds 有值：RoleTaskList_2 按组替换。
        /// groupIds 为 null：RoleTaskList_2 整表覆盖（日清、GM）。
        /// groupIds 空集合：不改 RoleTaskList_2（只推 Task_1）。
        /// </summary>
        private static void SendToUpdateTaskCore(this TaskComponentServer self, HashSet<int> groupIds)
        {
            Unit unit = self.GetParent<Unit>();
            M2C_TaskUpdate m2C_TaskUpdate = self.M2C_TaskUpdate;
            m2C_TaskUpdate.GroupIds.Clear();
            m2C_TaskUpdate.TaskBranches = new List<TaskBranchPro>(self.TaskBranches);
            m2C_TaskUpdate.NextUnionWorkTaskId = self.NextUnionWorkTaskId;
            m2C_TaskUpdate.RoleComoleteTaskList_1 = new List<int>(self.RoleComoleteTaskList_1);

            List<TaskPro> task1List = new List<TaskPro>(self.RoleTaskList_1.Count);
            for (int i = 0; i < self.RoleTaskList_1.Count; i++)
            {
                task1List.Add(self.RoleTaskList_1[i]);
            }
            m2C_TaskUpdate.RoleTaskList_1 = task1List;

            if (groupIds != null && groupIds.Count > 0)
            {
                foreach (int groupId in groupIds)
                {
                    m2C_TaskUpdate.GroupIds.Add(groupId);
                }

                m2C_TaskUpdate.RoleTaskList_2 = TaskHelper.GetClientShowTaskList_2(self.RoleTaskList_2, self.RoleComoleteTaskList_2, groupIds);
            }
            else if (groupIds == null)
            {
                m2C_TaskUpdate.RoleTaskList_2 = self.GetClientShowTaskList_2();
            }
            else
            {
                m2C_TaskUpdate.RoleTaskList_2 = new List<TaskPro>();
            }

            MessageHelper.SendToClient(unit, m2C_TaskUpdate);
        }

        /// <summary>
        /// 日清。resetType：0 首次初始化 / 1 跨天登录 / 2 在线 5 点。
        /// 清 Type=1（含打工完成记录）后 InitAll 补建；打工不自动接。
        /// 101/102 只在这里加；同天重登不会进。
        /// </summary>
        public static void OnDailyReset(this TaskComponentServer self, int resetType)
        {
            self.OnLineTime = 0;
            self.ClearTasksByResetType(TaskGroupResetType.Daily);
            self.NextUnionWorkTaskId = 0;
            self.EnsureNextUnionWorkTaskId();
            self.InitAllTaskGroups();
            self.TriggerDailyLoginTaskEvents();
            if (resetType == 2)
            {
                self.SendToUpdateTask();
            }
        }

        /// <summary>
        /// 下线清掉未完成的打工在线任务（105/106）。已完成/已领取保留在 completeTask。
        /// </summary>
        public static void ClearUnionWorkOnlineTasks(this TaskComponentServer self, bool notice)
        {
            bool removed = false;
            for (int i = self.RoleTaskList_2.Count - 1; i >= 0; i--)
            {
                TaskPro taskPro = self.RoleTaskList_2[i];
                if (!UnionHelper.IsUnionWorkTask(taskPro.taskID))
                {
                    continue;
                }

                if (taskPro.taskStatus >= (int)TaskStatuEnum.Completed)
                {
                    continue;
                }

                if (!LDTask_2Category.Instance.Contain(taskPro.taskID))
                {
                    self.RoleTaskList_2.RemoveAt(i);
                    removed = true;
                    continue;
                }

                LDTask_2 ldTask = LDTask_2Category.Instance.Get(taskPro.taskID);
                if (!UnionHelper.IsUnionWorkOnlineCondition(ldTask.Condition_Type))
                {
                    continue;
                }

                self.RoleTaskList_2.RemoveAt(i);
                removed = true;
            }

            if (notice && removed)
            {
                int groupId = UnionHelper.GetUnionWorkGroupId();
                if (groupId > 0)
                {
                    self.SendToUpdateTask(groupId);
                }
            }
        }

        /// <summary>接取工会打工（Task_2）。一次只能接一个；只接已随机的 NextUnionWorkTaskId，开始时不重抽。次数看 Global_Union_Work_Times。</summary>
        public static (TaskPro, int) OnAcceptUnionWork(this TaskComponentServer self, int taskId)
        {
            Unit unit = self.GetParent<Unit>();
            if (unit == null || unit.GetUnionId() == 0)
            {
                return (null, LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail));
            }

            if (UnionHelper.IsUnionWorkAllCompleted(self.RoleComoleteTaskList_2))
            {
                return (null, LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Exceeds_Limit));
            }

            if (UnionHelper.HasAcceptedUnionWork(self.RoleTaskList_2))
            {
                return (null, LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Task_Not_Complete));
            }

            self.EnsureNextUnionWorkTaskId();
            if (self.NextUnionWorkTaskId <= 0)
            {
                return (null, LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Exceeds_Limit));
            }

            if (taskId > 0 && taskId != self.NextUnionWorkTaskId)
            {
                return (null, LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail));
            }

            taskId = self.NextUnionWorkTaskId;
            if (!UnionHelper.IsUnionWorkTask(taskId))
            {
                return (null, LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail));
            }

            TaskPro exist = self.GetTaskById_2(taskId);
            if (exist != null)
            {
                if (exist.taskStatus != (int)TaskStatuEnum.Commited)
                {
                    return (null, LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Task_Not_Complete));
                }

                ResetUnionWorkTaskPro(exist);
                self.SendToUpdateTask(LDTask_2Category.Instance.Get(taskId).Group);
                return (exist, ErrorCode.ERR_Success);
            }

            TaskPro taskPro = self.CreateTask_2(taskId);
            ResetUnionWorkTaskPro(taskPro);
            self.SendToUpdateTask(LDTask_2Category.Instance.Get(taskId).Group);
            return (taskPro, ErrorCode.ERR_Success);
        }

        /// <summary>
        /// 登录/日清补一条预览。次数用完则保持 0。已接未领时跟当前任务对齐；已有合法预览不重抽。
        /// </summary>
        public static void EnsureNextUnionWorkTaskId(this TaskComponentServer self)
        {
            if (UnionHelper.IsUnionWorkAllCompleted(self.RoleComoleteTaskList_2))
            {
                self.NextUnionWorkTaskId = 0;
                return;
            }

            TaskPro accepted = UnionHelper.GetAcceptedUnionWorkTask(self.RoleTaskList_2);
            if (accepted != null)
            {
                self.NextUnionWorkTaskId = accepted.taskID;
                return;
            }

            if (self.NextUnionWorkTaskId > 0 && UnionHelper.IsUnionWorkTask(self.NextUnionWorkTaskId)
                && LDTask_2Category.Instance.Get(self.NextUnionWorkTaskId).Is_Close != 1)
            {
                return;
            }

            self.NextUnionWorkTaskId = UnionHelper.PickNextUnionWorkTaskId();
        }

        /// <summary>交付打工后重抽下一条。今日次数用完则置 0。</summary>
        public static void RollNextUnionWorkTaskId(this TaskComponentServer self)
        {
            if (UnionHelper.IsUnionWorkAllCompleted(self.RoleComoleteTaskList_2))
            {
                self.NextUnionWorkTaskId = 0;
                return;
            }

            self.NextUnionWorkTaskId = UnionHelper.PickNextUnionWorkTaskId();
        }

        private static void ResetUnionWorkTaskPro(TaskPro taskPro)
        {
            taskPro.taskStatus = (int)TaskStatuEnum.Accepted;
            taskPro.taskTargetNum_1 = 0;
        }
    }
}
