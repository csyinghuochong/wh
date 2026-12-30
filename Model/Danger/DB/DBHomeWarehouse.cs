using System.Collections.Generic;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson.Serialization.Options;

namespace ET
{
    /// <summary>Home 服独立保存的个人仓库，文档 Id 为角色 Id，不挂玩家 Unit，也不参与角色整包存档。</summary>
    [BsonIgnoreExtraElements]
    public class DBHomeWarehouse : Entity
    {
        public List<BagInfo> WarehouseList = new List<BagInfo>();
        public long WarehouseGold;

        /// <summary>各个人仓库页签已购买的格数，key 为仓库页签 BelongID；不含基础容量，无记录为 0。</summary>
        [BsonDictionaryOptions(DictionaryRepresentation.ArrayOfArrays)]
        public Dictionary<int, int> WarehouseAddedCells = new Dictionary<int, int>();

        /// <summary>最近 100 个已入账的成交 Id，与余额在同一文档保存，用于防止近期重复入账。</summary>
        public List<long> ConsignIncomeIds = new List<long>();
    }

    public static class HomeWarehouseOperation
    {
        public const int Info = 0;
        public const int Put = 1;
        public const int Take = 2;
        public const int BuyCell = 3;
    }
}
