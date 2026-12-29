namespace ET
{
    public static class HomeWarehouseMapHelper
    {
        public static async ETTask<Home2M_WarehouseResponse> Call(Unit unit, M2Home_WarehouseRequest request)
        {
            request.UnitId = unit.Id;
            return (Home2M_WarehouseResponse)await ActorMessageSenderComponent.Instance.Call(DBHelper.GetHomeServerId(unit), request);
        }

        /// <summary>保留原获取来源交付已有物品；背包在跨服等待期间变化时，改用邮件交付原物。</summary>
        public static async ETTask<int> DeliverItem(Unit unit, BagInfo item)
        {
            BagComponentServer bag = unit.GetComponent<BagComponentServer>();
            string getWay = string.IsNullOrEmpty(item.GetWay) ? "0" : item.GetWay;
            if (UnionWarehouseServerHelper.CanReceive(bag, item) && bag.OnAddItemData(item, getWay))
            {
                return ErrorCode.ERR_Success;
            }

            MailInfo mail = new MailInfo { MailId = IdGenerater.Instance.GenerateId() };
            mail.ParamList.Add("个人仓库物品");
            mail.ParamList.Add("背包空间不足，物品已通过邮件交付。");
            mail.ItemList.Add(item);
            return await MailHelp.SendUserMail(UnitZoneHelper.GetHomeZone(unit), unit.Id, mail);
        }

        public static void RestoreRemainingStatus(Unit unit, BagInfo original)
        {
            BagInfo current = unit.GetComponent<BagComponentServer>().GetItemByUId(original.BagInfoID);
            if (current == null || current.ItemFlags == original.ItemFlags)
            {
                return;
            }

            current.SetTradeStatus(original.ItemFlags);
            M2C_RoleBagUpdate update = new M2C_RoleBagUpdate();
            update.BagInfoUpdate.Add(current);
            MessageHelper.SendToClient(unit, update);
        }

        public static void BindRemainingItem(Unit unit, long bagInfoId)
        {
            BagInfo item = unit.GetComponent<BagComponentServer>().GetItemByUId(bagInfoId);
            if (item == null || !item.IsBindOnEquip())
            {
                return;
            }

            HomeWarehouseHelper.BindStoredItem(item);
            M2C_RoleBagUpdate update = new M2C_RoleBagUpdate();
            update.BagInfoUpdate.Add(item);
            MessageHelper.SendToClient(unit, update);
        }
    }
}
