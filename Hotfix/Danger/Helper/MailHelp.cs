using System;
using System.Collections.Generic;

namespace ET
{
    public static class MailHelp
    {
        private const long ConsignMailLifetime = 30 * TimeHelper.OneDay;

        /// <summary>后台附件：类型~ID~数量~交易码，多项用|分隔；缺少或空第四段按0处理，展示码0/19不可发放。</summary>
        public static bool TryGetGMMailItems(string itemList, out List<BagInfo> items)
        {
            items = new List<BagInfo>();
            if (string.IsNullOrWhiteSpace(itemList))
            {
                return false;
            }

            string getWay = $"{ItemGetWay.ReceieMail}_{TimeHelper.ServerNow()}";
            foreach (string reward in itemList.Split('|'))
            {
                string[] fields = reward.Split('~');
                if (fields.Length != 3 && fields.Length != 4)
                {
                    return false;
                }

                if (!int.TryParse(fields[0], out int itemType) || itemType <= 0
                    || !int.TryParse(fields[1], out int itemId) || itemId <= 0
                    || !int.TryParse(fields[2], out int itemNum) || itemNum <= 0)
                {
                    return false;
                }

                int status = ItemTradeStatus.None;
                if (fields.Length == 4 && !string.IsNullOrEmpty(fields[3])
                    && (!int.TryParse(fields[3], out status) || status < 0))
                {
                    return false;
                }

                if (!ItemTradeStatus.CanGrant(status))
                {
                    return false;
                }

                if (!ItemNewHelper.IsValidItem(itemType, itemId))
                {
                    return false;
                }

                items.Add(new BagInfo
                {
                    ItemType = itemType,
                    ItemID = itemId,
                    ItemNum = itemNum,
                    ItemFlags = status,
                    GetWay = getWay,
                });
            }

            return true;
        }

        /// <summary>
        /// 指定寄售上架成功后，向服务端解析出的 TargetUserId 发送 Mail_Exchange_Designate 通知，不带附件。
        /// 模板参数顺序：0 卖家名字，1 商品名字；普通公开寄售不发送此通知。
        /// </summary>
        public static async ETTask SendConsignDesignateMail(ConsignItemInfo consignItem)
        {
            if (consignItem?.BagInfo == null || consignItem.TargetUserId <= 0)
            {
                return;
            }

            MailInfo mailInfo = new MailInfo();
            mailInfo.MailId = IdGenerater.Instance.GenerateId();
            mailInfo.ConfigId = LDMailCategory.Instance.GetMailByKey(MailKey.Mail_Exchange_Designate);
            mailInfo.ParamList.Add(consignItem.PlayerName);
            mailInfo.ParamList.Add(ItemNewHelper.GetItemName(consignItem.BagInfo, CommonHelper.GetVersionMode()));

            await SendUserMail(UnitZoneHelper.GetHomeZone(consignItem.TargetUserId), consignItem.TargetUserId, mailInfo);
        }

        private static MailInfo CreateConsignRewardMail(long mailId)
        {
            long now = TimeHelper.ServerNow();
            return new MailInfo
            {
                MailId = mailId,
                BelongId = BelongReddot.Belong_10202,
                SendTime = now,
                ValidTime = now + ConsignMailLifetime,
            };
        }

        private static bool CanMailConsignItem(BagInfo item)
        {
            return item != null && item.ItemType > 0 && item.ItemID > 0 && item.ItemNum > 0
                && ItemTradeStatus.CanGrant(item.ItemFlags);
        }

        /// <summary>求购成交后向买家发送求购成功通知，随信附上本次成交的道具。模板未配置时仍投递附件。</summary>
        public static async ETTask SendWantBuyItemMail(long userId, BagInfo bagInfo, long totalGold, long sellerGold)
        {
            if (userId <= 0 || !CanMailConsignItem(bagInfo))
            {
                return;
            }

            MailInfo mailInfo = CreateConsignRewardMail(IdGenerater.Instance.GenerateId());
            foreach (LDMail template in LDMailCategory.Instance.GetAll().Values)
            {
                if (template.Content == 89005)
                {
                    mailInfo.ConfigId = template.Id;
                    AddConsignTradeParams(mailInfo, bagInfo, totalGold, sellerGold);
                    break;
                }
            }

            bagInfo.GetWay = $"{ItemGetWay.PaiMaiBuy}_{mailInfo.SendTime}";
            mailInfo.ItemList.Add(bagInfo);

            int homeZone = UnitZoneHelper.GetHomeZone(userId);
            await SendUserMail(homeZone, userId, mailInfo, allowOverLimit: true);
        }

