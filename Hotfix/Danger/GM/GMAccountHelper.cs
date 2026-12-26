using System;
using System.Collections.Generic;
using System.Linq;

namespace ET
{
    public static class GMAccountHelper
    {
        /// <summary>
        /// gmaccount#TestAccount_GM.Id：先校验整行、生成装备和宠物，再覆盖角色数据并同步、存档。
        /// 保留当前职业；旧装备按槽位退包，宠物按配置 ID 更新；无效主线目标跳过，其他初始化继续，任务不执行领奖。
        /// </summary>
        public static async ETTask Apply(Unit unit, int configId)
        {
            if (unit.Type != UnitType.Player)
            {
                return;
            }

            RoleInfoComponentServer role = unit.GetComponent<RoleInfoComponentServer>();
            bool initializeTeamRobot = role.RoleInfo.RobotId == 1 && configId == 10061;
            if (initializeTeamRobot && role.TeamRobotAccountInitialized)
            {
                return;
            }
            // 内网和版号服直接开放；其他环境仍校验服务端账号的 GM 白名单。
            bool isBanHao = Game.Options.StartConfig.Replace('\\', '/').TrimEnd('/')
                .Equals("StartConfig/BanHao", StringComparison.OrdinalIgnoreCase);
            if (!CommonHelper.IsInnerNet() && !isBanHao && !GMHelp.GmAccount.Contains(role.Account))
            {
                Log.Warning("gmaccount 无 GM 权限");
                return;
            }

            if (!LDTestAccount_GMCategory.Instance.Contain(configId))
            {
                Log.Warning($"gmaccount 配置不存在：{configId}");
                return;
            }

            LDTestAccount_GM config = LDTestAccount_GMCategory.Instance.Get(configId);
            if (!LDExp_LvCategory.Instance.Contain(config.Role_Level) || config.Role_Level <= 0
                || config.Diamond_Num < 0 || config.Tie_Diamond_Num < 0
                || config.Gold_Num < 0 || config.Silver_Num < 0 || config.Copper_Num < 0
                || config.Tie_Gold_Num < 0 || config.Tie_Silver_Num < 0 || config.Tie_Copper_Num < 0
                || config.skill_point < 0 || config.Skill < 0 || config.Skill > 2
                || (config.Is_All_Mount == 1 && (config.Mount_Level <= 0 || !LDExp_LvCategory.Instance.Contain(config.Mount_Level))))
            {
                Log.Warning($"gmaccount 等级、货币或技能配置无效：{configId}");
                return;
            }

            BagComponentServer bag = unit.GetComponent<BagComponentServer>();
            List<BagInfo> equipment = PrepareEquipment(config, role.RoleInfo.Occ);
            List<PetInfo> pets = PreparePets(unit, config);
            if (equipment == null || pets == null)
            {
                return;
            }

            HashSet<int> slots = new HashSet<int>(equipment.Where(item => item.Loc == (int)ItemLocType.ItemLocEquip)
                .Select(item => ItemNewHelper.GetNewEquipCaoWei(item.ItemID)));
            List<BagInfo> replaced = bag.GetItemByLoc(ItemLocType.ItemLocEquip)
                .Where(item => slots.Contains(ItemNewHelper.GetNewEquipCaoWei(item.ItemID))).ToList();
            int requiredCells = replaced.Count + equipment.Count(item => item.Loc == (int)ItemLocType.ItemLocBag);
            if (bag.GetBagLeftCell() < requiredCells)
            {
                Log.Warning($"gmaccount 背包空间不足，旧装备及不能穿戴的装备需要 {requiredCells} 格");
                return;
            }

            // 先完成全部已配置引导并同步，避免后续升级、任务及装备推送再次触发；随角色一起存档。
            CompleteBeginnerGuides(role.RoleInfo);
            MessageHelper.SendToClient(unit, new M2C_UpdateRoleInfoMessage { RoleInfo = role.RoleInfo });

            // 全部预检通过后才改角色；等级沿用现有入口，货币用差额达到覆盖效果。
            role.RoleInfo.Exp = 0;
            role.UpdateRoleData(UserDataType.Level, (config.Role_Level - role.RoleInfo.Lv).ToString());
            SetCurrency(role, 1, config.Diamond_Num);
            SetCurrency(role, 2, config.Tie_Diamond_Num);
            SetCurrency(role, 4, (long)config.Gold_Num * 10000 + (long)config.Silver_Num * 100 + config.Copper_Num);
            SetCurrency(role, 5, (long)config.Tie_Gold_Num * 10000 + (long)config.Tie_Silver_Num * 100 + config.Tie_Copper_Num);
            // ItemType=3、ItemId=10 的技能点沿用模板覆盖规则，按差额同步并随角色存档。
            SetCurrency(role, ResourceItemId.Sp, config.skill_point);
            role.RoleInfo.Sign = config.Personal_Sign;

            ApplyEquipment(unit, equipment, replaced);
            ApplyAppearance(unit, config);
            ApplySkills(unit, config);
            ApplyMounts(unit, config);
            ApplyPets(unit, pets);
            CompleteTasks(unit, config);

            Function_Fight.UnitUpdateProperty_Base(unit, true, true, RoleAttributeChangeSource.GM);
            if (initializeTeamRobot)
            {
                // 所有预检和模板操作成功才标记；与本次角色数据一起保存，后续重复请求直接跳过。
                role.TeamRobotAccountInitialized = true;
            }
            UnitHelper.BroadcastUnitAppear(unit);
            MessageHelper.SendToClient(unit, new M2C_UpdateRoleInfoMessage { RoleInfo = role.RoleInfo });
            await unit.GetComponent<DBSaveComponent>().UpdateCacheDBAsync();
            Log.Warning($"gmaccount 完成：UnitId={unit.Id} ConfigId={configId}");
        }

