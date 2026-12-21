using System;
using System.Collections.Generic;

namespace ET
{
    public static class TaskRequirementSystem
    {
        /// <summary>子任务更新后统一计算主任务状态。全部完成或无要求时待领取，领取成功才由主任务交付流程置为已领取。</summary>
        internal static void RefreshTask1Status(this TaskPro task, LDTask_1 config)
        {
            task.taskStatus = TaskHelper.HasNoTask1Requirement(config) || TaskHelper.IsTask1RequirementsComplete(task, config)
                    ? TaskStatuEnum.Completed : TaskStatuEnum.Accepted;
        }

        /// <summary>接取、登录时按配置列号补齐子任务，保留已有进度，再按背包数量刷新主任务状态。</summary>
        public static void InitTask1Progress(this TaskComponentServer self, TaskPro task, LDTask_1 config)
        {
            task.Requirements.RemoveAll(p => TaskHelper.GetTask1RequirementId(config, p.RequirementIndex) <= 0);
            for (int index = 1; index <= TaskHelper.Task1RequirementCount; index++)
            {
                LDTask_1_Requirement requirement = TaskHelper.GetTask1Requirement(config, index);
                if (requirement == null)
                {
                    continue;
                }
                TaskRequirementPro progress = TaskHelper.GetTask1Progress(task, index);
                if (progress == null)
                {
                    progress = new TaskRequirementPro { RequirementIndex = index };
                    task.Requirements.Add(progress);
                }
                if (!TaskHelper.IsTask1ItemCondition(requirement.Condition_Type))
                {
                    progress.Completed = progress.Progress >= Math.Max(1, requirement.Param1);
                }
            }
            self.RefreshTask1Items(task, config);
        }

        /// <summary>按当前可扣数量刷新。300、301 已交付后锁定完成，302 随背包增减可回退。</summary>
        public static bool RefreshTask1Items(this TaskComponentServer self, TaskPro task, LDTask_1 config, int itemType = 0, int itemId = 0)
        {
            if (task.taskStatus != TaskStatuEnum.Accepted && task.taskStatus != TaskStatuEnum.Completed)
            {
                return false;
            }
            bool changed = false;
            foreach (TaskRequirementPro progress in task.Requirements)
            {
                LDTask_1_Requirement requirement = TaskHelper.GetTask1Requirement(config, progress.RequirementIndex);
                if (!TaskHelper.IsValidTask1Item(requirement)
                    || (itemType != 0 && (requirement.Param2 != itemType || requirement.Param3 != itemId)))
                {
                    continue;
                }
                bool submit = TaskHelper.NeedsTask1Submit(requirement.Condition_Type);
                if (submit && progress.Completed)
                {
                    continue;
                }
                int type = requirement.Param2;
                int id = requirement.Param3;
                ItemLocType loc = ItemNewHelper.GetToItemLocType(type, id);
                int count = loc == ItemLocType.ItemLocMax ? 0
                        : (int)Math.Min(requirement.Param1, self.GetParent<Unit>().GetComponent<BagComponentServer>().GetItemNumber(type, id, loc));
                bool completed = !submit && count == requirement.Param1;
                if (progress.Progress == count && progress.Completed == completed)
                {
                    continue;
                }
                progress.Progress = count;
                progress.Completed = completed;
                changed = true;
            }
            // 全量核对时即使背包数量没变，登录恢复或刚写入的交付标记也可能改变主任务状态。
            if (changed || itemType == 0)
            {
                int previousStatus = task.taskStatus;
                task.RefreshTask1Status(config);
                changed |= previousStatus != task.taskStatus;
            }
            return changed;
        }

        public static bool RefreshAllTask1Items(this TaskComponentServer self, int itemType = 0, int itemId = 0)
        {
            bool changed = false;
            foreach (TaskPro task in self.RoleTaskList_1)
            {
                if (TaskHelper.IsTask1(task.taskID))
                {
                    changed |= self.RefreshTask1Items(task, LDTask_1Category.Instance.Get(task.taskID), itemType, itemId);
                }
            }
            return changed;
        }