        /// <summary>按剩余求购量退款，沿用求购 ID，重试时能识别已发送的邮件。</summary>
        public static async ETTask<int> SendWantBuyRefundMail(ConsignWantBuyInfo info)
        {
            if (info.Id <= 0 || info.Price <= 0 || info.ItemNum <= 0)
            {
                return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Invalid_Data);
            }

            return await SendResourceMail(info.UserId, ResourceItemId.Gold, (long)info.Price * info.ItemNum,
                BelongReddot.Belong_10202, info.Id);
        }

        /// <summary>通过独立资源列表发送大额资源邮件；资源须为 Item 表 IfBag=0 的持久角色资源，数量为正 long，不生成背包附件。</summary>
        public static async ETTask<int> SendResourceMail(long userId, int itemId, long number, int belongId, long mailId = 0)
        {
            int dataType = ItemNewHelper.GetItemToUserDataType(ItemBigType.Type_Item, itemId);
            if (userId <= 0 || belongId <= 0 || number <= 0 || !RoleCurrencyHelper.IsExtraCurrency(dataType, itemId))
            {
                return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Invalid_Data);
            }

            long id = mailId > 0 ? mailId : IdGenerater.Instance.GenerateId();
            bool isConsign = belongId == BelongReddot.Belong_10202;
            MailInfo mailInfo = isConsign ? CreateConsignRewardMail(id) : new MailInfo { MailId = id, BelongId = belongId };
            mailInfo.ResourceList.Add(new IntLongPair { KeyId = itemId, Value = number });