        /// <summary>引导完成记录保存组首 ID；包含当前关闭的组，后续开启时也不再触发。</summary>
        private static void CompleteBeginnerGuides(RoleInfo role)
        {
            foreach (LDGuide guide in LDGuideCategory.Instance.GetAll().Values)
            {
                if (guide.Trigger_Condition > 0 && !role.CompleteGuideIds.Contains(guide.Id))
                {
                    role.CompleteGuideIds.Add(guide.Id);
                }
            }
            role.BeginnerGuideProgresses.Clear();
        }

        private static void SetCurrency(RoleInfoComponentServer role, int itemId, long value)
        {
            role.UpdateRoleData(UserDataType.ItemResource, (value - RoleCurrencyHelper.Get(role.RoleInfo, itemId)).ToString(), true, ItemGetWay.GM, itemId: itemId);
        }

        private static List<BagInfo> PrepareEquipment(LDTestAccount_GM config, int occupation)
        {
            List<BagInfo> result = new List<BagInfo>();
            if (string.IsNullOrWhiteSpace(config.Equip))
            {
                return result;
            }

            int equipmentConfigId = 0;
            foreach (string entry in config.Equip.Split('|'))
            {
                string[] parts = entry.Split('~');
                if (parts.Length != 2 || !int.TryParse(parts[0], out int entryOccupation)
                    || !int.TryParse(parts[1], out int entryId))
                {
                    Log.Warning($"gmaccount Equip 格式错误：{entry}");
                    return null;
                }
                if (entryOccupation == occupation)
                {
                    equipmentConfigId = entryId;
                    break;
                }
            }
            if (!LDTestAccount_EquipCategory.Instance.Contain(equipmentConfigId))
            {
                Log.Warning($"gmaccount 缺少当前职业套装：Occupation={occupation} EquipConfigId={equipmentConfigId}");
                return null;
            }

            LDTestAccount_Equip suit = LDTestAccount_EquipCategory.Instance.Get(equipmentConfigId);
            if (suit.Occupation != occupation)
            {
                Log.Warning($"gmaccount 套装职业不匹配：{equipmentConfigId}");
                return null;
            }

            Dictionary<int, int> counts = new Dictionary<int, int>();
            foreach (int equipId in suit.Equip_Suit)
            {
                if (!LDEquipCategory.Instance.Contain(equipId))
                {
                    Log.Warning($"gmaccount 装备不存在：{equipId}");
                    return null;
                }
                int slot = ItemNewHelper.GetNewEquipCaoWei(equipId);
                counts.TryGetValue(slot, out int count);
                // 普通职业、等级和槽位限制仍生效；重复帽子只穿第一件，其他不能穿的装备留在背包。
                bool canWear = slot != EquipCaoWeiTypeEnum.None && count < ItemNewHelper.GetEquipCaoWeiMaxCount(slot)
                    && ItemNewHelper.CheckCanWearEquip(equipId, occupation)
                    && LDEquipCategory.Instance.Get(equipId).UseLv <= config.Role_Level;
                if (canWear)
                {
                    counts[slot] = count + 1;
                }
                BagInfo equipment = new BagInfo
                {
                    BagInfoID = IdGenerater.Instance.GenerateId(),
                    ItemType = ItemBigType.Type_Equip,
                    ItemID = equipId,
                    ItemNum = 1,
                    Loc = canWear ? (int)ItemLocType.ItemLocEquip : (int)ItemLocType.ItemLocBag,
                    ItemFlags = ItemTradeStatus.Tradable,
                    GetWay = $"{ItemGetWay.GM}_{TimeHelper.ServerNow()}",
                };
                ItemAddHelper.InitEquipAttributes(equipment);
                result.Add(equipment);
            }
            return result;
        }

