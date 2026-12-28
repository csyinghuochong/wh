using System.Collections.Generic;

namespace ET
{

    /// <summary>
    /// 附加方法
    /// </summary>
    public static class ItemAddHelper
    {
        /// <summary>新装备生成属性；由服务端在创建掉落实例或直接发奖入包时调用一次。</summary>
        public static void InitEquipAttributes(BagInfo bagInfo)
        {
            // 改为 false 即恢复 GM 装备属性随机取值。
            bool gmUseAverageAttributes = true;
            bool useAverageAttributes = gmUseAverageAttributes
                && !string.IsNullOrEmpty(bagInfo.GetWay)
                && int.TryParse(bagInfo.GetWay.Split('_')[0], out int getWay)
                && getWay == ItemGetWay.GM;
            LDEquip equipConfig = LDEquipCategory.Instance.Get(bagInfo.ItemID);
            bagInfo.EnhanceLevel = RandomHelper.RandomNumber(0, equipConfig.Enhance);
            bagInfo.BaseAttrList = LDEquipCategory.Instance.GetEquipAttribute(bagInfo.ItemID, useAverageAttributes);
            ItemNewHelper.SortBaseAttrList(bagInfo.BaseAttrList);
        }

        public static void OnItemUpdate( Unit self, BagInfo bagInfo)
        {
            //通知客户端背包道具发生改变
            M2C_RoleBagUpdate m2c_bagUpdate = new M2C_RoleBagUpdate();
            m2c_bagUpdate.BagInfoUpdate = new List<BagInfo>();
            m2c_bagUpdate.BagInfoUpdate.Add(bagInfo);
            MessageHelper.SendToClient(self, m2c_bagUpdate);
        }
        
        
        public static void OnGetItem(this Unit self, int getWay, BagInfo bagInfo)
        {
            if (bagInfo == null)
            {
                return;
            }
            TaskComponentServer task = self.GetComponent<TaskComponentServer>();
            task.OnGetItem_2(bagInfo.ItemType, bagInfo.ItemID);
            task.OnGetItemNumber(getWay, bagInfo.ItemType, bagInfo.ItemID, bagInfo.ItemNum);
        }
        
        public static void OnGetItem(this Unit self, int getWay, int itemType, int itemId, long itemNumber)
        {
            TaskComponentServer task = self.GetComponent<TaskComponentServer>();
            task.OnGetItem_2(itemType, itemId);
            task.OnGetItemNumber(getWay, itemType, itemId, (int)itemNumber);
        }
        
        public static void OnGetItem(this Unit self, int getWay, RewardItem rewardItem)
        {
            if (rewardItem == null)
            {
                return;
            }
            TaskComponentServer task = self.GetComponent<TaskComponentServer>();
            task.OnGetItem_2(rewardItem.ItemType, rewardItem.ItemID);
            task.OnGetItemNumber(getWay, rewardItem.ItemType, rewardItem.ItemID, rewardItem.ItemNum);
        }

        /// <summary>
        /// 任务类型2要检测一下道具数量
        /// </summary>
        /// <param name="self"></param>
        /// <param name="itemId"></param>
        public static void OnCostItem(this Unit self, int itemType, int itemId)
        {
            self.GetComponent<TaskComponentServer>().OnGetItem_2(itemType, itemId);
        }
    }
}
