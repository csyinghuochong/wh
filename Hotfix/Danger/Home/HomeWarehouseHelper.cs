using System;

namespace ET
{
    /// <summary>独立个人仓库的容量、堆叠和取出计算；由 Home 服在角色锁内调用并保存。</summary>
    public static class HomeWarehouseHelper
    {
        /// <summary>按最近 100 个已入账成交 Id 去重；非法金额和溢出不修改仓库，返回是否需要保存。</summary>
        public static int CreditIncome(DBHomeWarehouse warehouse, long tradeId, long gold, out bool changed)
        {
            changed = false;
            if (tradeId <= 0 || gold <= 0)
            {
                return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Invalid_Data);
            }
            if (warehouse.ConsignIncomeIds.Contains(tradeId))
            {
                return ErrorCode.ERR_Success;
            }
            if (warehouse.WarehouseGold < 0 || warehouse.WarehouseGold > long.MaxValue - gold)
            {
                return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Exceeds_Limit);
            }

            warehouse.WarehouseGold += gold;
            warehouse.ConsignIncomeIds.Add(tradeId);
            if (warehouse.ConsignIncomeIds.Count > 100)
            {
                warehouse.ConsignIncomeIds.RemoveRange(0, warehouse.ConsignIncomeIds.Count - 100);
            }
            changed = true;
            return ErrorCode.ERR_Success;
        }

        public static int CheckPut(DBHomeWarehouse warehouse, BagInfo item)
        {
            if (item == null || item.ItemNum <= 0 || !ItemNewHelper.CheckValiedItem(item)
                    || !ItemTradeStatus.CanGrant(item.ItemFlags))
            {
                return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Invalid_Data);
            }

            ItemLocType bagType = ItemNewHelper.GetToItemLocType(item.ItemType, item.ItemID);
            int capacity = GetCellMax(warehouse, bagType);
            int flags = item.IsBindOnEquip() || item.IsDungeonTradable() ? ItemTradeStatus.NonTradable : item.ItemFlags;
            int needed = ItemNewHelper.CalcNeedNewCells(warehouse.WarehouseList, item.ItemType, item.ItemID,
                    item.ItemNum, ItemNewHelper.GetNewItemPileSum(item), flags, item.MakePlayer, item.MakeTime);
            if (capacity <= 0 || needed > capacity - UnionWarehouseHelper.GetUsedCount(warehouse.WarehouseList, bagType))
            {
                return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Warehouse_Full);
            }
            return ErrorCode.ERR_Success;
        }

        /// <summary>提交前已整笔校验容量；先叠已有格，再为余量分配独立仓库格。</summary>
        public static void PutItem(DBHomeWarehouse warehouse, BagInfo incoming)
        {
            int remaining = incoming.ItemNum;
            BindStoredItem(incoming);
            int pileSum = Math.Max(1, ItemNewHelper.GetNewItemPileSum(incoming));
            if (pileSum > 1)
            {
                foreach (BagInfo item in warehouse.WarehouseList)
                {
                    if (remaining == 0)
                    {
                        break;
                    }
                    if (item.ItemType != incoming.ItemType || item.ItemID != incoming.ItemID || item.ItemNum >= pileSum
                            || !ItemNewHelper.CanStackItemFlags(item.ItemFlags, incoming.ItemFlags)
                            || !ItemNewHelper.SameMakeInfo(item.MakePlayer, item.MakeTime, incoming.MakePlayer, incoming.MakeTime))
                    {
                        continue;
                    }

                    int count = Math.Min(remaining, pileSum - item.ItemNum);
                    item.ItemNum += count;
                    BindStoredItem(item);
                    remaining -= count;
                }
            }

            while (remaining > 0)
            {
                int count = Math.Min(remaining, pileSum);
                BagInfo item = UnionWarehouseHelper.CloneBagInfo(incoming, count);
                item.BagInfoID = IdGenerater.Instance.GenerateId();
                warehouse.WarehouseList.Add(item);
                remaining -= count;
            }
            BagSortHelper.SortBagItems(warehouse.WarehouseList);
        }

        public static int GetTakeItem(DBHomeWarehouse warehouse, long bagInfoId, int itemNum, out BagInfo item)
        {
            item = null;
            if (bagInfoId <= 0 || itemNum < 0)
            {
                return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Invalid_Data);
            }

            BagInfo source = warehouse.WarehouseList.Find(value => value.BagInfoID == bagInfoId);
            if (source == null || !ItemNewHelper.CheckValiedItem(source) || !ItemTradeStatus.CanGrant(source.ItemFlags))
            {
                return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Item_NotExist);
            }

            int count = itemNum == 0 ? source.ItemNum : itemNum;
            if (count <= 0 || count > source.ItemNum)
            {
                return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_NoItem);
            }

            item = UnionWarehouseHelper.CloneBagInfo(source, count);
            BindStoredItem(item);
            return ErrorCode.ERR_Success;
        }

        public static void TakeItem(DBHomeWarehouse warehouse, long bagInfoId, int count)
        {
            BagInfo item = warehouse.WarehouseList.Find(value => value.BagInfoID == bagInfoId);
            item.ItemNum -= count;
            if (item.ItemNum == 0)
            {
                warehouse.WarehouseList.Remove(item);
                return;
            }
            BindStoredItem(item);
        }

        public static int GetCellMax(DBHomeWarehouse warehouse, ItemLocType bagType)
        {
            string key = $"Global_Warehouse_Capacity_{(int)bagType}";
            LDGlobalValueCategory globals = LDGlobalValueCategory.Instance;
            int belongId = ItemNewHelper.GetHomeWarehouseBelongId(bagType);
            if (belongId == 0 || !LDBelongCategory.Instance.Contain(belongId)
                    || !ItemNewHelper.IsValideBagLoc((int)bagType) || !globals.ContainKey(key))
            {
                return 0;
            }

            int addedCells = CellNumHelper.Get(warehouse.WarehouseAddedCells, belongId);
            long capacity = (long)globals.GetInt(key) + addedCells;
            return addedCells >= 0 && capacity > 0 && capacity <= int.MaxValue ? (int)capacity : 0;
        }

        public static void BindStoredItem(BagInfo item)
        {
            if (item.IsBindOnEquip() || item.IsDungeonTradable())
            {
                item.SetTradeStatus(ItemTradeStatus.NonTradable);
            }
        }
    }
}
