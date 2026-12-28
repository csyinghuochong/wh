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
                    progress.Completed = progress.Progress >= Math.Max(1, TaskHelper.GetTask1Param(requirement.Param1));
                }
            }
            self.RefreshTask1Items(task, config);
        }

        /// <summary>300 按指定 ID 计数，301/302 任一候选物品存在即为 1。提交后锁定；310 随持有量增减可回退。</summary>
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
                    || (itemType != 0 && !TaskHelper.MatchesTask1Item(requirement, itemType, itemId)))
                {
                    continue;
                }
                bool submit = TaskHelper.NeedsTask1Submit(requirement.Condition_Type);
                if (submit && progress.Completed)
                {
                    continue;
                }
                int count = GetTask1ItemProgress(self.GetParent<Unit>().GetComponent<BagComponentServer>(), requirement);
                bool completed = !submit && count == TaskHelper.GetTask1Param(requirement.Param1);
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

        /// <summary>只统计配置对应背包页里的可提交实物；301/302 只需任一件，不累计候选数量，也不计穿戴装备。</summary>
        private static int GetTask1ItemProgress(BagComponentServer bag, LDTask_1_Requirement requirement)
        {
            if (requirement.Condition_Type == TastConditionType.GiveItemNpc_300 || requirement.Condition_Type == TastConditionType.HaveItem_310)
            {
                int type = TaskHelper.GetTask1Param(requirement.Param2);
                int id = TaskHelper.GetTask1Param(requirement.Param3);
                ItemLocType loc = ItemNewHelper.GetToItemLocType(type, id);
                return loc == ItemLocType.ItemLocMax ? 0
                        : (int)Math.Min(TaskHelper.GetTask1Param(requirement.Param1), bag.GetItemNumber(type, id, loc));
            }
            foreach (KeyValuePair<int, List<BagInfo>> page in bag.AllItemList)
            {
                foreach (BagInfo item in page.Value)
                {
                    if (item.ItemNum <= 0 || item.Loc != page.Key || !TaskHelper.MatchesTask1Item(requirement, item.ItemType, item.ItemID)
                        || !ItemNewHelper.CheckValiedItem(item))
                    {
                        continue;
                    }
                    ItemLocType loc = ItemNewHelper.GetToItemLocType(item.ItemType, item.ItemID);
                    if (loc != ItemLocType.ItemLocMax && page.Key == (int)loc)
                    {
                        return 1;
                    }
                }
            }
            return 0;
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

        /// <summary>放弃和交付共用退出流程，先扣本次清理清单，再移除任务。</summary>
        public static bool RemoveTask1(this TaskComponentServer self, TaskPro task, BagComponentServer bag, List<RewardItem> costs)
        {
            using (self.TaskEventBatch())
            {
                if (costs.Count > 0 && !bag.OnCostItemData(costs, ItemLocType.ItemLocMax, ItemGetWay.TaskReward))
                {
                    return false;
                }
                self.RoleTaskList_1.Remove(task);
                // 放弃或主任务交付入口会推送最终列表，此处只重算被扣除物品影响的其他任务。
                if (self.TaskItemsPending && self.TaskEventBatchDepth == 1)
                {
                    self.TaskItemsPending = false;
                    self.RefreshAllTask1Items();
                }
            }
            return true;
        }

        /// <summary>
        /// 服务端提交和采集前，按从 1 开始的配置列号查找物品子任务，允许任意顺序提交。
        /// 主任务须处于已接取状态且未领奖，子任务须配置有效、存在进度记录且尚未完成。
        /// 校验通过时返回子任务配置，并通过 task 和 progress 输出主任务和子任务进度，否则返回 null。
        /// 提交入口另行校验交付 NPC 和背包物品，不校验距离；采集入口另行校验交互物、距离和剩余次数。
        /// </summary>
        private static LDTask_1_Requirement GetActiveRequirement(TaskComponentServer self, int taskId, int requirementIndex, out TaskPro task,
                out TaskRequirementPro progress)
        {
            progress = null;
            task = self.GetTaskById_1(taskId);
            if (requirementIndex < 1 || requirementIndex > TaskHelper.Task1RequirementCount || task == null || task.taskStatus != TaskStatuEnum.Accepted
                || self.RoleComoleteTaskList_1.Contains(taskId) || !TaskHelper.IsTask1(taskId))
            {
                return null;
            }
            LDTask_1_Requirement requirement = TaskHelper.GetTask1Requirement(LDTask_1Category.Instance.Get(taskId), requirementIndex);
            progress = TaskHelper.GetTask1Progress(task, requirementIndex);
            if (!TaskHelper.IsValidTask1Item(requirement) || progress == null || progress.Completed)
            {
                return null;
            }
            return requirement;
        }

        /// <summary>六段配置先完整校验再按万分比抽取，避免后一条非法时前面的奖励已发放。</summary>
        private static bool TryRollInteractionRewards(LDTask_1_Requirement requirement, out List<RewardItem> publicRewards,
                out List<RewardItem> bagRewards)
        {
            publicRewards = new List<RewardItem>();
            bagRewards = new List<RewardItem>();
            List<(RewardItem Reward, int Rate, int AutoBag)> entries = new List<(RewardItem, int, int)>();
            foreach (string entry in requirement.Interaction_Reward.Split('|'))
            {
                string[] fields = entry.Split('~', '^');
                int flags = ItemTradeStatus.None;
                int autoBag = 0;
                if (fields.Length != 6 || !int.TryParse(fields[0], out int type) || !int.TryParse(fields[1], out int id)
                    || !int.TryParse(fields[2], out int count) || id <= 0 || count <= 0
                    || (fields[3].Length > 0 && !int.TryParse(fields[3], out flags)) || !ItemTradeStatus.CanGrant(flags)
                    || !int.TryParse(fields[4], out int rate) || rate < 0 || rate > 10000
                    || (fields[5].Length > 0 && !int.TryParse(fields[5], out autoBag)) || autoBag < 0 || autoBag > 1
                    || (type != ItemBigType.Type_Item && type != ItemBigType.Type_Equip)
                    || (type == ItemBigType.Type_Equip && !LDEquipCategory.Instance.Contain(id))
                    || ItemNewHelper.GetToItemLocType(type, id) == ItemLocType.ItemLocMax)
                {
                    Log.Error($"任务交互奖励配置错误：RequirementId={requirement.Id}，Interaction_Reward={requirement.Interaction_Reward}，每条必须为 类型~ID~数量~状态~概率~自动进包（0/1，末段空按0）。");
                    return false;
                }
                entries.Add((new RewardItem { ItemType = type, ItemID = id, ItemNum = count, ItemFlags = flags }, rate, autoBag));
            }

            foreach (var entry in entries)
            {
                if (entry.Rate < 10000 && RandomHelper.RandomNumber(0, 10000) >= entry.Rate)
                {
                    continue;
                }
                if (entry.AutoBag == 1)
                {
                    bagRewards.Add(entry.Reward);
                    continue;
                }
                publicRewards.Add(entry.Reward);
            }
            return true;
        }

        /// <summary>0 生成公共掉落，1 直接入触发者背包；容量不足提示后丢弃该条，不补掉落，仍按正常结算消耗采集次数。</summary>
        private static int SettleInteractionRewards(TaskComponentServer self, Unit source, LDTask_1_Requirement requirement,
                List<DropInfo> gatherDrops = null)
        {
            if (!TryRollInteractionRewards(requirement, out List<RewardItem> publicRewards, out List<RewardItem> bagRewards))
            {
                return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Invalid_Data);
            }

            // 公共掉落实例先完整创建并校验，避免已发自动奖励后才因公共掉落配置失败返回错误，导致采集可重试重复发放。
            List<DropInfo> drops = publicRewards.Count == 0 ? new List<DropInfo>() : DropItemHelper.CreateDropInfos(publicRewards);
            if (publicRewards.Count > 0 && drops.Count == 0)
            {
                return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
            }

            Unit player = self.GetParent<Unit>();
            BagComponentServer bag = player.GetComponent<BagComponentServer>();
            foreach (RewardItem reward in bagRewards)
            {
                if (bag.OnAddItemData(new List<RewardItem> { reward }, $"{ItemGetWay.TaskReward}_{source.ConfigId}"))
                {
                    continue;
                }
                MessageHelper.SendToClient(player, new M2C_TaskRewardBagFull
                {
                    Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Bag_Full),
                    BagBelongId = (int)ItemNewHelper.GetToItemLocType(reward.ItemType, reward.ItemID),
                });
            }
            if (drops.Count == 0)
            {
                return ErrorCode.ERR_Success;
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
                    if (progress.Completed || !TaskHelper.MatchesTaskItemSource(requirement, UnitType.Monster, monster.ConfigId)
                        || progress.Progress >= TaskHelper.GetTask1Param(requirement.Param1))
                    {
                        continue;
                    }
                    SettleInteractionRewards(self, monster, requirement);
                }
            }
        }

        /// <summary>客户端读条结束后发一次采集请求。校验通过后按奖励第六段掉落或直接入包；容量不足仍算正常采集并消耗次数。</summary>
        public static int HandleTaskGather(this TaskComponentServer self, C2M_TaskGatherRequest request, M2C_TaskGatherResponse response)
        {
            int error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
            Unit player = self.GetParent<Unit>();
            Unit model = player.GetParent<UnitComponent>().Get(request.UnitId);
            LDTask_1_Requirement requirement = GetActiveRequirement(self, request.TaskId, request.RequirementIndex, out TaskPro task,
                    out TaskRequirementPro progress);
            if (requirement == null || !IsNear(player, model) || model.Type != UnitType.Interaction || !LDScenesModelCategory.Instance.Contain(model.ConfigId))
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
            if (!TaskHelper.CanGatherTaskItem(requirement, progress, model.ConfigId))
            {
                return error;
            }
            int result = SettleInteractionRewards(self, model, requirement, response.Drops);
            if (result != ErrorCode.ERR_Success)
            {
                return result;
            }

            // HP 仅为模型共享采集次数。概率未命中、自动进包失败也计次，不触发伤害或击杀事件。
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

        /// <summary>300/301/302 均校验配置的交付 NPC，不校验距离。300 按指定 ID 跨格交齐数量，301/302 按选中的背包实例扣一件。</summary>
        public static int CommitRequirement(this TaskComponentServer self, C2M_TaskRequirementCommitRequest request)
        {
            LDTask_1_Requirement requirement = GetActiveRequirement(self, request.TaskId, request.RequirementIndex, out TaskPro task,
                    out TaskRequirementPro progress);
            if (requirement == null || !TaskHelper.NeedsTask1Submit(requirement.Condition_Type))
            {
                return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Invalid_Data);
            }

            Unit player = self.GetParent<Unit>();
            if (request.NpcId != TaskHelper.GetTask1Param(requirement.Param4)
                || player.GetComponent<NumericComponent>().GetAsInt(NumericType.Now_Dead) != 0)
            {
                return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
            }
            if (!player.GetParent<UnitComponent>().GetAll().Exists(npc =>
                    npc.Type == UnitType.Npc && npc.ConfigId == request.NpcId))
            {
                return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
            }

            BagComponentServer bag = player.GetComponent<BagComponentServer>();
            int id = TaskHelper.GetTask1Param(requirement.Param3);
            int count = TaskHelper.GetTask1Param(requirement.Param1);
            using (self.TaskEventBatch())
            {
                if (requirement.Condition_Type != TastConditionType.GiveItemNpc_300)
                {
                    BagInfo item = bag.GetItemByUId(request.BagInfoID);
                    if (request.BagInfoID <= 0 || item == null || item.ItemNum <= 0 || !ItemNewHelper.CheckValiedItem(item)
                        || !TaskHelper.MatchesTask1Item(requirement, item.ItemType, item.ItemID)
                        || (item.ItemType == ItemBigType.Type_Equip && item.ItemNum != 1))
                    {
                        return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Item_NotExist);
                    }
                    ItemLocType loc = ItemNewHelper.GetToItemLocType(item.ItemType, item.ItemID);
                    if (loc == ItemLocType.ItemLocMax || item.Loc != (int)loc || !bag.OnCostItemData(request.BagInfoID, 1, loc))
                    {
                        return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Item_NotExist);
                    }
                    id = item.ItemID;
                }
                else if (TaskHelper.GetTask1Param(requirement.Param2) == ItemBigType.Type_Equip)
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
                    if (loc == ItemLocType.ItemLocMax || bag.GetItemNumber(ItemBigType.Type_Item, id, loc) < count)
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

                // 交付扣除和完成销毁分开处理：未配 Finish_Destroy_Id 只扣需求量，配置后清掉对应背包页内该 ID 的全部剩余量。
                List<RewardItem> destroyItems = TaskHelper.GetTask1DestroyItems(requirement.Finish_Destroy_Id, bag.GetItemByLoc);
                if (destroyItems.Count > 0 && !bag.OnCostItemData(destroyItems, ItemLocType.ItemLocMax, ItemGetWay.TaskReward))
                {
                    return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
                }
                progress.Progress = count;
                progress.Completed = true;
                progress.SubmittedItemId = id;
                // 批处理结束时先刷新扣除后剩余的持有量，再计算主任务状态并一起推送。
                self.TaskItemsPending = true;
            }
            return ErrorCode.ERR_Success;
        }
    }
}
