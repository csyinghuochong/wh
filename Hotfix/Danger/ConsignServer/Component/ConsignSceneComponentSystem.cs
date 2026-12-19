using System;
using System.Collections.Generic;

namespace ET
{

    [Timer(TimerType.ConsignSceneTimer)]
    public class PaiMaiTimer : ATimer<ConsignSceneComponent>
    {
        public override void Run(ConsignSceneComponent self)
        {
            try
            {
                self.SaveDB().Coroutine();
            }
            catch (Exception e)
            {
                Log.Error($"move timer error: {self.Id}\n{e}");
            }
        }
    }


    public class ConsignSceneComponentAwake : AwakeSystem<ConsignSceneComponent>
    {
        public override void Awake(ConsignSceneComponent self)
        {
            self.InitDBData().Coroutine();
        }
    }

    [ObjectSystem]
    public class ConsignSceneComponentDestroy : DestroySystem<ConsignSceneComponent>
    {

        public override void Destroy(ConsignSceneComponent self)
        {
            TimerComponent.Instance.Remove(ref self.Timer);
        }
    }


    public static class ConsignSceneComponentSystem
    {
        public static DBConsignInfo GetPaiMaiDBByBelongId(this ConsignSceneComponent self, int belongId)
        {
            self.ShangJiaByBelongId.TryGetValue(belongId, out DBConsignInfo db);
            return db;
        }

        public static DBConsignInfo GetOrCreatePaiMaiDBByBelongId(this ConsignSceneComponent self, int belongId)
        {
            DBConsignInfo db = self.GetPaiMaiDBByBelongId(belongId);
            if (db != null)
            {
                return db;
            }

            db = new DBConsignInfo { Id = belongId };
            self.ShangJiaByBelongId[belongId] = db;
            return db;
        }

        /// <summary>汇总玩家在所有上架分类中的寄售物</summary>
        public static List<ConsignItemInfo> GetUserShangJiaItems(this ConsignSceneComponent self, long userId)
        {
            List<ConsignItemInfo> result = new List<ConsignItemInfo>();
            foreach (DBConsignInfo db in self.ShangJiaByBelongId.Values)
            {
                foreach (ConsignItemInfo item in db.PaiMaiItemInfos)
                {
                    if (item.UserId != userId || ConsignHelper.IsConsignExpired(item))
                    {
                        continue;
                    }

                    result.Add(item);
                }
            }

            return result;
        }

        public static List<ConsignItemInfo> GetPublicShangJiaItems(this ConsignSceneComponent self, List<ConsignItemInfo> source)
        {
            List<ConsignItemInfo> result = new List<ConsignItemInfo>();
            if (source == null)
            {
                return result;
            }

            for (int i = 0; i < source.Count; i++)
            {
                ConsignItemInfo item = source[i];
                if (item == null || ConsignHelper.IsDesignatedShangJia(item) || ConsignHelper.IsConsignExpired(item))
                {
                    continue;
                }

                result.Add(item);
            }

            return result;
        }

        public static List<ConsignItemInfo> GetTargetShangJiaItems(this ConsignSceneComponent self, long userId)
        {
            List<ConsignItemInfo> result = new List<ConsignItemInfo>();
            if (userId <= 0)
            {
                return result;
            }

            foreach (DBConsignInfo db in self.ShangJiaByBelongId.Values)
            {
                foreach (ConsignItemInfo item in db.PaiMaiItemInfos)
                {
                    if (item.TargetUserId == userId && !ConsignHelper.IsConsignExpired(item))
                    {
                        result.Add(item);
                    }
                }
            }

            return result;
        }

        /// <summary>公开货插到指定货前面，指定货追加到桶尾，保证 [公开...][指定...] 分段。</summary>
        public static void InsertShangJiaItem(this ConsignSceneComponent self, DBConsignInfo db, ConsignItemInfo item)
        {
            List<ConsignItemInfo> items = db.PaiMaiItemInfos;
            int index = ConsignHelper.IsDesignatedShangJia(item) ? -1 : items.FindIndex(ConsignHelper.IsDesignatedShangJia);
            items.Insert(index < 0 ? items.Count : index, item);
        }

        /// <summary>加载时仅修正混排的货架，保持公开商品和指定商品各自的上架顺序。</summary>
        private static void CompactShangJiaOrder(List<ConsignItemInfo> items)
        {
            int first = items.FindIndex(ConsignHelper.IsDesignatedShangJia);
            if (first < 0 || items.FindIndex(first, item => !ConsignHelper.IsDesignatedShangJia(item)) < 0)
            {
                return;
            }

            List<ConsignItemInfo> designated = items.FindAll(ConsignHelper.IsDesignatedShangJia);
            items.RemoveAll(ConsignHelper.IsDesignatedShangJia);
            items.AddRange(designated);
        }

