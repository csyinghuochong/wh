using System;
using System.Collections.Generic;
using MongoDB.Driver;

namespace ET
{
    public static class ConsignRecordHelper
    {
        /// <summary>随交易服初始化创建按角色、保留状态查询的索引，不将全部成交历史加载到内存。</summary>
        public static async ETTask InitIndexes(ConsignSceneComponent self)
        {
            IMongoCollection<DBConsignRecord> collection = Game.Scene.GetComponent<DBComponent>().GetCollection<DBConsignRecord>(self.DomainZone());
            await collection.Indexes.CreateOneAsync(new CreateIndexModel<DBConsignRecord>(Builders<DBConsignRecord>.IndexKeys
                    .Ascending(record => record.Info.BuyerUserId).Ascending(record => record.PurchaseRetained)));
            await collection.Indexes.CreateOneAsync(new CreateIndexModel<DBConsignRecord>(Builders<DBConsignRecord>.IndexKeys
                    .Ascending(record => record.Info.SellerUserId).Ascending(record => record.SellRetained)));
        }

        /// <summary>角色侧成交完成后提交快照；历史写入失败不撤销已经扣款、交付的交易，也不重复发放资产。</summary>
        public static async ETTask AddRecord(Unit unit, long buyerId, string buyerName, long sellerId, string sellerName, BagInfo item, long purchaseGold)
        {
            ConsignRecordInfo record = new ConsignRecordInfo
            {
                Id = IdGenerater.Instance.GenerateId(),
                BuyerUserId = buyerId,
                BuyerPlayerName = buyerName,
                SellerUserId = sellerId,
                SellerPlayerName = sellerName,
                BagInfo = item,
                PurchaseGold = purchaseGold,
                SellGold = ConsignHelper.GetConsignSellerGold(purchaseGold),
                DealTime = TimeHelper.ServerNow(),
            };
            // 此处只隔离历史存储的技术故障，避免已完成的资产交付被历史写入异常中断。
            try
            {
                Consign2M_RecordAddResponse response = (Consign2M_RecordAddResponse)await MessageHelper.CallActor(DBHelper.GetPaiMaiServerId(unit),
                        new M2Consign_RecordAddRequest { UserId = unit.Id, Record = record });
                if (response.Error != ErrorCode.ERR_Success)
                {
                    Log.Warning($"交易历史保存失败: RecordId={record.Id} Buyer={buyerId} Seller={sellerId} Error={response.Error}");
                }
            }
            catch (Exception exception)
            {
                Log.Warning($"交易历史存储异常: RecordId={record.Id} Buyer={buyerId} Seller={sellerId} {exception}");
            }
        }

        /// <summary>先原子插入成交快照，再分别按玩家锁裁剪买卖双方；不嵌套持锁，重复提交不覆盖快照及保留状态。</summary>
        public static async ETTask SaveRecord(ConsignSceneComponent self, ConsignRecordInfo record)
        {
            int purchaseLimit = GetRecordLimit(true);
            int sellLimit = GetRecordLimit(false);
            IMongoCollection<DBConsignRecord> collection = Game.Scene.GetComponent<DBComponent>().GetCollection<DBConsignRecord>(self.DomainZone());
            await collection.UpdateOneAsync(item => item.Id == record.Id, Builders<DBConsignRecord>.Update
                    .SetOnInsert(item => item.Info, record)
                    .SetOnInsert(item => item.PurchaseRetained, true)
                    .SetOnInsert(item => item.SellRetained, true), new UpdateOptions { IsUpsert = true });

            await GetRecords(self, record.BuyerUserId, true, purchaseLimit);
            await GetRecords(self, record.SellerUserId, false, sellLimit);
        }

        /// <summary>读取明确配置的上限；缺配置不补默认值，负数视为配置错误，0 条则不保留该侧记录。</summary>
        public static int GetRecordLimit(bool purchase)
        {
            string key = purchase ? GlobalValueKey.Global_Consign_Purchase_Record_Limit : GlobalValueKey.Global_Consign_Sell_Record_Limit;
            int limit = LDGlobalValueCategory.Instance.GetInt(key);
            if (limit < 0)
            {
                throw new ArgumentOutOfRangeException(key, limit, "交易记录上限不能小于 0");
            }

            return limit;
        }

        /// <summary>
        /// 按当前玩家串行查询、裁剪，买卖两侧都按成交时间及 ID 倒序保留最新记录；查询也应用配置下调。
        /// 超限时只批量更新本侧保留标志，避免覆盖另一方并发修改；两侧都不保留才批量删除。
        /// </summary>
        public static async ETTask<List<ConsignRecordInfo>> GetRecords(ConsignSceneComponent self, long userId, bool purchase, int limit)
        {
            using CoroutineLock recordLock = await CoroutineLockComponent.Instance.Wait(CoroutineLockType.ConsignRecord, userId);
            IMongoCollection<DBConsignRecord> collection = Game.Scene.GetComponent<DBComponent>().GetCollection<DBConsignRecord>(self.DomainZone());
            FilterDefinition<DBConsignRecord> filter = purchase
                    ? Builders<DBConsignRecord>.Filter.Where(record => record.Info.BuyerUserId == userId && record.PurchaseRetained)
                    : Builders<DBConsignRecord>.Filter.Where(record => record.Info.SellerUserId == userId && record.SellRetained);
            List<DBConsignRecord> records = await collection.Find(filter).Sort(Builders<DBConsignRecord>.Sort
                    .Descending(record => record.Info.DealTime).Descending(record => record.Id)).ToListAsync();
            int count = Math.Min(records.Count, limit);
            List<ConsignRecordInfo> result = new List<ConsignRecordInfo>(count);
            for (int i = 0; i < count; i++)
            {
                result.Add(records[i].Info);
            }
            if (records.Count <= limit)
            {
                return result;
            }

            List<long> expiredIds = new List<long>(records.Count - limit);
            for (int i = limit; i < records.Count; i++)
            {
                expiredIds.Add(records[i].Id);
            }

            FilterDefinition<DBConsignRecord> expired = Builders<DBConsignRecord>.Filter.In(record => record.Id, expiredIds);
            UpdateDefinition<DBConsignRecord> update = purchase
                    ? Builders<DBConsignRecord>.Update.Set(record => record.PurchaseRetained, false)
                    : Builders<DBConsignRecord>.Update.Set(record => record.SellRetained, false);
            await collection.UpdateManyAsync(expired, update);
            await collection.DeleteManyAsync(expired & Builders<DBConsignRecord>.Filter.Where(record => !record.PurchaseRetained && !record.SellRetained));
            return result;
        }
    }
}