        private static void ApplyEquipment(Unit unit, List<BagInfo> equipment, List<BagInfo> replaced)
        {
            BagComponentServer bag = unit.GetComponent<BagComponentServer>();
            SkillSetComponentServer skills = unit.GetComponent<SkillSetComponentServer>();
            M2C_RoleBagUpdate update = new M2C_RoleBagUpdate();
            foreach (BagInfo oldItem in replaced)
            {
                bag.OnChangeItemLoc(oldItem, ItemLocType.ItemLocBag, ItemLocType.ItemLocEquip);
                skills.OnTakeOffEquip(ItemLocType.ItemLocEquip, oldItem);
                update.BagInfoUpdate.Add(oldItem);
            }
            foreach (BagInfo newItem in equipment)
            {
                bag.GetItemByLoc((ItemLocType)newItem.Loc).Add(newItem);
                if (newItem.Loc == (int)ItemLocType.ItemLocEquip)
                {
                    newItem.BindOnWear();
                    skills.OnWearEquip(newItem);
                }
                update.BagInfoAdd.Add(newItem);
            }
            BagSortHelper.SortIfNeeded(bag.GetItemByLoc(ItemLocType.ItemLocBag), ItemLocType.ItemLocBag);
            skills.RefreshEquipSuitSkills();
            UnitInfoComponent appearance = unit.GetComponent<UnitInfoComponent>();
            appearance.MainHandId = bag.GetWuqiItemId();
            appearance.OffHandId = bag.GetFuShouItemId();
            MessageHelper.SendToClient(unit, update);
        }

        private static void ApplyAppearance(Unit unit, LDTestAccount_GM config)
        {
            RoleInfo role = unit.GetComponent<RoleInfoComponentServer>().RoleInfo;
            if (config.Is_All_RoleHead == 1)
            {
                foreach (int id in LDRoleHeadCategory.Instance.GetAll().Keys)
                {
                    role.AddRoleHead(id);
                }
            }
            if (config.Is_All_RoleHead_Frame == 1)
            {
                foreach (int id in LDRoleHeadFrameCategory.Instance.GetAll().Keys)
                {
                    role.AddRoleHeadFrame(id);
                }
            }
            if (config.Is_All_Title == 1)
            {
                TitleComponentServer titles = unit.GetComponent<TitleComponentServer>();
                foreach (int id in LDTitleCategory.Instance.GetAll().Keys)
                {
                    if (!titles.IsHaveTitle(id))
                    {
                        titles.OnActiveTile(id);
                    }
                }
                titles.TitleUpdateResult.TitleList = titles.TitleList;
                MessageHelper.SendToClient(unit, titles.TitleUpdateResult);
            }
            if (config.Is_All_Fashion == 1)
            {
                BagComponentServer bag = unit.GetComponent<BagComponentServer>();
                foreach (int id in LDFashionCategory.Instance.GetAll().Keys)
                {
                    if (bag.GetFashionInfo(id) != null)
                    {
                        continue;
                    }
                    bag.FashionActiveList.Add(new FashionInfo { FashionId = id, ActivteTime = TimeHelper.ServerNow() });
                }
                bag.SyncFashionActiveList(unit);
            }
        }

