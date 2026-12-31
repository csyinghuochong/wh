using System;
using System.Collections.Generic;
using MongoDB.Bson.Serialization.Attributes;
using ProtoBuf;

namespace ET
{
    [ProtoContract]
    [Config]
    public partial class LDWareHouse_ExpansionCategory : ProtoObject, IMerge
    {
        public static LDWareHouse_ExpansionCategory Instance;
		
        [ProtoIgnore]
        [BsonIgnore]
        private Dictionary<int, LDWareHouse_Expansion> dict = new Dictionary<int, LDWareHouse_Expansion>();
		
        [BsonElement]
        [ProtoMember(1)]
        private List<LDWareHouse_Expansion> list = new List<LDWareHouse_Expansion>();
		
        public LDWareHouse_ExpansionCategory()
        {
            Instance = this;
        }
        
        public void Merge(object o)
        {
            LDWareHouse_ExpansionCategory s = o as LDWareHouse_ExpansionCategory;
            this.list.AddRange(s.list);
        }
		
		public override void EndInit()
		{
			foreach (LDWareHouse_Expansion config in list)
			{
				config.EndInit();
				if (this.dict.ContainsKey(config.Id))
				{
					throw new Exception($"配置表重复Id: 表={nameof(LDWareHouse_Expansion)} Id={config.Id}");
				}
				this.dict.Add(config.Id, config);
			}
			this.AfterEndInit();
		}
		
        public LDWareHouse_Expansion Get(int id)
        {
            this.dict.TryGetValue(id, out LDWareHouse_Expansion item);

            if (item == null)
            {
                throw new Exception($"配置找不到，配置表名: {nameof (LDWareHouse_Expansion)}，配置id: {id}");
            }

            return item;
        }
		
        public bool Contain(int id)
        {
            return this.dict.ContainsKey(id);
        }

        public Dictionary<int, LDWareHouse_Expansion> GetAll()
        {
            return this.dict;
        }

        public LDWareHouse_Expansion GetOne()
        {
            if (this.dict == null || this.dict.Count <= 0)
            {
                return null;
            }
            return this.dict.Values.GetEnumerator().Current;
        }
    }

    [ProtoContract]
	public partial class LDWareHouse_Expansion: ProtoObject, IConfig
	{
		/// <summary>Id</summary>
		[ProtoMember(1)]
		public int Id { get; set; }
		/// <summary>扩充页签</summary>
		[ProtoMember(2)]
		public int Expansion_Belong_Id { get; set; }
		/// <summary>扩充序号</summary>
		[ProtoMember(3)]
		public int Expansion_Order { get; set; }
		/// <summary>扩充消耗</summary>
		[ProtoMember(4)]
		public string Expansion_Consume { get; set; }

	}
}