        /// <summary>放弃和交付共用退出流程，先扣本次清理清单，再移除任务并取消尚未结束的采集。</summary>
        public static bool RemoveTask1(this TaskComponentServer self, TaskPro task, BagComponentServer bag, List<RewardItem> costs)
        {
            using (self.TaskEventBatch())
            {
                if (costs.Count > 0 && !bag.OnCostItemData(costs, ItemLocType.ItemLocMax, ItemGetWay.TaskReward))
                {
                    return false;
                }
                self.RoleTaskList_1.Remove(task);
                if (self.TaskGather.TaskId == task.taskID)
                {
                    self.TaskGather = default;
                }
                // 放弃或主任务交付入口会推送最终列表，此处只重算被扣除物品影响的其他任务。
                if (self.TaskItemsPending && self.TaskEventBatchDepth == 1)
                {
                    self.TaskItemsPending = false;
                    self.RefreshAllTask1Items();
                }
            }
            return true;
        }

        private static LDTask_1_Requirement GetActiveRequirement(TaskComponentServer self, int taskId, int requirementIndex, out TaskPro task)
        {
            task = self.GetTaskById_1(taskId);
            if (requirementIndex < 1 || requirementIndex > TaskHelper.Task1RequirementCount || task == null || task.taskStatus != TaskStatuEnum.Accepted
                || self.RoleComoleteTaskList_1.Contains(taskId) || !TaskHelper.IsTask1(taskId))
            {
                return null;
            }
            LDTask_1_Requirement requirement = TaskHelper.GetTask1Requirement(LDTask_1Category.Instance.Get(taskId), requirementIndex);
            TaskRequirementPro progress = TaskHelper.GetTask1Progress(task, requirementIndex);
            if (!TaskHelper.IsValidTask1Item(requirement) || progress == null || progress.Completed)
            {
                return null;
            }
            return requirement;
        }

        /// <summary>任务物品只从配置列出的怪物或场景模型产出，购买寻路不参与结算。</summary>
        private static bool MatchesSource(LDTask_1_Requirement requirement, int type, int id)
        {
            return TaskHelper.IsValidTask1Item(requirement)
                    && requirement.Find_Type == type && id > 0 && requirement.Find_Id != null
                    && Array.IndexOf(requirement.Find_Id, id) >= 0 && !string.IsNullOrEmpty(requirement.Interaction_Reward);
        }

        /// <summary>按 类型~ID~数量~状态~万分比 独立抽取，生成公共掉落。查看、拾取沿用同一实例，拾取前不计进度。</summary>
        private static int CreateInteractionDrops(Unit source, string config, List<DropInfo> gatherDrops = null)
        {
            List<RewardItem> rewards = new List<RewardItem>();
            foreach (string entry in config.Split('|'))
            {
                string[] fields = entry.Split('~', '^');
                int flags = ItemTradeStatus.None;
                if (fields.Length != 5 || !int.TryParse(fields[0], out int type) || !int.TryParse(fields[1], out int id)
                    || !int.TryParse(fields[2], out int count) || id <= 0 || count <= 0
                    || (fields[3].Length > 0 && !int.TryParse(fields[3], out flags)) || !ItemTradeStatus.CanGrant(flags)
                    || !int.TryParse(fields[4], out int rate) || rate < 0 || rate > 10000
                    || (type != ItemBigType.Type_Item && type != ItemBigType.Type_Equip)
                    || (type == ItemBigType.Type_Equip && !LDEquipCategory.Instance.Contain(id))
                    || ItemNewHelper.GetToItemLocType(type, id) == ItemLocType.ItemLocMax)
                {
                    return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Invalid_Data);
                }
                if (rate < 10000 && RandomHelper.RandomNumber(0, 10000) >= rate)
                {
                    continue;
                }
                rewards.Add(new RewardItem { ItemType = type, ItemID = id, ItemNum = count, ItemFlags = flags });
            }
            if (rewards.Count == 0)
            {
                return ErrorCode.ERR_Success;
            }
            List<DropInfo> drops = DropItemHelper.CreateDropInfos(rewards);
            if (drops.Count == 0)
            {
                return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
            }
            if (source.Type == UnitType.Monster)
            {
                UnitHelper.StoreMonsterDrops(source, drops);
                return ErrorCode.ERR_Success;
            }