            int homeZone = UnitZoneHelper.GetHomeZone(userId);
            return await SendUserMail(homeZone, userId, mailInfo, allowOverLimit: isConsign);
        }

        /// <summary>每 100 铜进 1 银，每 100 银进 1 金。省略为零的币种，总额为零时显示 0 铜币。</summary>
        private static string FormatConsignMoney(long totalCopper)
        {
            long gold = totalCopper / ConsignHelper.WantBuyCopperPerGold;
            long silver = totalCopper / 100 % 100;
            long copper = totalCopper % 100;
            string text = gold > 0 ? $"{gold}金币" : string.Empty;
            if (silver > 0)
            {
                text += $"{silver}银币";
            }
            if (copper > 0 || totalCopper == 0)
            {
                text += $"{copper}铜币";
            }
            return text;
        }

        /// <summary>寄售和求购成交模板共用参数，依次为商品名称、成交总价、手续费、卖家实收。</summary>
        private static void AddConsignTradeParams(MailInfo mailInfo, BagInfo bagInfo, long totalGold, long sellerGold)
        {
            mailInfo.ParamList.Add(ItemNewHelper.GetItemName(bagInfo, CommonHelper.GetVersionMode()));
            mailInfo.ParamList.Add(FormatConsignMoney(totalGold));
            mailInfo.ParamList.Add(FormatConsignMoney(totalGold - sellerGold));
            mailInfo.ParamList.Add(FormatConsignMoney(sellerGold));
        }

        /// <summary>上架商品成交后向卖家发送 Mail_Exchange_Success 通知，不带金币附件；收益发放待个人仓库接入。</summary>
        /// <param name="paiMaiItemInfo">交易服返回的实际成交数据，包含卖家 ID、商品、成交单价及实际成交数量。</param>
        public static async ETTask SendPaiMaiEmail(ConsignItemInfo paiMaiItemInfo)
        {
            if (paiMaiItemInfo?.BagInfo == null || paiMaiItemInfo.UserId <= 0 || paiMaiItemInfo.BagInfo.ItemNum <= 0)
            {
                return;
            }

            long totalGold = (long)paiMaiItemInfo.Price * paiMaiItemInfo.BagInfo.ItemNum;
            if (totalGold < 0)
            {
                return;
            }

            MailInfo mailInfo = new MailInfo();
            mailInfo.Status = 0;
            mailInfo.MailId = IdGenerater.Instance.GenerateId();
            mailInfo.ConfigId = LDMailCategory.Instance.GetMailByKey(MailKey.Mail_Exchange_Success);
            AddConsignTradeParams(mailInfo, paiMaiItemInfo.BagInfo, totalGold, ConsignHelper.GetConsignSellerGold(totalGold));
            await SendUserMail(UnitZoneHelper.GetHomeZone(paiMaiItemInfo.UserId), paiMaiItemInfo.UserId, mailInfo);
        }

        /// <summary>在线通知和登录补发共用入口；与领取附件共用角色锁，每批只读写一次邮箱。</summary>
        public static async ETTask<int> SyncServerMails(Unit unit)
        {
            using (await CoroutineLockComponent.Instance.Wait(CoroutineLockType.Received, unit.Id))
            {
                int zone = UnitZoneHelper.GetHomeZone(unit);
                DBMailInfo mailBox = await DBHelper.GetComponent<DBMailInfo>(zone, unit.Id);
                if (mailBox == null)
                {
                    return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Login_Unregister);
                }

                RoleInfo roleInfo = unit.GetComponent<RoleInfoComponentServer>().RoleInfo;
                int currentMailId = Math.Max(roleInfo.ServerMailIdCur, mailBox.ServerMailIdCur);
                if (roleInfo.ServerMailIdCur == -1 && mailBox.ServerMailIdCur == 0)
                {
                    currentMailId = -1;
                }

                Mail2G_EnterMail response = (Mail2G_EnterMail)await MessageHelper.CallActor(DBHelper.GetMailServerId(unit), new G2Mail_EnterMail
                {
                    UnitId = unit.Id,
                    ServerMailIdCur = currentMailId,
                });
                if (response.Error != ErrorCode.ERR_Success)
                {
                    return response.Error;
                }

                if (ApplyServerMails(unit, mailBox, response))
                {
                    await DBHelper.SaveComponent(zone, unit.Id, mailBox);
                }

                roleInfo.ServerMailIdCur = mailBox.ServerMailIdCur;
                return ErrorCode.ERR_Success;
            }
        }

        public static bool CheckSendMail(int MailType, string Title, long rechargeNum, RoleInfoComponentServer roleInfoComponentServer)
        {
            if (roleInfoComponentServer == null)
            {
                return false;
            }

            switch (MailType)
            {
                case 2: // 充值>=6元 10011003
                    if (!long.TryParse(Title, out long minRecharge) || minRecharge < 0 || rechargeNum < minRecharge)
                    {
                        return false;
                    }
                    break;
                case 3: //20级以上 补
                    if (!int.TryParse(Title, out int minLevel) || minLevel < 0 || roleInfoComponentServer.RoleInfo.Lv < minLevel)
                    {
                        return false;
                    }
                    break;
                case 5:
                    // 充值>=6<30元 10011003
                    //充值额度某个区间段
                    string[] needrecharge = Title.Split('_');
                    if (needrecharge.Length != 2
                        || !long.TryParse(needrecharge[0], out long min_value) || min_value < 0
                        || !long.TryParse(needrecharge[1], out long max_value) || max_value <= min_value
                        || rechargeNum < min_value
                        || rechargeNum >= max_value)
                    {
                        return false;
                    }
                    break;
                case 6:
                    break;
                default:
                    break;
            }
            //Log.Console($"CheckSendMail.true : {MailType} {Title}");
            return true;
        }

        /// <summary>按快照顺序投递，筛选使用当前角色数据；过期清理、邮件内容和处理进度由调用方一次保存。</summary>
        public static bool ApplyServerMails(Unit unit, DBMailInfo mailBox, Mail2G_EnterMail response)
        {
            RoleInfoComponentServer role = unit.GetComponent<RoleInfoComponentServer>();
            long rechargeNum = unit.GetComponent<RechargeComponentServer>().GetTotalRechargeNum();
            bool changed = RemoveExpiredMails(mailBox.MailInfoList, TimeHelper.ServerNow());
            foreach (ServerMailItem item in response.ServerMailItems)
            {
                if (item.ServerMailIId <= mailBox.ServerMailIdCur || role.RoleInfo.RobotId > 0
                    || string.IsNullOrEmpty(item.ParasmNew)
                    || !CheckSendMail(item.MailType, item.ParasmNew, rechargeNum, role))
                {
                    continue;
                }

                MailInfo mailInfo = new MailInfo
                {
                    ConfigId = 0,
                    MailId = IdGenerater.Instance.GenerateId(),
                    SendTime = TimeHelper.ServerNow(),
                };
                mailInfo.ParamList.Add("奖励");
                mailInfo.ParamList.Add("全服补偿邮件");
                foreach (BagInfo reward in item.ItemList)
                {
                    mailInfo.ItemList.Add(new BagInfo
                    {
                        ItemType = reward.ItemType,
                        ItemID = reward.ItemID,
                        ItemNum = reward.ItemNum,
                        ItemFlags = reward.ItemFlags,
                        GetWay = reward.GetWay,
                    });
                }
                foreach (IntLongPair resource in item.ResourceList)
                {
                    mailInfo.ResourceList.Add(new IntLongPair { KeyId = resource.KeyId, Value = resource.Value });
                }

                TrimForNewMail(mailBox.MailInfoList, mailInfo);
                mailBox.MailInfoList.Add(mailInfo);
                changed = true;
            }

            int currentMailId = Math.Max(mailBox.ServerMailIdCur, Math.Max(role.RoleInfo.ServerMailIdCur, response.ServerMailIdMax));
            changed |= mailBox.ServerMailIdCur != currentMailId;
            mailBox.ServerMailIdCur = currentMailId;
            return changed;
        }

        /// <summary>按收件人串行写入。允许超限时仍清理过期邮件，保留其余邮件。</summary>
        public static async ETTask<int> SendUserMail(int zone, long userID, MailInfo mailInfo, bool allowOverLimit = false)
        {
            using CoroutineLock mailLock = await CoroutineLockComponent.Instance.Wait(CoroutineLockType.Received, userID);
            DBMailInfo mailBox = await DBHelper.GetComponent<DBMailInfo>(zone, userID);
            if (mailBox == null)
            {
                return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Login_Unregister);
            }

            List<MailInfo> mails = mailBox.MailInfoList;
            if (allowOverLimit && mailInfo.MailId > 0 && FindMail(mails, mailInfo.MailId) != null)
            {
                return ErrorCode.ERR_Success;
            }

            mailInfo.BelongId = mailInfo.GetBelongId();
            if (mailInfo.SendTime <= 0)
            {
                mailInfo.SendTime = TimeHelper.ServerNow();
            }

            TrimForNewMail(mails, mailInfo, allowOverLimit);
            mails.Add(mailInfo);
            await DBHelper.SaveComponent(zone, userID, mailBox);
            return ErrorCode.ERR_Success;
        }

        /// <summary>
        /// 删掉已过期邮件。ValidTime 小于等于 0 视为永久；小于 1000000 是剩余天数，没有发送时间无法换算，不删。
        /// </summary>
        public static bool RemoveExpiredMails(List<MailInfo> mailList, long now)
        {
            if (mailList == null || mailList.Count == 0)
            {
                return false;
            }

            bool changed = false;
            for (int i = mailList.Count - 1; i >= 0; i--)
            {
                if (IsMailExpired(mailList[i], now))
                {
                    mailList.RemoveAt(i);
                    changed = true;
                }
            }

            return changed;
        }

        public static MailInfo FindMail(List<MailInfo> mailList, long mailId)
        {
            if (mailList == null)
            {
                return null;
            }

            for (int i = 0; i < mailList.Count; i++)
            {
                MailInfo mailInfo = mailList[i];
                if (mailInfo != null && mailInfo.MailId == mailId)
                {
                    return mailInfo;
                }
            }

            return null;
        }

        /// <summary>金币或道具附件尚未领取。</summary>
        public static bool HasUnclaimedReward(MailInfo mailInfo)
        {
            return mailInfo != null && mailInfo.HasUnclaimedReward();
        }

        /// <summary>邮件所属 BelongId。空邮件返回 0。</summary>
        public static int GetBelongId(MailInfo mailInfo)
        {
            return mailInfo == null ? 0 : mailInfo.BelongId;
        }

        /// <summary>先验证独立资源数量、各资源总额和原附件容量，再沿用原附件发放并增加额外资源，最后标记整封邮件已领取。</summary>
        public static int GrantMailReward(BagComponentServer bag, MailInfo mailInfo)
        {
            if (bag == null || !HasUnclaimedReward(mailInfo))
            {
                return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Invalid_Data);
            }

            RoleInfoComponentServer role = bag.GetParent<Unit>().GetComponent<RoleInfoComponentServer>();
            Dictionary<int, long> resourceAmounts = new Dictionary<int, long>();
            foreach (IntLongPair resource in mailInfo.ResourceList)
            {
                if (resource == null || resource.Value <= 0)
                {
                    return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Invalid_Data);
                }

                int dataType = ItemNewHelper.GetItemToUserDataType(ItemBigType.Type_Item, resource.KeyId);
                if (!RoleCurrencyHelper.IsExtraCurrency(dataType, resource.KeyId))
                {
                    return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Invalid_Data);
                }

                resourceAmounts.TryGetValue(resource.KeyId, out long amount);
                if (resource.Value > long.MaxValue - amount)
                {
                    return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Invalid_Data);
                }
                resourceAmounts[resource.KeyId] = amount + resource.Value;
            }

            List<BagInfo> mailItems = mailInfo.ItemList;
            Dictionary<int, int> needByLoc = new Dictionary<int, int>();
            foreach (BagInfo item in mailItems)
            {
                if (item == null)
                {
                    continue;
                }

                int dataType = ItemNewHelper.GetItemToUserDataType(item.ItemType, item.ItemID);
                if (RoleCurrencyHelper.IsExtraCurrency(dataType, item.ItemID))
                {
                    // 原有资源附件仍走原发放入口，但溢出预检要与新列表合并计算。
                    resourceAmounts.TryGetValue(item.ItemID, out long amount);
                    if (item.ItemNum <= 0 || item.ItemNum > long.MaxValue - amount)
                    {
                        return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Invalid_Data);
                    }
                    resourceAmounts[item.ItemID] = amount + item.ItemNum;
                    continue;
                }

                if (dataType != UserDataType.None)
                {
                    continue;
                }

                ItemLocType toLoc = ItemNewHelper.GetToItemLocType(item.ItemType, item.ItemID);
                if (!ItemNewHelper.IsValideBagLoc((int)toLoc))
                {
                    return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Invalid_Data);
                }
                List<BagInfo> locList = bag.GetItemByLoc(toLoc);
                int pileSum = ItemNewHelper.GetNewItemPileSum(item);
                int need = ItemNewHelper.CalcNeedNewCells(locList, item.ItemType, item.ItemID, item.ItemNum, pileSum, item.ItemFlags, item.MakePlayer, item.MakeTime);
                int locKey = (int)toLoc;
                if (needByLoc.TryGetValue(locKey, out int exist))
                {
                    if (need > int.MaxValue - exist)
                    {
                        return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Bag_Full);
                    }
                    needByLoc[locKey] = exist + need;
                    continue;
                }
                needByLoc[locKey] = need;
            }

            foreach (KeyValuePair<int, long> resource in resourceAmounts)
            {
                if (resource.Value > long.MaxValue - RoleCurrencyHelper.Get(role.RoleInfo, resource.Key))
                {
                    return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Invalid_Data);
                }
            }

            foreach (KeyValuePair<int, int> kv in needByLoc)
            {
                if (bag.GetBagLeftCell(kv.Key) < kv.Value)
                {
                    return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Bag_Full);
                }
            }

            long receiveMailTime = TimeHelper.ServerNow();
            for (int i = mailItems.Count - 1; i >= 0; i--)
            {
                BagInfo item = mailItems[i];
                if (item == null)
                {
                    continue;
                }

                string getWay = string.IsNullOrEmpty(item.GetWay)
                        ? $"{ItemGetWay.ReceieMail}_{receiveMailTime}"
                        : item.GetWay;
                // 求购成交只有一个附件，入包失败时保留领取资格。多附件不能在部分发放后整封重试。
                bool added = bag.OnAddItemData(item, getWay);
                if (!added && mailItems.Count == 1)
                {
                    return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
                }
            }

            foreach (IntLongPair resource in mailInfo.ResourceList)
            {
                role.UpdateRoleData(UserDataType.ItemResource, resource.Value.ToString(), true, ItemGetWay.ReceieMail, itemId: resource.KeyId);
            }

            mailInfo.RewardReceived = true;
            return ErrorCode.ERR_Success;
        }

        /// <summary>先删过期邮件。普通邮件只淘汰同页签最老的无奖励或已领取邮件。</summary>
        public static void TrimForNewMail(List<MailInfo> mailList, MailInfo newMail, bool allowOverLimit = false)
        {
            if (mailList == null)
            {
                return;
            }

            RemoveExpiredMails(mailList, TimeHelper.ServerNow());
            if (allowOverLimit)
            {
                return;
            }

            int belongId = GetBelongId(newMail);
            int count = CountTab(mailList, belongId);
            int maxNum = LDGlobalValueCategory.Instance.MailMaxNum;
            for (int i = 0; i < mailList.Count && count >= maxNum;)
            {
                MailInfo mail = mailList[i];
                if (GetBelongId(mail) != belongId || HasUnclaimedReward(mail))
                {
                    i++;
                    continue;
                }

                mailList.RemoveAt(i);
                count--;
            }
        }

        public static bool IsMailExpired(MailInfo mailInfo, long now)
        {
            if (mailInfo == null)
            {
                return true;
            }

            long validTime = mailInfo.ValidTime;
            if (validTime <= 0 || validTime < 1000000)
            {
                return false;
            }

            long expireTime = validTime > 1000000000000L ? validTime : validTime * 1000;
            return now >= expireTime;
        }

        private static int CountTab(List<MailInfo> mailList, int belongId)
        {
            int count = 0;
            for (int i = 0; i < mailList.Count; i++)
            {
                if (GetBelongId(mailList[i]) == belongId)
                {
                    count++;
                }
            }

            return count;
        }
    }
}