        public static void FillListPage(this ConsignSceneComponent self, List<ConsignItemInfo> paimaiListShow, int page, Consign2C_ListResponse response)
        {
            if (paimaiListShow == null)
            {
                paimaiListShow = new List<ConsignItemInfo>();
            }

            int pageSize = ConsignHelper.ListPageSize;
            if (page <= 0)
            {
                page = 1;
            }

            int total = paimaiListShow.Count;
            int totalPage = (total + pageSize - 1) / pageSize;
            if (totalPage <= 0)
            {
                totalPage = 1;
            }

            response.TotalPage = totalPage;
            int start = (page - 1) * pageSize;
            if (total == 0 || start >= total)
            {
                response.ConsignItemInfo = new List<ConsignItemInfo>();
                response.NextPage = 0;
                response.Message = "1";
                if (total > 0)
                {
                    response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
                }

                return;
            }

            int count = Math.Min(pageSize, total - start);
            response.ConsignItemInfo = paimaiListShow.GetRange(start, count);
            bool lastPage = start + count >= total;
            response.Message = lastPage ? "1" : "0";
            response.NextPage = lastPage ? 0 : page + 1;
        }

        public static ConsignItemInfo FindShangJiaItem(this ConsignSceneComponent self, int belongId, long consignItemInfoId, out List<ConsignItemInfo> belongList)
        {
            belongList = null;
            if (belongId > 0)
            {
                DBConsignInfo db = self.GetPaiMaiDBByBelongId(belongId);
                belongList = db?.PaiMaiItemInfos;
                return self.FindShangJiaItemInList(belongList, consignItemInfoId);
            }

            foreach (DBConsignInfo db in self.ShangJiaByBelongId.Values)
            {
                ConsignItemInfo item = self.FindShangJiaItemInList(db.PaiMaiItemInfos, consignItemInfoId);
                if (item != null)
                {
                    belongList = db.PaiMaiItemInfos;
                    return item;
                }
            }

            return null;
        }

