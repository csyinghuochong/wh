using System;
using System.Collections.Generic;

namespace ET
{
    [ActorMessageHandler]
    public class C2M_UnionWarehouseBuyCellHandler : AMActorLocationRpcHandler<Unit, C2M_UnionWarehouseBuyCellRequest, M2C_UnionWarehouseBuyCellResponse>
    {
        protected override async ETTask Run(Unit unit, C2M_UnionWarehouseBuyCellRequest request, M2C_UnionWarehouseBuyCellResponse response, Action reply)
        {
            long unionId = unit.GetUnionId();
            if (unionId == 0)
            {
                response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
                reply();
                return;
            }

            M2U_UnionWarehouseBuyCellRequest innerRequest = new M2U_UnionWarehouseBuyCellRequest
            {
                UnionId = unionId,
                UnitId = unit.Id,
                Preview = true,
            };
            long serverId = DBHelper.GetUnionServerId(unit);
            U2M_UnionWarehouseBuyCellResponse inner = (U2M_UnionWarehouseBuyCellResponse)await ActorMessageSenderComponent.Instance.Call(serverId, innerRequest);
            if (inner.Error != ErrorCode.ERR_Success)
            {
                response.Error = inner.Error;
                reply();
                return;
            }

            // 预检成功后扣个人费用；记录实际扣除，提交被明确拒绝时原样退还（含Same_Id补扣）。
            BagComponentServer bag = unit.GetComponent<BagComponentServer>();
            RewardItem cost = inner.Cost;
            List<BagInfo> refundItems = new List<BagInfo>();
            int fallbackId = ItemNewHelper.GetCostFallbackItemId(cost.ItemType, cost.ItemID);
            foreach (BagInfo item in bag.GetAllItems())
            {
                if (ItemNewHelper.IsValideBagLoc(item.Loc) && item.ItemType == cost.ItemType
                        && (item.ItemID == cost.ItemID || item.ItemID == fallbackId))
                {
                    refundItems.Add(UnionWarehouseHelper.CloneBagInfo(item, item.ItemNum));
                }
            }

            Dictionary<int, long> refundCurrency = new Dictionary<int, long>();
            SnapshotCurrency(bag, refundCurrency, cost.ItemType, cost.ItemID);
            SnapshotCurrency(bag, refundCurrency, cost.ItemType, fallbackId);
            if (!bag.OnCostItemData(new List<RewardItem> { cost }, ItemLocType.ItemLocBag, ItemGetWay.CostItem))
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
            innerRequest.AddedCellNum = inner.AddedCellNum;
            inner = (U2M_UnionWarehouseBuyCellResponse)await ActorMessageSenderComponent.Instance.Call(serverId, innerRequest);
            response.Error = inner.Error;
            if (inner.Error != ErrorCode.ERR_Success)
            {
                // RPC超时结果不确定时不自动退款；只有收到明确失败回包才执行此分支。
                foreach (KeyValuePair<int, long> currency in refundCurrency)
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

            response.AddedCellNum = inner.AddedCellNum;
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
