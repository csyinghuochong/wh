using System;
using System.Collections.Generic;

namespace ET
{
    // 首次鉴定消耗鉴定符，再次鉴定读取全局消耗；两种操作均在成功后覆盖鉴定属性。
    [ActorMessageHandler]
    public class C2M_EquipAppraiseHandler : AMActorLocationRpcHandler<Unit, C2M_EquipAppraiseRequest, M2C_EquipAppraiseResponse>
    {
        protected override async ETTask Run(Unit unit, C2M_EquipAppraiseRequest request, M2C_EquipAppraiseResponse response, Action reply)
        {
            await ETTask.CompletedTask;
            BagComponentServer bag = unit.GetComponent<BagComponentServer>();
            BagInfo equip = bag.GetItemByUId(request.OperateItemID);
            if (equip == null || equip.ItemType != ItemBigType.Type_Equip
                || (equip.Loc != (int)ItemLocType.ItemLocEquip && !ItemNewHelper.IsValideBagLoc(equip.Loc)))
            {
                response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Item_NotExist);
                reply();
                return;
            }

            // 只按已有鉴定属性判断消耗方式；已鉴定装备不读取或消耗请求中的鉴定符。
            bool isReappraise = equip.AppraiseAttrList.Count > 0;
            if ((!isReappraise && request.CostItemId <= 0) || !LDEquipCategory.Instance.Contain(equip.ItemID))
            {
                response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Invalid_Data);
                reply();
                return;
            }

            // 先生成完整结果，无法生成或区间错误时不扣费，也不清空原鉴定属性。
            LDEquip config = LDEquipCategory.Instance.Get(equip.ItemID);
            if (!TryGenerateAttributes(config, out List<AttributeItem> attributes))
            {
                response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Invalid_Data);
                reply();
                return;
            }

            if (isReappraise)
            {
                if (!TryGetReappraiseCosts(out List<RewardItem> costs))
                {
                    response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Invalid_Data);
                    reply();
                    return;
                }

                if (!bag.OnCostItemData(costs, ItemLocType.ItemLocBag, ItemGetWay.CostItem))
                {
                    response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_NoItem);
                    reply();
                    return;
                }
            }
            else
            {
                BagInfo scroll = bag.GetItemByUId(request.CostItemId);
                if (scroll == null || scroll.ItemType != ItemBigType.Type_Item || !ItemNewHelper.IsValideBagLoc(scroll.Loc)
                    || !LDItemCategory.Instance.Contain(scroll.ItemID))
                {
                    response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_NoItem);
                    reply();
                    return;
                }

                LDItem scrollConfig = LDItemCategory.Instance.Get(scroll.ItemID);
                if (scrollConfig.ItemType != ItemTypeEnum.SubType_Identify_50 || scrollConfig.GetTypeParam1() <= 0)
                {
                    response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Invalid_Data);
                    reply();
                    return;
                }

                if (scrollConfig.GetTypeParam1() < config.UseLv)
                {
                    response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Equip_Over_Level);
                    reply();
                    return;
                }

                if (!bag.OnCostItemData(scroll.BagInfoID, 1, (ItemLocType)scroll.Loc))
                {
                    response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_NoItem);
                    reply();
                    return;
                }
            }

            // 扣费至属性写入之间没有异步让出；装备随 BagComponentServer 的现有缓存存档持久化。
            equip.AppraiseAttrList.Clear();
            equip.AppraiseAttrList.AddRange(attributes);
            equip.BindOnOperate();
            if (equip.Loc == (int)ItemLocType.ItemLocEquip)
            {
                Function_Fight.UnitUpdateProperty_Base(unit, true, true);
            }

            M2C_RoleBagUpdate update = new M2C_RoleBagUpdate();
            update.BagInfoUpdate.Add(equip);
            MessageHelper.SendToClient(unit, update);
            response.EquipInfo = equip;
            reply();
        }

        private static bool TryGenerateAttributes(LDEquip equip, out List<AttributeItem> attributes)
        {
            attributes = new List<AttributeItem>();
            if (equip.Appraise_Lv < 0)
            {
                return false;
            }

            LDEquip_Appraise appraiseConfig = null;
            if (equip.Appraise_Attribute == null || equip.Appraise_Attribute.Length == 0)
            {
                // 仅内网测试：未配置鉴定属性时使用 Equip_Appraise 的 2510 行，不修改装备配置。
                const int defaultAppraiseId = 2510;
                if (!CommonHelper.IsInnerNet() || !LDEquip_AppraiseCategory.Instance.Contain(defaultAppraiseId))
                {
                    return false;
                }

                appraiseConfig = LDEquip_AppraiseCategory.Instance.Get(defaultAppraiseId);
            }
            else
            {
                if (equip.Appraise_Lv == 0)
                {
                    return false;
                }

                int attributeId = equip.Appraise_Attribute[RandomHelper.RandomNumber(0, equip.Appraise_Attribute.Length)];
                foreach (LDEquip_Appraise config in LDEquip_AppraiseCategory.Instance.GetAll().Values)
                {
                    if (config.Attribute_Type != attributeId || config.Appraise_Lv != equip.Appraise_Lv)
                    {
                        continue;
                    }

                    appraiseConfig = config;
                    break;
                }
            }

            if (appraiseConfig == null || appraiseConfig.Attribute_Min > appraiseConfig.Attribute_Max)
            {
                return false;
            }

            attributes.Add(new AttributeItem
            {
                AttributeID = appraiseConfig.Attribute_Type,
                // 随机接口上界不包含在内，先转 long 再加 1，保证最大配置值可取且不会溢出。
                AttributeValue = RandomHelper.NextLong(appraiseConfig.Attribute_Min, (long)appraiseConfig.Attribute_Max + 1)
            });
            return true;
        }

        private static bool TryGetReappraiseCosts(out List<RewardItem> costs)
        {
            costs = new List<RewardItem>();
            const string key = "Global_Equip_Appraise_Consume";
            if (!LDGlobalValueCategory.Instance.ContainKey(key))
            {
                return false;
            }

            string raw = LDGlobalValueCategory.Instance.GetByKey(key).Value;
            if (string.IsNullOrWhiteSpace(raw))
            {
                return false;
            }

            try
            {
                costs = ItemNewHelper.GetRewardItems(raw.Trim().Trim('{', '}').Trim());
            }
            catch (FormatException)
            {
                return false;
            }
            catch (OverflowException)
            {
                return false;
            }

            foreach (RewardItem cost in costs)
            {
                if (cost.ItemNum <= 0 || cost.ItemID <= 0 || cost.ItemType != ItemBigType.Type_Item
                    || !LDItemCategory.Instance.Contain(cost.ItemID))
                {
                    return false;
                }
            }

            return costs.Count > 0;
        }
    }
}
