using System;
using System.Collections.Generic;
using MongoDB.Bson.Serialization.Attributes;
using ProtoBuf;

namespace ET
{
    [ProtoContract]
    [Config]
    public partial class LDScenesModelCategory : ProtoObject, IMerge
    {
        public static LDScenesModelCategory Instance;
		
        [ProtoIgnore]
        [BsonIgnore]
        private Dictionary<int, LDScenesModel> dict = new Dictionary<int, LDScenesModel>();
		
        [BsonElement]
        [ProtoMember(1)]
        private List<LDScenesModel> list = new List<LDScenesModel>();
		
        public LDScenesModelCategory()
        {
            Instance = this;
        }
        
        public void Merge(object o)
        {
            LDScenesModelCategory s = o as LDScenesModelCategory;
            this.list.AddRange(s.list);
        }
		
		public override void EndInit()
		{
			foreach (LDScenesModel config in list)
			{
				config.EndInit();
				if (this.dict.ContainsKey(config.Id))
				{
					throw new Exception($"配置表重复Id: 表={nameof(LDScenesModel)} Id={config.Id}");
				}
				this.dict.Add(config.Id, config);
			}
			this.AfterEndInit();
		}
		
        public LDScenesModel Get(int id)
        {
            this.dict.TryGetValue(id, out LDScenesModel item);

            if (item == null)
            {
                throw new Exception($"配置找不到，配置表名: {nameof (LDScenesModel)}，配置id: {id}");
            }

            return item;
        }
		
        public bool Contain(int id)
        {
            return this.dict.ContainsKey(id);
        }

        public Dictionary<int, LDScenesModel> GetAll()
        {
            return this.dict;
        }

        public LDScenesModel GetOne()
        {
            if (this.dict == null || this.dict.Count <= 0)
            {
                return null;
            }
            return this.dict.Values.GetEnumerator().Current;
        }
    }

    [ProtoContract]
	public partial class LDScenesModel: ProtoObject, IConfig
	{
		/// <summary>Id</summary>
		[ProtoMember(1)]
		public int Id { get; set; }
		/// <summary>名称</summary>
		[ProtoMember(2)]
		public int Name { get; set; }
		/// <summary>模型</summary>
		[ProtoMember(3)]
		public string Model { get; set; }
		/// <summary>生命</summary>
		[ProtoMember(4)]
		public int HP { get; set; }
		/// <summary>刷新 时间</summary>
		[ProtoMember(5)]
		public double Refresh { get; set; }

	}
}
