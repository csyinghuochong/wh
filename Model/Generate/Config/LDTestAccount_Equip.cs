using System;
using System.Collections.Generic;
using MongoDB.Bson.Serialization.Attributes;
using ProtoBuf;

namespace ET
{
    [ProtoContract]
    [Config]
    public partial class LDTestAccount_EquipCategory : ProtoObject, IMerge
    {
        public static LDTestAccount_EquipCategory Instance;
		
        [ProtoIgnore]
        [BsonIgnore]
        private Dictionary<int, LDTestAccount_Equip> dict = new Dictionary<int, LDTestAccount_Equip>();
		
        [BsonElement]
        [ProtoMember(1)]
        private List<LDTestAccount_Equip> list = new List<LDTestAccount_Equip>();
		
        public LDTestAccount_EquipCategory()
        {
            Instance = this;
        }
        
        public void Merge(object o)
        {
            LDTestAccount_EquipCategory s = o as LDTestAccount_EquipCategory;
            this.list.AddRange(s.list);
        }
		
		public override void EndInit()
		{
			foreach (LDTestAccount_Equip config in list)
			{
				config.EndInit();
				if (this.dict.ContainsKey(config.Id))
				{
					throw new Exception($"配置表重复Id: 表={nameof(LDTestAccount_Equip)} Id={config.Id}");
				}
				this.dict.Add(config.Id, config);
			}
			this.AfterEndInit();
		}
		
        public LDTestAccount_Equip Get(int id)
        {
            this.dict.TryGetValue(id, out LDTestAccount_Equip item);

            if (item == null)
            {
                throw new Exception($"配置找不到，配置表名: {nameof (LDTestAccount_Equip)}，配置id: {id}");
            }

            return item;
        }
		
        public bool Contain(int id)
        {
            return this.dict.ContainsKey(id);
        }

        public Dictionary<int, LDTestAccount_Equip> GetAll()
        {
            return this.dict;
        }

        public LDTestAccount_Equip GetOne()
        {
            if (this.dict == null || this.dict.Count <= 0)
            {
                return null;
            }
            return this.dict.Values.GetEnumerator().Current;
        }
    }

    [ProtoContract]
	public partial class LDTestAccount_Equip: ProtoObject, IConfig
	{
		/// <summary>Id</summary>
		[ProtoMember(1)]
		public int Id { get; set; }
		/// <summary>职业</summary>
		[ProtoMember(2)]
		public int Occupation { get; set; }
		/// <summary>套装</summary>
		[ProtoMember(3)]
		public int[] Equip_Suit { get; set; }

	}
}