            // 采集掉落独立于模型。最后一次采集立即销毁模型也不影响拾取。
            foreach (DropInfo drop in drops)
            {
                Unit item = UnitFactory.CreateGroundDrop(source, drop, source.Position);
                ExpireGatherDrop(item).Coroutine();
                gatherDrops.Add(drop);
            }
            return ErrorCode.ERR_Success;
        }

        /// <summary>未拾取的采集掉落沿用带物品尸体的保留时长，拾取或切图销毁后旧计时不再操作复用的实体。</summary>
        private static async ETTask ExpireGatherDrop(Unit item)
        {
            long instanceId = item.InstanceId;
            await TimerComponent.Instance.WaitAsync(MonsterBodyComponentSystem.GetLifetime(true));
            if (!item.IsDisposed && item.InstanceId == instanceId)
            {
                item.GetParent<UnitComponent>().Remove(item.Id);
            }
        }

        /// <summary>对每位参战玩家尚缺物品的要求分别判定，额外掉落追加到同一具尸体，普通掉落仍照常结算。</summary>
        public static void OnTaskMonsterKilled(this TaskComponentServer self, Unit monster)
        {
            foreach (TaskPro task in self.RoleTaskList_1)
            {
                if (task.taskStatus != TaskStatuEnum.Accepted || !TaskHelper.IsTask1(task.taskID))
                {
                    continue;
                }
                LDTask_1 config = LDTask_1Category.Instance.Get(task.taskID);
                foreach (TaskRequirementPro progress in task.Requirements)
                {
                    LDTask_1_Requirement requirement = TaskHelper.GetTask1Requirement(config, progress.RequirementIndex);
                    if (progress.Completed || !MatchesSource(requirement, UnitType.Monster, monster.ConfigId)
                        || progress.Progress >= requirement.Param1)
                    {
                        continue;
                    }
                    CreateInteractionDrops(monster, requirement.Interaction_Reward);
                }
            }
        }

        /// <summary>开始时记录服务端最早完成时间。完成时复查目标、距离及任务，先消费采集 ID 再结算，防止重发。</summary>
        public static int HandleTaskGather(this TaskComponentServer self, C2M_TaskGatherRequest request, M2C_TaskGatherResponse response)
        {
            int error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
            var gather = self.TaskGather;
            bool start = request.OperateType == TaskGatherOperate.Start;
            if (start && request.GatherId != 0)
            {
                return error;
            }
            if (!start)
            {
                if (gather.Id == 0 || request.GatherId != gather.Id || request.TaskId != gather.TaskId
                    || request.RequirementIndex != gather.RequirementIndex || request.UnitId != gather.UnitId)
                {
                    return error;
                }
                if (request.OperateType == TaskGatherOperate.Cancel)
                {
                    self.TaskGather = default;
                    return ErrorCode.ERR_Success;
                }
                if (request.OperateType != TaskGatherOperate.Finish || TimeHelper.ServerNow() < gather.FinishTime)
                {
                    return error;
                }
                self.TaskGather = default;
            }

            Unit player = self.GetParent<Unit>();
            Unit model = player.GetParent<UnitComponent>().Get(request.UnitId);
            LDTask_1_Requirement requirement = GetActiveRequirement(self, request.TaskId, request.RequirementIndex, out TaskPro task);
            if (!IsNear(player, model) || model.Type != UnitType.Interaction || !LDScenesModelCategory.Instance.Contain(model.ConfigId)
                || !MatchesSource(requirement, UnitType.Interaction, model.ConfigId) || requirement.Is_Interaction != 1
                || !(requirement.Interaction_Time > 0 && requirement.Interaction_Time <= (long.MaxValue - TimeHelper.ServerNow()) / 1000d))
            {
                return error;
            }
            UnitInfoComponent info = model.GetComponent<UnitInfoComponent>();
            int maxGather = LDScenesModelCategory.Instance.Get(model.ConfigId).HP;
            if (maxGather <= 0 || info.GatherNumber >= maxGather)
            {
                return error;
            }
            self.RefreshTask1Items(task, LDTask_1Category.Instance.Get(task.taskID));
            if (TaskHelper.GetTask1RequirementStatus(task, request.RequirementIndex, requirement) != TaskRequirementStatus.Doing)
            {
                return error;
            }
            if (start)
            {
                long finishTime = TimeHelper.ServerNow() + (long)Math.Ceiling(requirement.Interaction_Time * 1000);
                response.GatherId = IdGenerater.Instance.GenerateId();
                response.GatherNumber = info.GatherNumber;
                self.TaskGather = (response.GatherId, request.TaskId, request.RequirementIndex, request.UnitId, finishTime);
                return ErrorCode.ERR_Success;
            }
            int result = CreateInteractionDrops(model, requirement.Interaction_Reward, response.Drops);
            if (result != ErrorCode.ERR_Success)
            {
                return result;
            }

            // HP 仅为模型共享采集次数。正常结算即消耗一次，概率未命中也计次，不触发伤害或击杀事件。
            response.GatherNumber = ++info.GatherNumber;
            if (info.GatherNumber >= maxGather)
            {
                YeWaiRefreshComponentSystem.ScheduleSceneCreatureRefresh(model);
                model.GetParent<UnitComponent>().Remove(model.Id);
            }
            return ErrorCode.ERR_Success;
        }