        public static ConsignItemInfo FindShangJiaItemInList(this ConsignSceneComponent self, List<ConsignItemInfo> list, long consignItemInfoId)
        {
            if (list == null)
            {
                return null;
            }

            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].Id == consignItemInfoId)
                {
                    return list[i];
                }
            }

            return null;
        }

        public static async ETTask InitPaiMaiShangJia(this ConsignSceneComponent self, int belongId)
        {
            List<DBConsignInfo> rows = await Game.Scene.GetComponent<DBComponent>().Query<DBConsignInfo>(self.DomainZone(), d => d.Id == belongId);
            if (rows == null || rows.Count == 0)
            {
                await self.SavePaiMaiData(self.GetOrCreatePaiMaiDBByBelongId(belongId));
                return;
            }

            DBConsignInfo db = rows[0];
            db.PaiMaiItemInfos ??= new List<ConsignItemInfo>();
            CompactShangJiaOrder(db.PaiMaiItemInfos);
            self.ShangJiaByBelongId[belongId] = db;
        }

        public static async ETTask InitDBData(this ConsignSceneComponent self)
        {
            int[] belongIds = ConsignHelper.GetShangJiaBelongIds();
            for (int i = 0; i < belongIds.Length; i++)
            {
                await self.InitPaiMaiShangJia(belongIds[i]);
            }

            await self.CheckAllOverTime();

            await self.InitWantBuyData();
            await ConsignRecordHelper.InitIndexes(self);

            self.Initialized = true;

            self.Timer = TimerComponent.Instance.NewRepeatedTimer(TimeHelper.Minute * 30 + RandomHelper.RandomNumber(1000, 10000), TimerType.ConsignSceneTimer, self);
        }

        //零点刷新
        public static void OnDailyReset(this ConsignSceneComponent self)
        {
        }

        /// <summary>删角或回档时按角色清理货架、求购和收藏。</summary>
        public static async ETTask OnDeleteRole(this ConsignSceneComponent self, int deleteType, long userId)
        {
            if (userId <= 0)
            {
                return;
            }

            using CoroutineLock consignLock = await CoroutineLockComponent.Instance.Wait(CoroutineLockType.Consign, self.InstanceId);
            foreach (DBConsignInfo db in self.ShangJiaByBelongId.Values)
            {
                db.PaiMaiItemInfos.RemoveAll(item => item.UserId == userId);
                await self.SavePaiMaiData(db);
            }

            await self.OnDeleteRoleWantBuy(userId);
            await self.OnDeleteRoleCollect(userId);
        }

        /// <summary>逐个保存上架和求购分类；定时存档分批等待，停服传 false 跳过人为间隔，仍等待每次数据库写入完成。</summary>
        public static async ETTask SaveDB(this ConsignSceneComponent self, bool waitBetweenSaves = true)
        {
            foreach (DBConsignInfo db in new List<DBConsignInfo>(self.ShangJiaByBelongId.Values))
            {
                await self.CheckOverTime(db, saveAlways: true);
                if (waitBetweenSaves)
                {
                    await TimerComponent.Instance.WaitAsync(RandomHelper.RandomNumber(1000, 5000));
                }
            }

            foreach (DBConsignWantBuy db in new List<DBConsignWantBuy>(self.WantBuyByItemKey.Values))
            {
                await self.CheckWantBuyOverTime(db, saveAlways: true);
                if (waitBetweenSaves)
                {
                    await TimerComponent.Instance.WaitAsync(RandomHelper.RandomNumber(1000, 3000));
                }
            }
        }

        public static async ETTask SavePaiMaiData(this ConsignSceneComponent self, DBConsignInfo dBPaiMainInfo)
        {
            await Game.Scene.GetComponent<DBComponent>().Save<DBConsignInfo>(self.DomainZone(), dBPaiMainInfo);
        }

        public static async ETTask CheckAllOverTime(this ConsignSceneComponent self)
        {
            foreach (DBConsignInfo db in new List<DBConsignInfo>(self.ShangJiaByBelongId.Values))
            {
                await self.CheckOverTime(db);
            }
        }

        /// <summary>启动、列表刷新和定时保存共用交易锁。邮件写入成功才移除货架记录，失败留待下次重试。</summary>
        public static async ETTask CheckOverTime(this ConsignSceneComponent self, DBConsignInfo db, bool saveAlways = false)
        {
            using CoroutineLock consignLock = await CoroutineLockComponent.Instance.Wait(CoroutineLockType.Consign, self.InstanceId);
            int before = db.PaiMaiItemInfos.Count;
            for (int i = db.PaiMaiItemInfos.Count - 1; i >= 0; i--)
            {
                ConsignItemInfo item = db.PaiMaiItemInfos[i];
                if (!ConsignHelper.IsConsignExpired(item))
                {
                    continue;
                }

                if (await TryDeliverReturn(item.Id, MailHelp.SendExpiredConsignMail(item)))
                {
                    db.PaiMaiItemInfos.RemoveAt(i);
                }
            }

            if (saveAlways || db.PaiMaiItemInfos.Count != before)
            {
                await self.SavePaiMaiData(db);
            }
        }

        /// <summary>单笔退回失败只保留该订单，继续处理同分类的其他订单。</summary>
        private static async ETTask<bool> TryDeliverReturn(long orderId, ETTask<int> delivery)
        {
            try
            {
                int error = await delivery;
                if (error == ErrorCode.ERR_Success)
                {
                    return true;
                }

                Log.Warning($"交易行退回失败 orderId={orderId} error={error}");
            }
            catch (Exception e)
            {
                Log.Error(e);
            }

            return false;
        }

        public static DBConsignWantBuy GetWantBuyDB(this ConsignSceneComponent self, int itemType, int itemId)
        {
            self.WantBuyByItemKey.TryGetValue(ConsignHelper.GetWantBuyKey(itemType, itemId), out DBConsignWantBuy db);
            return db;
        }

        public static DBConsignWantBuy GetOrCreateWantBuyDB(this ConsignSceneComponent self, int itemType, int itemId)
        {
            long dbId = ConsignHelper.GetWantBuyKey(itemType, itemId);
            if (self.WantBuyByItemKey.TryGetValue(dbId, out DBConsignWantBuy db))
            {
                return db;
            }

            db = new DBConsignWantBuy { Id = dbId };
            self.WantBuyByItemKey[dbId] = db;
            return db;
        }

        public static async ETTask InitWantBuyData(this ConsignSceneComponent self)
        {
            List<DBConsignWantBuy> list = await Game.Scene.GetComponent<DBComponent>().Query<DBConsignWantBuy>(self.DomainZone(), d => d.Id > 0);
            if (list == null)
            {
                return;
            }

            foreach (DBConsignWantBuy db in list)
            {
                if (db == null)
                {
                    continue;
                }

                db.WantBuyInfos ??= new List<ConsignWantBuyInfo>();
                self.WantBuyByItemKey[db.Id] = db;
                await self.CheckWantBuyOverTime(db);
            }
        }

        /// <summary>在求购分桶锁内按剩余数量退款。用求购 ID 防止重复投递，成功后再移除并保存。</summary>
        public static async ETTask CheckWantBuyOverTime(this ConsignSceneComponent self, DBConsignWantBuy db, bool saveAlways = false)
        {
            using CoroutineLock wantBuyLock = await CoroutineLockComponent.Instance.Wait(CoroutineLockType.WantBuy, db.Id);
            long now = TimeHelper.ServerNow();
            int before = db.WantBuyInfos.Count;
            for (int i = db.WantBuyInfos.Count - 1; i >= 0; i--)
            {
                ConsignWantBuyInfo info = db.WantBuyInfos[i];
                if (info.Time > now)
                {
                    continue;
                }

                if (await TryDeliverReturn(info.Id, MailHelp.SendWantBuyRefundMail(info)))
                {
                    db.WantBuyInfos.RemoveAt(i);
                }
            }

            if (saveAlways || db.WantBuyInfos.Count != before)
            {
                await Game.Scene.GetComponent<DBComponent>().Save<DBConsignWantBuy>(self.DomainZone(), db);
            }
        }

        public static List<ConsignWantBuyInfo> GetWantBuyList(this ConsignSceneComponent self, int itemType, int itemId)
        {
            DBConsignWantBuy db = self.GetWantBuyDB(itemType, itemId);
            if (db == null)
            {
                return new List<ConsignWantBuyInfo>();
            }

            long now = TimeHelper.ServerNow();
            return db.WantBuyInfos.FindAll(info => info.Time > now);
        }

        public static List<ConsignWantBuyInfo> GetWantBuyList(this ConsignSceneComponent self, long userId)
        {
            List<ConsignWantBuyInfo> result = new List<ConsignWantBuyInfo>();
            if (userId <= 0)
            {
                return result;
            }

            long now = TimeHelper.ServerNow();
            foreach (DBConsignWantBuy db in self.WantBuyByItemKey.Values)
            {
                foreach (ConsignWantBuyInfo info in db.WantBuyInfos)
                {
                    if (info == null || info.UserId != userId || info.Time <= now)
                    {
                        continue;
                    }

                    result.Add(info);
                }
            }

            return result;
        }

        public static List<ConsignItemInfo> GetShangJiaItemsByItem(this ConsignSceneComponent self, int itemType, int itemId)
        {
            List<ConsignItemInfo> result = new List<ConsignItemInfo>();
            foreach (DBConsignInfo db in self.ShangJiaByBelongId.Values)
            {
                foreach (ConsignItemInfo item in db.PaiMaiItemInfos)
                {
                    BagInfo bag = item.BagInfo;
                    if (bag == null || bag.ItemID != itemId || (itemType > 0 && bag.ItemType != itemType)
                        || ConsignHelper.IsConsignExpired(item))
                    {
                        continue;
                    }

                    result.Add(item);
                }
            }

            return result;
        }

        public static ConsignWantBuyInfo FindWantBuy(this ConsignSceneComponent self, long wantBuyId)
        {
            if (wantBuyId <= 0)
            {
                return null;
            }

            foreach (DBConsignWantBuy db in self.WantBuyByItemKey.Values)
            {
                for (int i = 0; i < db.WantBuyInfos.Count; i++)
                {
                    if (db.WantBuyInfos[i].Id == wantBuyId)
                    {
                        return db.WantBuyInfos[i];
                    }
                }
            }

            return null;
        }

        private static async ETTask OnDeleteRoleWantBuy(this ConsignSceneComponent self, long userId)
        {
            foreach (DBConsignWantBuy db in new List<DBConsignWantBuy>(self.WantBuyByItemKey.Values))
            {
                using CoroutineLock wantBuyLock = await CoroutineLockComponent.Instance.Wait(CoroutineLockType.WantBuy, db.Id);
                for (int i = db.WantBuyInfos.Count - 1; i >= 0; i--)
                {
                    ConsignWantBuyInfo info = db.WantBuyInfos[i];
                    if (info.UserId != userId)
                    {
                        continue;
                    }

                    db.WantBuyInfos.RemoveAt(i);
                    MailHelp.SendWantBuyRefundMail(info).Coroutine();
                }
            }
        }

        public static ConsignWantBuyInfo CancelWantBuy(this ConsignSceneComponent self, int itemType, int itemId, long wantBuyId, long userId)
        {
            DBConsignWantBuy db = self.GetWantBuyDB(itemType, itemId);
            if (db == null)
            {
                return null;
            }

            for (int i = 0; i < db.WantBuyInfos.Count; i++)
            {
                ConsignWantBuyInfo info = db.WantBuyInfos[i];
                if (info.Id != wantBuyId)
                {
                    continue;
                }

                if (info.UserId != userId || info.Time <= TimeHelper.ServerNow())
                {
                    return null;
                }

                db.WantBuyInfos.RemoveAt(i);
                return info;
            }

            return null;
        }

        public static async ETTask SaveCollectData(this ConsignSceneComponent self, DBConsignCollect db)
        {
            if (db == null)
            {
                return;
            }

            await Game.Scene.GetComponent<DBComponent>().Save<DBConsignCollect>(self.DomainZone(), db);
        }

        public static async ETTask<DBConsignCollect> QueryCollectDB(this ConsignSceneComponent self, long userId)
        {
            if (userId <= 0)
            {
                return null;
            }

            List<DBConsignCollect> list = await Game.Scene.GetComponent<DBComponent>()
                    .Query<DBConsignCollect>(self.DomainZone(), d => d.Id == userId);
            if (list == null || list.Count == 0)
            {
                return null;
            }

            return list[0];
        }

        public static async ETTask<int> AddCollect(this ConsignSceneComponent self, long userId, long consignItemInfoId)
        {
            using (await CoroutineLockComponent.Instance.Wait(CoroutineLockType.Collect, userId))
            {
                DBConsignCollect db = await self.QueryCollectDB(userId);
                if (db == null)
                {
                    db = new DBConsignCollect();
                    db.Id = userId;
                }

                if (db.CollectIds == null)
                {
                    db.CollectIds = new List<long>();
                }

                if (db.CollectIds.Contains(consignItemInfoId))
                {
                    return ErrorCode.ERR_Success;
                }

                if (db.CollectIds.Count >= ConsignHelper.CollectMax)
                {
                    return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
                }

                db.CollectIds.Add(consignItemInfoId);
                await self.SaveCollectData(db);
                return ErrorCode.ERR_Success;
            }
        }

        public static async ETTask RemoveCollect(this ConsignSceneComponent self, long userId, long consignItemInfoId)
        {
            using (await CoroutineLockComponent.Instance.Wait(CoroutineLockType.Collect, userId))
            {
                DBConsignCollect db = await self.QueryCollectDB(userId);
                if (db?.CollectIds == null)
                {
                    return;
                }

                if (!db.CollectIds.Remove(consignItemInfoId))
                {
                    return;
                }

                await self.SaveCollectData(db);
            }
        }

        public static async ETTask<List<ConsignItemInfo>> GetCollectList(this ConsignSceneComponent self, long userId)
        {
            using (await CoroutineLockComponent.Instance.Wait(CoroutineLockType.Collect, userId))
            {
                List<ConsignItemInfo> result = new List<ConsignItemInfo>();
                DBConsignCollect db = await self.QueryCollectDB(userId);
                if (db?.CollectIds == null)
                {
                    return result;
                }

                bool pruned = false;
                for (int i = db.CollectIds.Count - 1; i >= 0; i--)
                {
                    long consignItemInfoId = db.CollectIds[i];
                    ConsignItemInfo item = self.FindShangJiaItem(0, consignItemInfoId, out _);
                    if (item == null || ConsignHelper.IsConsignExpired(item))
                    {
                        db.CollectIds.RemoveAt(i);
                        pruned = true;
                        continue;
                    }

                    result.Add(item);
                }

                result.Reverse();
                if (pruned)
                {
                    await self.SaveCollectData(db);
                }

                return result;
            }
        }

        public static async ETTask OnDeleteRoleCollect(this ConsignSceneComponent self, long userId)
        {
            using (await CoroutineLockComponent.Instance.Wait(CoroutineLockType.Collect, userId))
            {
                DBConsignCollect db = await self.QueryCollectDB(userId);
                if (db?.CollectIds == null)
                {
                    return;
                }

                db.CollectIds.Clear();
                await self.SaveCollectData(db);
            }
        }

    }
}
