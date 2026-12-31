using System;
using System.Collections.Generic;

namespace ET
{
    [ActorMessageHandler]
    public class C2M_HomeWarehouseBuyCellHandler : AMActorLocationRpcHandler<Unit, C2M_HomeWarehouseBuyCellRequest, M2C_HomeWarehouseBuyCellResponse>
    {
        /// <summary>按仓库页签 BelongID 预检配置费用与上限，扣费后提交；Home 明确拒绝时退还实际消耗，成功回传各页购买格数。</summary>
        protected override async ETTask Run(Unit unit, C2M_HomeWarehouseBuyCellRequest request, M2C_HomeWarehouseBuyCellResponse response, Action reply)
        {
            if (request.BelongID <= 0 || !LDBelongCategory.Instance.Contain(request.BelongID))
            {
                response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Invalid_Data);
                reply();
                return;
            }

            M2Home_WarehouseRequest innerRequest = new M2Home_WarehouseRequest
            {
                OperateType = HomeWarehouseOperation.BuyCell,
                BelongID = request.BelongID,
                Preview = true,
            };
            Home2M_WarehouseResponse inner = await HomeWarehouseMapHelper.Call(unit, innerRequest);
            if (inner.Error != ErrorCode.ERR_Success)
            {
                response.Error = inner.Error;
                response.Message = inner.Message;
                reply();
                return;
            }

            BagComponentServer bag = unit.GetComponent<BagComponentServer>();
            RewardItem cost = inner.Cost;
            int fallbackId = ItemNewHelper.GetCostFallbackItemId(cost.ItemType, cost.ItemID);
            List<BagInfo> originals = new List<BagInfo>();
            foreach (BagInfo item in bag.GetAllItems())
            {
                if (ItemNewHelper.IsValideBagLoc(item.Loc) && item.ItemType == cost.ItemType
                        && (item.ItemID == cost.ItemID || item.ItemID == fallbackId))
                {
                    originals.Add(UnionWarehouseHelper.CloneBagInfo(item, item.ItemNum));
                }
            }

            Dictionary<int, long> currency = new Dictionary<int, long>();
            SnapshotCurrency(bag, currency, cost.ItemType, cost.ItemID);
            SnapshotCurrency(bag, currency, cost.ItemType, fallbackId);
            if (!bag.OnCostItemData(new List<RewardItem> { cost }, ItemLocType.ItemLocBag, ItemGetWay.CostItem))
            {
                response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_NoItem);
                reply();
                return;
            }

            List<BagInfo> refunds = new List<BagInfo>();
            foreach (BagInfo original in originals)
            {
                BagInfo current = bag.GetItemByUId(original.BagInfoID);
                int count = original.ItemNum - (current == null ? 0 : current.ItemNum);
                if (count > 0)
                {
                    BagInfo refund = UnionWarehouseHelper.CloneBagInfo(original, count);
                    refund.BagInfoID = IdGenerater.Instance.GenerateId();
                    refunds.Add(refund);
                }
            }
            foreach (int itemId in new List<int>(currency.Keys))
            {
                currency[itemId] -= bag.GetItemNumber(ItemBigType.Type_Item, itemId);
            }

            innerRequest.Preview = false;
            IntLongPair addedCells = inner.WarehouseAddedCells.Find(entry => entry.KeyId == request.BelongID);
            innerRequest.AddedCellNum = addedCells == null ? 0 : (int)addedCells.Value;
            inner = await HomeWarehouseMapHelper.Call(unit, innerRequest);
            response.Error = inner.Error;
            response.Message = inner.Message;
            if (inner.Error != ErrorCode.ERR_Success)
            {
                foreach (BagInfo original in originals)
                {
                    HomeWarehouseMapHelper.RestoreRemainingStatus(unit, original);
                }
                foreach (KeyValuePair<int, long> entry in currency)
                {
                    if (entry.Value > 0)
                    {
                        unit.GetComponent<RoleInfoComponentServer>().UpdateRoleData(UserDataType.ItemResource,
                                entry.Value.ToString(), true, 0, itemId: entry.Key);
                    }
                }
                foreach (BagInfo refund in refunds)
                {
                    int error = await HomeWarehouseMapHelper.DeliverItem(unit, refund);
                    if (error != ErrorCode.ERR_Success)
                    {
                        response.Error = error;
                    }
                }
            }

            response.WarehouseList = inner.WarehouseList;
            response.WarehouseGold = inner.WarehouseGold;
            response.WarehouseAddedCells = inner.WarehouseAddedCells;
            reply();
        }

        private static void SnapshotCurrency(BagComponentServer bag, Dictionary<int, long> snapshot, int itemType, int itemId)
        {
            if (ItemNewHelper.GetItemToUserDataType(itemType, itemId) == UserDataType.ItemResource && !snapshot.ContainsKey(itemId))
            {
                snapshot.Add(itemId, bag.GetItemNumber(itemType, itemId));
            }
        }
    }
}