        private static bool IsNear(Unit player, Unit target)
        {
            return target != null && !target.IsDisposed && player.GetComponent<NumericComponent>().GetAsInt(NumericType.Now_Dead) == 0
                    && PositionHelper.Distance2D(player.Position, target.Position) <= TaskHelper.NpcSpeakDistance;
        }

        /// <summary>300 校验交付 NPC，301 从玩法界面直接提交。两者均一次交齐，扣除成功后才完成该子任务。</summary>
        public static int CommitRequirement(this TaskComponentServer self, C2M_TaskRequirementCommitRequest request)
        {
            LDTask_1_Requirement requirement = GetActiveRequirement(self, request.TaskId, request.RequirementIndex, out TaskPro task);
            if (requirement == null || !TaskHelper.NeedsTask1Submit(requirement.Condition_Type))
            {
                return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Invalid_Data);
            }

            Unit player = self.GetParent<Unit>();
            bool npcSubmit = requirement.Condition_Type == TastConditionType.GiveItemNpc_300;
            if (request.NpcId != (npcSubmit ? requirement.Param4 : 0)
                || player.GetComponent<NumericComponent>().GetAsInt(NumericType.Now_Dead) != 0)
            {
                return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
            }
            if (npcSubmit && !player.GetParent<UnitComponent>().GetAll().Exists(npc =>
                    npc.Type == UnitType.Npc && npc.ConfigId == request.NpcId && IsNear(player, npc)))
            {
                return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
            }

            BagComponentServer bag = player.GetComponent<BagComponentServer>();
            int id = requirement.Param3;
            int count = requirement.Param1;
            using (self.TaskEventBatch())
            {
                if (requirement.Param2 == ItemBigType.Type_Equip)
                {
                    BagInfo equip = bag.GetItemByLoc(ItemLocType.ItemLocBag, request.BagInfoID);
                    if (count != 1 || request.BagInfoID <= 0 || equip == null || equip.Loc != (int)ItemLocType.ItemLocBag
                        || equip.ItemType != ItemBigType.Type_Equip || equip.ItemID != id || equip.ItemNum != 1
                        || !LDEquipCategory.Instance.Contain(id) || !bag.OnCostItemData(request.BagInfoID, ItemLocType.ItemLocBag))
                    {
                        return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Item_NotExist);
                    }
                }
                else
                {
                    ItemLocType loc = ItemNewHelper.GetToItemLocType(ItemBigType.Type_Item, id);
                    if (request.BagInfoID != 0 || loc == ItemLocType.ItemLocMax || bag.GetItemNumber(ItemBigType.Type_Item, id, loc) < count)
                    {
                        return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Item_NotExist);
                    }
                    List<RewardItem> costs = new List<RewardItem>
                    {
                        new RewardItem { ItemType = ItemBigType.Type_Item, ItemID = id, ItemNum = count },
                    };
                    if (!bag.OnCostItemData(costs, loc, ItemGetWay.TaskReward))
                    {
                        return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
                    }
                }

                TaskRequirementPro progress = TaskHelper.GetTask1Progress(task, request.RequirementIndex);
                progress.Progress = count;
                progress.Completed = true;
                // 批处理结束时先刷新扣除后剩余的持有量，再计算主任务状态并一起推送。
                self.TaskItemsPending = true;
            }
            return ErrorCode.ERR_Success;
        }
    }
}