        private static void ApplySkills(Unit unit, LDTestAccount_GM config)
        {
            RoleInfo role = unit.GetComponent<RoleInfoComponentServer>().RoleInfo;
            SkillSetComponentServer skills = unit.GetComponent<SkillSetComponentServer>();
            skills.CheckOccSkill(role.Occ);
            int normalSkill = LDOccupationCategory.Instance.Get(role.Occ).Skill_Normal_Default;
            foreach (SkillPro skill in skills.SkillList)
            {
                if (skill.SkillSource != SkillSourceEnum.Occupation)
                {
                    continue;
                }
                skill.Actived = config.Skill == 0 && skill.SkillID != normalSkill ? 0 : 1;
                skill.Level = skill.Actived == 0 ? 0 : config.Skill == 2
                    ? LDSkill_Battle_LvCategory.Instance.GetSkillMaxLv(skill.SkillID) : 1;
            }
            // 满级仍受当前角色等级限制；同步前按 Skill_Battle_Lv.Learn_Lv 下调超限技能。
            skills.CheckSkillLearnLevel();
            skills.UpdateSkillSet();

            // 测试账号全部学习制造类型和已开放配方，Life_Skill 当前为 0 的行也按此规则处理。
            for (int type = 1; type <= RoleInfoComponentServerSystem.MakeTypeCount; type++)
            {
                if (!role.MakeTypeList.Contains(type))
                {
                    role.MakeTypeList.Add(type);
                }
            }
            foreach (LDSkill_Make recipe in LDSkill_MakeCategory.Instance.GetAll().Values)
            {
                if (recipe.Is_Close == 0 && !role.MakeIdList.Contains(recipe.Id))
                {
                    role.MakeIdList.Add(recipe.Id);
                }
            }
        }

        private static void ApplyMounts(Unit unit, LDTestAccount_GM config)
        {
            if (config.Is_All_Mount != 1)
            {
                return;
            }
            MountComponentServer mounts = unit.GetComponent<MountComponentServer>();
            mounts.GrantAllEnabled();
            foreach (MountInfo mount in mounts.MountInfos)
            {
                mount.MountLv = config.Mount_Level;
                mount.MountExp = 0;
                MountHelper.EnsureAddPoint(mount);
                MountHelper.ApplyAptitudeAttributes(mount);
                mounts.NotifyMountUpdate(mount);
            }
            mounts.RefreshPlayerMountAttrs();
        }

        private static List<PetInfo> PreparePets(Unit unit, LDTestAccount_GM config)
        {
            List<PetInfo> result = new List<PetInfo>();
            if (string.IsNullOrWhiteSpace(config.Pet))
            {
                return result;
            }
            PetComponentServer pets = unit.GetComponent<PetComponentServer>();
            HashSet<int> configIds = new HashSet<int>();
            foreach (string entry in config.Pet.Split('|'))
            {
                string[] parts = entry.Split('~');
                if (parts.Length != 4 || !int.TryParse(parts[0], out int id) || !LDPetCategory.Instance.Contain(id)
                    || !int.TryParse(parts[1], out int level) || level <= 0 || level > config.Role_Level + 5
                    || !LDExp_LvCategory.Instance.Contain(level)
                    || !int.TryParse(parts[2], out int star) || star <= 0 || star > LDPetCategory.Instance.Get(id).Star_Limit
                    || !int.TryParse(parts[3], out int skillSlotCount) || skillSlotCount < 2 || skillSlotCount > 6 || !configIds.Add(id))
                {
                    Log.Warning($"gmaccount Pet 配置无效：{entry}");
                    return null;
                }

                PetInfo existing = pets.PetInfos.FirstOrDefault(pet => pet.ConfigId == id);
                PetInfo pet = existing == null ? pets.GenerateNewPet(id) : MongoHelper.Clone(existing);
                pet.PetLv = level;
                pet.PetExp = 0;
                pet.Star = star;
                // 第四项固定额外技能槽数；槽内技能沿用洗练随机规则，先天和异化技能仍读宠物配置。
                PetHelper.InitPetSkills(pet, skillSlotCount);
                result.Add(pet);
            }
            return result;
        }

