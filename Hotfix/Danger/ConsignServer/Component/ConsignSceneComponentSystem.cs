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


        public static void UpdatePaiMaiDBByBelongId(this ConsignSceneComponent self, int belongId, DBConsignInfo dBPaiMainInfo_Type)
        {
            if (dBPaiMainInfo_Type == null)
            {
                Log.Error($"UpdatePaiMaiDBByBelongId null: {belongId}");
                return;
            }

            self.ShangJiaByBelongId[belongId] = dBPaiMainInfo_Type;
        }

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

            db = new DBConsignInfo();
            db.Id = belongId;
            self.UpdatePaiMaiDBByBelongId(belongId, db);
            return db;
        }

        /// <summary>汇总玩家在所有上架分类中的寄售物</summary>
        public static List<ConsignItemInfo> GetUserShangJiaItems(this ConsignSceneComponent self, long userId)
        {
            List<ConsignItemInfo> result = new List<ConsignItemInfo>();
            foreach (DBConsignInfo db in self.ShangJiaByBelongId.Values)
            {
                if (db?.PaiMaiItemInfos == null)
                {
                    continue;
                }

                foreach (ConsignItemInfo item in db.PaiMaiItemInfos)
                {
                    if (item.UserId != userId)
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
                if (item == null || ConsignHelper.IsDesignatedShangJia(item))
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
                AddTargetShangJiaItems(result, db?.PaiMaiItemInfos, userId);
            }

            return result;
        }

        private static void AddTargetShangJiaItems(List<ConsignItemInfo> result, List<ConsignItemInfo> source, long userId)
        {
            if (source == null)
            {
                return;
            }

            for (int i = 0; i < source.Count; i++)
            {
                ConsignItemInfo item = source[i];
                if (item == null || item.TargetUserId != userId)
                {
                    continue;
                }

                result.Add(item);
            }
        }

        /// <summary>公开货插到指定货前面，指定货追加到桶尾，保证 [公开...][指定...] 分段。</summary>
        public static void InsertShangJiaItem(this ConsignSceneComponent self, DBConsignInfo db, ConsignItemInfo item)
        {
            if (db.PaiMaiItemInfos == null)
            {
                db.PaiMaiItemInfos = new List<ConsignItemInfo>();
            }

            if (ConsignHelper.IsDesignatedShangJia(item))
            {
                db.PaiMaiItemInfos.Add(item);
                return;
            }

            for (int i = 0; i < db.PaiMaiItemInfos.Count; i++)
            {
                if (ConsignHelper.IsDesignatedShangJia(db.PaiMaiItemInfos[i]))
                {
                    db.PaiMaiItemInfos.Insert(i, item);
                    return;
                }
            }

            db.PaiMaiItemInfos.Add(item);
        }

        public static void CompactShangJiaOrder(this ConsignSceneComponent self, DBConsignInfo db)
        {
            if (db?.PaiMaiItemInfos == null || db.PaiMaiItemInfos.Count <= 1)
            {
                return;
            }

            List<ConsignItemInfo> publics = null;
            List<ConsignItemInfo> designated = null;
            bool mixed = false;
            for (int i = 0; i < db.PaiMaiItemInfos.Count; i++)
            {
                ConsignItemInfo item = db.PaiMaiItemInfos[i];
                if (ConsignHelper.IsDesignatedShangJia(item))
                {
                    if (designated == null)
                    {
                        designated = new List<ConsignItemInfo>();
                    }

                    designated.Add(item);
                    continue;
                }

                if (designated != null)
                {
                    mixed = true;
                }

                if (publics == null)
                {
                    publics = new List<ConsignItemInfo>();
                }

                publics.Add(item);
            }

            if (!mixed || designated == null)
            {
                return;
            }

            db.PaiMaiItemInfos.Clear();
            if (publics != null)
            {
                db.PaiMaiItemInfos.AddRange(publics);
            }

            db.PaiMaiItemInfos.AddRange(designated);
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

        public static ConsignItemInfo RemoveShangJiaItem(this ConsignSceneComponent self, int belongId, long consignItemInfoId)
        {
            if (belongId > 0)
            {
                DBConsignInfo db = self.GetPaiMaiDBByBelongId(belongId);
                return self.RemoveShangJiaItemInDb(db, consignItemInfoId);
            }

            foreach (DBConsignInfo db in self.ShangJiaByBelongId.Values)
            {
                ConsignItemInfo removed = self.RemoveShangJiaItemInDb(db, consignItemInfoId);
                if (removed != null)
                {
                    return removed;
                }
            }

            return null;
        }

        public static ConsignItemInfo RemoveShangJiaItemInDb(this ConsignSceneComponent self, DBConsignInfo db, long consignItemInfoId)
        {
            if (db?.PaiMaiItemInfos == null)
            {
                return null;
            }

            for (int i = db.PaiMaiItemInfos.Count - 1; i >= 0; i--)
            {
                if (db.PaiMaiItemInfos[i].Id == consignItemInfoId)
                {
                    ConsignItemInfo item = db.PaiMaiItemInfos[i];
                    db.PaiMaiItemInfos.RemoveAt(i);
                    return item;
                }
            }

            return null;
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
                ConsignItemInfo item = self.FindShangJiaItemInList(db?.PaiMaiItemInfos, consignItemInfoId);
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
            long unitid = belongId;
            List<DBConsignInfo> paimaiList = await Game.Scene.GetComponent<DBComponent>().Query<DBConsignInfo>(self.DomainZone(), d => d.Id == unitid);
            if (paimaiList == null || paimaiList.Count == 0)
            {
                DBConsignInfo dBPaiMainInfo = new DBConsignInfo();
                dBPaiMainInfo.Id = unitid;
                self.UpdatePaiMaiDBByBelongId(belongId, dBPaiMainInfo);
                await Game.Scene.GetComponent<DBComponent>().Save<DBConsignInfo>(self.DomainZone(), dBPaiMainInfo);
            }
            else
            {
                self.UpdatePaiMaiDBByBelongId(belongId, paimaiList[0]);
                self.CompactShangJiaOrder(paimaiList[0]);
            }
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


        /// <summary>
        /// 
        /// </summary>
        /// <param name="self"></param>
        /// <param name="deleteType">0删角 1回档</param>
        /// <param name="userId"></param>
        public static async ETTask OnDeleteRole(this ConsignSceneComponent self, int deleteType, long userId)
        {
            if (userId <= 0)
            {
                return;
            }

            using CoroutineLock consignLock = await CoroutineLockComponent.Instance.Wait(CoroutineLockType.Consign, self.InstanceId);
            foreach (DBConsignInfo db in self.ShangJiaByBelongId.Values)
            {
                self.OnDeleteRole_ByType(userId, db);
                db.StorageItems.RemoveAll(item => item.UserId == userId);
                await self.SavePaiMaiData(db);
            }

            self.OnDeleteRoleWantBuy(userId);
            await self.OnDeleteRoleCollect(userId);
        }

        public static void OnDeleteRole_ByType(this ConsignSceneComponent self, long userId, DBConsignInfo dBPaiMainInfo)
        {
            if (dBPaiMainInfo?.PaiMaiItemInfos == null)
            {
                return;
            }

            List<ConsignItemInfo> paimaiItems = dBPaiMainInfo.PaiMaiItemInfos;

            for (int i = paimaiItems.Count - 1; i >= 0; i--)
            {
                ConsignItemInfo paiMaiItem = paimaiItems[i];
                if (paiMaiItem.UserId != userId)
                {
                    continue;
                }

                dBPaiMainInfo.PaiMaiItemInfos.RemoveAt(i);
            }
        }

 

        /// <summary>逐个保存上架和求购分类；定时存档分批等待，停服传 false 跳过人为间隔，仍等待每次数据库写入完成。</summary>
        public static async ETTask SaveDB(this ConsignSceneComponent self, bool waitBetweenSaves = true)
        {

            foreach (KeyValuePair<int, DBConsignInfo> kv in new List<KeyValuePair<int, DBConsignInfo>>(self.ShangJiaByBelongId))
            {
                using (await CoroutineLockComponent.Instance.Wait(CoroutineLockType.Consign, self.InstanceId))
                {
                    ConsignStorageHelper.MoveExpiredItems(kv.Value);
                    await self.SavePaiMaiData(kv.Value);
                }
                if (waitBetweenSaves)
                {
                    await TimerComponent.Instance.WaitAsync(RandomHelper.RandomNumber(1000, 5000));
                }
            }

            foreach (KeyValuePair<long, DBConsignWantBuy> kv in new List<KeyValuePair<long, DBConsignWantBuy>>(self.WantBuyByItemKey))
            {
                await self.CheckWantBuyOverTime(kv.Value);
                using (await CoroutineLockComponent.Instance.Wait(CoroutineLockType.WantBuy, kv.Key))
                {
                    await self.SaveWantBuyData(kv.Value);
                }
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

        public static async ETTask CheckOverTime(this ConsignSceneComponent self, DBConsignInfo dBPaiMainInfo)
        {
            using (await CoroutineLockComponent.Instance.Wait(CoroutineLockType.Consign, self.InstanceId))
            {
                if (ConsignStorageHelper.MoveExpiredItems(dBPaiMainInfo))
                {
                    await self.SavePaiMaiData(dBPaiMainInfo);
                }
            }
        }

        public static long GetWantBuyDbId(this ConsignSceneComponent self, int itemType, int itemId)
        {
            return ConsignHelper.GetWantBuyKey(itemType, itemId);
        }

        public static DBConsignWantBuy GetWantBuyDB(this ConsignSceneComponent self, int itemType, int itemId)
        {
            self.WantBuyByItemKey.TryGetValue(self.GetWantBuyDbId(itemType, itemId), out DBConsignWantBuy db);
            return db;
        }

        public static DBConsignWantBuy GetOrCreateWantBuyDB(this ConsignSceneComponent self, int itemType, int itemId)
        {
            long dbId = self.GetWantBuyDbId(itemType, itemId);
            if (self.WantBuyByItemKey.TryGetValue(dbId, out DBConsignWantBuy db) && db != null)
            {
                return db;
            }

            db = new DBConsignWantBuy();
            db.Id = dbId;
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

            for (int i = 0; i < list.Count; i++)
            {
                DBConsignWantBuy db = list[i];
                if (db == null)
                {
                    continue;
                }

                self.WantBuyByItemKey[db.Id] = db;
                await self.CheckWantBuyOverTime(db);
            }
        }

        /// <summary>
        /// 启动、定时存档及列表查询时清理到期求购；与取消、成交共用分桶锁。
        /// 先移除并保存到期记录，再按剩余数量和单价发退款邮件，避免普通并发请求重复退款。
        /// </summary>
        public static async ETTask CheckWantBuyOverTime(this ConsignSceneComponent self, DBConsignWantBuy db)
        {
            using (await CoroutineLockComponent.Instance.Wait(CoroutineLockType.WantBuy, db.Id))
            {
                long now = TimeHelper.ServerNow();
                List<ConsignWantBuyInfo> expired = new List<ConsignWantBuyInfo>();
                for (int i = db.WantBuyInfos.Count - 1; i >= 0; --i)
                {
                    ConsignWantBuyInfo info = db.WantBuyInfos[i];
                    if (info.Time > now)
                    {
                        continue;
                    }

                    expired.Add(info);
                    db.WantBuyInfos.RemoveAt(i);
                }

                if (expired.Count == 0)
                {
                    return;
                }

                await self.SaveWantBuyData(db);
                foreach (ConsignWantBuyInfo info in expired)
                {
                    await MailHelp.SendResourceMail(info.UserId, UserDataType.Gold, (long)info.Price * info.ItemNum, BelongReddot.Belong_10202);
                }
            }
        }

        public static async ETTask SaveWantBuyData(this ConsignSceneComponent self, DBConsignWantBuy db)
        {
            if (db == null)
            {
                return;
            }

            await Game.Scene.GetComponent<DBComponent>().Save<DBConsignWantBuy>(self.DomainZone(), db);
        }

        public static List<ConsignWantBuyInfo> GetWantBuyList(this ConsignSceneComponent self, int itemType, int itemId)
        {
            DBConsignWantBuy db = self.GetWantBuyDB(itemType, itemId);
            if (db?.WantBuyInfos == null)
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
                if (db?.WantBuyInfos == null)
                {
                    continue;
                }

                for (int i = 0; i < db.WantBuyInfos.Count; i++)
                {
                    ConsignWantBuyInfo info = db.WantBuyInfos[i];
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
                if (db?.PaiMaiItemInfos == null)
                {
                    continue;
                }

                for (int i = 0; i < db.PaiMaiItemInfos.Count; i++)
                {
                    ConsignItemInfo item = db.PaiMaiItemInfos[i];
                    if (item?.BagInfo == null)
                    {
                        continue;
                    }

                    if (item.BagInfo.ItemID != itemId)
                    {
                        continue;
                    }

                    if (itemType > 0 && item.BagInfo.ItemType != itemType)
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
                if (db?.WantBuyInfos == null)
                {
                    continue;
                }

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

        public static void OnDeleteRoleWantBuy(this ConsignSceneComponent self, long userId)
        {
            if (userId <= 0)
            {
                return;
            }

            foreach (DBConsignWantBuy db in self.WantBuyByItemKey.Values)
            {
                if (db?.WantBuyInfos == null)
                {
                    continue;
                }

                for (int i = db.WantBuyInfos.Count - 1; i >= 0; i--)
                {
                    ConsignWantBuyInfo info = db.WantBuyInfos[i];
                    if (info.UserId != userId)
                    {
                        continue;
                    }

                    db.WantBuyInfos.RemoveAt(i);
                    MailHelp.SendResourceMail(info.UserId, UserDataType.Gold, (long)info.Price * info.ItemNum, BelongReddot.Belong_10202).Coroutine();
                }
            }
        }

        public static ConsignWantBuyInfo CancelWantBuy(this ConsignSceneComponent self, int itemType, int itemId, long wantBuyId, long userId)
        {
            DBConsignWantBuy db = self.GetWantBuyDB(itemType, itemId);
            if (db?.WantBuyInfos == null)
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

                if (info.UserId != userId)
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
