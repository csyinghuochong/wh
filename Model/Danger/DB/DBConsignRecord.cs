using MongoDB.Bson.Serialization.Attributes;

namespace ET
{
    /// <summary>单笔成交只保存一份快照；买卖两侧分别限长，两侧均超限后删除文档。</summary>
    [BsonIgnoreExtraElements]
    public class DBConsignRecord : Entity, IAwake
    {
        public ConsignRecordInfo Info;
        public bool PurchaseRetained = true;
        public bool SellRetained = true;
    }
}
