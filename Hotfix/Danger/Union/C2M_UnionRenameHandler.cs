using System;
using System.Collections.Generic;

namespace ET
{
    [ActorMessageHandler]
    public class C2M_UnionRenameHandler : AMActorLocationRpcHandler<Unit, C2M_UnionRenameRequest, M2C_UnionRenameResponse>
    {
        protected override async ETTask Run(Unit unit, C2M_UnionRenameRequest request, M2C_UnionRenameResponse response, Action reply)
        {
            long unionId = unit.GetUnionId();
            if (unionId == 0)
            {
                response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
                reply();
                return;
            }

            if (!UnionHelper.IsValidUnionName(request.NewName))
            {
                response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
                reply();
                return;
            }

            // 公会服先检查身份及名字，扣费后提交仍重新校验。
            M2U_UnionRenameRequest innerRequest = new M2U_UnionRenameRequest
            {
                UnionId = unionId,
                UnitId = unit.Id,
                NewName = request.NewName,
                Preview = true,
            };
            U2M_UnionRenameResponse inner = (U2M_UnionRenameResponse)await ActorMessageSenderComponent.Instance.Call(DBHelper.GetUnionServerId(unit), innerRequest);
            if (inner.Error != ErrorCode.ERR_Success)
            {
                response.Error = inner.Error;
                reply();
                return;
            }

            string raw = LDGlobalValueCategory.Instance.GetByKey(GlobalValueKey.Global_Union_Name_Reset_Consume).Value.Trim();
            if (raw.StartsWith("{") && raw.EndsWith("}"))
            {
                raw = raw.Substring(1, raw.Length - 2).Trim();
            }
            List<RewardItem> costs = ItemNewHelper.GetRewardItems(raw);
            BagComponentServer bag = unit.GetComponent<BagComponentServer>();
            List<BagInfo> refundItems = new List<BagInfo>();
            foreach (BagInfo item in bag.GetAllItems())
            {
                if (!ItemNewHelper.IsValideBagLoc(item.Loc)) continue;
                refundItems.Add(UnionWarehouseHelper.CloneBagInfo(item, item.ItemNum));
            }
            Dictionary<int, long> refundCurrency = new Dictionary<int, long>();
            foreach (RewardItem cost in costs)
            {
                SnapshotCurrency(bag, refundCurrency, cost.ItemType, cost.ItemID);
                SnapshotCurrency(bag, refundCurrency, cost.ItemType, ItemNewHelper.GetCostFallbackItemId(cost.ItemType, cost.ItemID));
            }
            if (costs.Count > 0 && !bag.OnCostItemData(costs, ItemLocType.ItemLocBag, ItemGetWay.CostItem))
            {
                response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_NoItem);
                reply();
                return;
            }

            for (int i = refundItems.Count - 1; i >= 0; i--)
            {
                BagInfo original = refundItems[i];
                BagInfo current = bag.GetItemByUId(original.BagInfoID);
                original.ItemNum -= current == null ? 0 : current.ItemNum;
                if (original.ItemNum <= 0)
                {
                    refundItems.RemoveAt(i);
                    continue;
                }
                original.BagInfoID = IdGenerater.Instance.GenerateId();
            }
            foreach (int itemId in new List<int>(refundCurrency.Keys))
            {
                refundCurrency[itemId] -= bag.GetItemNumber(ItemBigType.Type_Item, itemId);
            }

            innerRequest.Preview = false;
            inner = (U2M_UnionRenameResponse)await ActorMessageSenderComponent.Instance.Call(DBHelper.GetUnionServerId(unit), innerRequest);
            response.Error = inner.Error;
            if (inner.Error != ErrorCode.ERR_Success && costs.Count > 0)
            {
                // 按实际扣除退还，包含绑定货币不足时补扣的非绑定货币及原物属性。
                foreach (var currency in refundCurrency)
                {
                    if (currency.Value > 0)
                    {
                        unit.GetComponent<RoleInfoComponentServer>().UpdateRoleData(UserDataType.ItemResource, currency.Value.ToString(), true, ItemGetWay.UnionWarehouse, itemId: currency.Key);
                    }
                }
                foreach (BagInfo item in refundItems)
                {
                    int error = await UnionWarehouseServerHelper.DeliverItem(unit, item);
                    if (error != ErrorCode.ERR_Success)
                    {
                        response.Error = error;
                    }
                }
            }
            response.UnionName = inner.UnionName;
            reply();
        }

        private static void SnapshotCurrency(BagComponentServer bag, Dictionary<int, long> snapshot, int itemType, int itemId)
        {
            int dataType = ItemNewHelper.GetItemToUserDataType(itemType, itemId);
            if (dataType == UserDataType.ItemResource && !snapshot.ContainsKey(itemId))
            {
                snapshot.Add(itemId, bag.GetItemNumber(itemType, itemId));
            }
        }
    }
}