        private static void ApplyPets(Unit unit, List<PetInfo> prepared)
        {
            PetComponentServer pets = unit.GetComponent<PetComponentServer>();
            M2C_PetListUpdate update = new M2C_PetListUpdate();
            foreach (PetInfo pet in prepared)
            {
                int index = pets.PetInfos.FindIndex(existing => existing.Id == pet.Id);
                if (index < 0)
                {
                    pets.PetInfos.Add(pet);
                    pets.OnPetAdded(pet);
                    update.PetInfoAdd.Add(pet);
                }
                else
                {
                    pets.PetInfos[index] = pet;
                    update.PetInfoUpdate.Add(pet);
                }
                pets.UpdatePetAttribute(pet, true);
            }
            MessageHelper.SendToClient(unit, update);
        }

        /// <summary>主线仅前置记已交付，目标接取并追踪；未配置目标时主线全清，无效目标保留原主线。支线全清；日常、周常任务全部完成待领取；成就前置记已领取，最后一档完成待领取，不执行发奖。</summary>
        private static void CompleteTasks(Unit unit, LDTestAccount_GM config)
        {
            TaskComponentServer tasks = unit.GetComponent<TaskComponentServer>();
            Dictionary<int, LDTask_1> mainTasks = LDTask_1Category.Instance.GetAll().Values
                .Where(task => task.Type == 1).ToDictionary(task => task.Id);
            HashSet<int> completed = new HashSet<int>();
            bool updateMainTasks = config.Main_Task_Id <= 0 || mainTasks.ContainsKey(config.Main_Task_Id);
            if (!updateMainTasks)
            {
                // 缺失或非主线目标不清进度、不创建任务，其他模板内容和支线仍继续应用。
                Log.Warning($"gmaccount 主线任务不存在或不是主线，保留原进度：ConfigId={config.Id} Main_Task_Id={config.Main_Task_Id}");
            }
            else if (config.Main_Task_Id > 0)
            {
                // 按Next_Id反向查前置，不按ID大小猜顺序；任务链分支和空后继都按配置处理。
                Dictionary<int, List<int>> predecessors = new Dictionary<int, List<int>>();
                foreach (LDTask_1 task in mainTasks.Values)
                {
                    int[] nextTaskIds = task.Next_Id ?? Array.Empty<int>();
                    foreach (int next in nextTaskIds)
                    {
                        if (!mainTasks.ContainsKey(next))
                        {
                            continue;
                        }
                        if (!predecessors.TryGetValue(next, out List<int> previous))
                        {
                            previous = new List<int>();
                            predecessors.Add(next, previous);
                        }
                        previous.Add(task.Id);
                    }
                }

                Queue<int> pending = new Queue<int>();
                HashSet<int> visited = new HashSet<int> { config.Main_Task_Id };
                pending.Enqueue(config.Main_Task_Id);
                while (pending.Count > 0)
                {
                    if (!predecessors.TryGetValue(pending.Dequeue(), out List<int> previous))
                    {
                        continue;
                    }
                    foreach (int id in previous)
                    {
                        if (!visited.Add(id))
                        {
                            continue;
                        }
                        completed.Add(id);
                        pending.Enqueue(id);
                    }
                }
            }
            else
            {
                completed.UnionWith(mainTasks.Keys);
            }

            if (updateMainTasks)
            {
                // 覆盖主线进度，同时修正旧GM逻辑误完成的目标及后续；支线由 Is_All_Other_Task 单独处理。
                tasks.RoleComoleteTaskList_1.RemoveAll(id => mainTasks.ContainsKey(id));
                tasks.RoleComoleteTaskList_1.AddRange(completed);
                tasks.RoleTaskList_1.RemoveAll(task => mainTasks.ContainsKey(task.taskID));
                // GM 覆盖主线进度时一并移除这些前置的分支选择，避免保留已被覆盖的锁定结果。
                tasks.TaskBranches.RemoveAll(branch => mainTasks.ContainsKey(branch.ParentTaskId));
                if (config.Main_Task_Id > 0)
                {
                    TaskPro current = tasks.CreateTask_1(config.Main_Task_Id);
                    current.TrackStatus = 1;
                }
            }

            if (config.Is_All_Other_Task == 1)
            {
                HashSet<int> sideTasks = new HashSet<int>(LDTask_1Category.Instance.GetAll().Values
                    .Where(task => task.Type == 2).Select(task => task.Id));
                tasks.RoleTaskList_1.RemoveAll(task => sideTasks.Contains(task.taskID));
                foreach (int taskId in sideTasks)
                {
                    if (tasks.RoleComoleteTaskList_1.Contains(taskId))
                    {
                        continue;
                    }
                    tasks.RoleComoleteTaskList_1.Add(taskId);
                }

                // 只完成日常、周常任务列表；活跃度档位仍按领取任务奖励后获得的实际点数判定。
                HashSet<int> dailyWeeklyGroups = new HashSet<int>(LDTask_GroupCategory.Instance.GetAll().Values
                    .Where(group => group.Page == TaskGroupPage.List
                        && (group.Belong == BelongReddot.Belong_12602 || group.Belong == BelongReddot.Belong_12603))
                    .Select(group => group.Id));
                foreach (LDTask_2 task in LDTask_2Category.Instance.GetAll().Values)
                {
                    if (task.Is_Close == 1 || !dailyWeeklyGroups.Contains(task.Group)
                        || tasks.RoleComoleteTaskList_2.Contains(task.Id))
                    {
                        continue;
                    }
                    TaskPro progress = tasks.GetTaskById_2(task.Id) ?? tasks.CreateTask_2(task.Id);
                    if (progress.taskStatus == TaskStatuEnum.Commited)
                    {
                        continue;
                    }
                    progress.taskTargetNum_1 = Math.Max(1, task.Param1);
                    progress.taskStatus = TaskStatuEnum.Completed;
                }

                HashSet<int> achievementBelongs = new HashSet<int>(LDBelongCategory.Instance.GetAll().Values
                    .Where(belong => belong.Belong_Id == BelongReddot.Belong_12604).Select(belong => belong.Id));
                HashSet<int> achievementGroups = new HashSet<int>(LDTask_GroupCategory.Instance.GetAll().Values
                    .Where(group => achievementBelongs.Contains(group.Belong)).Select(group => group.Id));
                var achievementChains = LDTask_2Category.Instance.GetAll().Values
                    .Where(task => task.Is_Close != 1 && achievementGroups.Contains(task.Group))
                    .GroupBy(task => (task.Group, task.Sub_Group));
                foreach (var chain in achievementChains)
                {
                    LDTask_2 last = chain.OrderBy(task => task.Sub_Group_Number).ThenBy(task => task.Id).Last();
                    foreach (LDTask_2 task in chain)
                    {
                        if (task.Id == last.Id)
                        {
                            continue;
                        }
                        if (!tasks.RoleComoleteTaskList_2.Contains(task.Id))
                        {
                            tasks.RoleComoleteTaskList_2.Add(task.Id);
                        }
                        TaskPro previous = tasks.GetTaskById_2(task.Id);
                        if (previous != null)
                        {
                            previous.taskStatus = TaskStatuEnum.Commited;
                        }
                    }

                    // 已领取过的最后一档不能重置为待领取，避免重复发奖。
                    TaskPro progress = tasks.GetTaskById_2(last.Id) ?? tasks.CreateTask_2(last.Id);
                    progress.taskTargetNum_1 = Math.Max(1, last.Param1);
                    progress.taskStatus = tasks.RoleComoleteTaskList_2.Contains(last.Id)
                        ? TaskStatuEnum.Commited : TaskStatuEnum.Completed;
                }
            }
            tasks.SendToUpdateTask();
        }
    }
}
