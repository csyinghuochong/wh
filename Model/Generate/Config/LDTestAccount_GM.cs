using System;
using System.Collections.Generic;
using MongoDB.Bson.Serialization.Attributes;
using ProtoBuf;

namespace ET
{
    [ProtoContract]
    [Config]
    public partial class LDTestAccount_GMCategory : ProtoObject, IMerge
    {
        public static LDTestAccount_GMCategory Instance;
		
        [ProtoIgnore]
        [BsonIgnore]
        private Dictionary<int, LDTestAccount_GM> dict = new Dictionary<int, LDTestAccount_GM>();
		
        [BsonElement]
        [ProtoMember(1)]
        private List<LDTestAccount_GM> list = new List<LDTestAccount_GM>();
		
        public LDTestAccount_GMCategory()
        {
            Instance = this;
        }
        
        public void Merge(object o)
        {
            LDTestAccount_GMCategory s = o as LDTestAccount_GMCategory;
            this.list.AddRange(s.list);
        }
		
		public override void EndInit()
		{
			foreach (LDTestAccount_GM config in list)
			{
				config.EndInit();
				if (this.dict.ContainsKey(config.Id))
				{
					throw new Exception($"配置表重复Id: 表={nameof(LDTestAccount_GM)} Id={config.Id}");
				}
				this.dict.Add(config.Id, config);
			}
			this.AfterEndInit();
		}
		
        public LDTestAccount_GM Get(int id)
        {
            this.dict.TryGetValue(id, out LDTestAccount_GM item);

            if (item == null)
            {
                throw new Exception($"配置找不到，配置表名: {nameof (LDTestAccount_GM)}，配置id: {id}");
            }

            return item;
        }
		
        public bool Contain(int id)
        {
            return this.dict.ContainsKey(id);
        }

        public Dictionary<int, LDTestAccount_GM> GetAll()
        {
            return this.dict;
        }

        public LDTestAccount_GM GetOne()
        {
            if (this.dict == null || this.dict.Count <= 0)
            {
                return null;
            }
            return this.dict.Values.GetEnumerator().Current;
        }
    }

    [ProtoContract]
	public partial class LDTestAccount_GM: ProtoObject, IConfig
	{
		/// <summary>Id</summary>
		[ProtoMember(1)]
		public int Id { get; set; }
		/// <summary>角色等级</summary>
		[ProtoMember(2)]
		public int Role_Level { get; set; }
		/// <summary>钻石数量</summary>
		[ProtoMember(3)]
		public int Diamond_Num { get; set; }
		/// <summary>绑钻数量</summary>
		[ProtoMember(4)]
		public int Tie_Diamond_Num { get; set; }
		/// <summary>金币数量</summary>
		[ProtoMember(5)]
		public int Gold_Num { get; set; }
		/// <summary>绑金数量</summary>
		[ProtoMember(6)]
		public int Tie_Gold_Num { get; set; }
		/// <summary>银币数量</summary>
		[ProtoMember(7)]
		public int Silver_Num { get; set; }
		/// <summary>绑银数量</summary>
		[ProtoMember(8)]
		public int Tie_Silver_Num { get; set; }
		/// <summary>铜币数量</summary>
		[ProtoMember(9)]
		public int Copper_Num { get; set; }
		/// <summary>绑铜数量</summary>
		[ProtoMember(10)]
		public int Tie_Copper_Num { get; set; }
		/// <summary>技能点数</summary>
		[ProtoMember(11)]
		public int skill_point { get; set; }
		/// <summary>全部装备（分职业）</summary>
		[ProtoMember(12)]
		public string Equip { get; set; }
		/// <summary>个性签名</summary>
		[ProtoMember(13)]
		public string Personal_Sign { get; set; }
		/// <summary>头像全解锁</summary>
		[ProtoMember(14)]
		public int Is_All_RoleHead { get; set; }
		/// <summary>头像框全解锁</summary>
		[ProtoMember(15)]
		public int Is_All_RoleHead_Frame { get; set; }
		/// <summary>称号全解锁</summary>
		[ProtoMember(16)]
		public int Is_All_Title { get; set; }
		/// <summary>时装全解锁</summary>
		[ProtoMember(17)]
		public int Is_All_Fashion { get; set; }
		/// <summary>主线任务进度 未配置=全清</summary>
		[ProtoMember(18)]
		public int Main_Task_Id { get; set; }
		/// <summary>其他任务全清</summary>
		[ProtoMember(19)]
		public int Is_All_Other_Task { get; set; }
		/// <summary>技能 0、null=初始技能 1=全部解锁技能1级 2=全部解锁技能满级</summary>
		[ProtoMember(20)]
		public int Skill { get; set; }
		/// <summary>生活技能</summary>
		[ProtoMember(21)]
		public int Life_Skill { get; set; }
		/// <summary>坐骑全解锁</summary>
		[ProtoMember(22)]
		public int Is_All_Mount { get; set; }
		/// <summary>坐骑等级</summary>
		[ProtoMember(23)]
		public int Mount_Level { get; set; }
		/// <summary>宠物ID+等级+星级+技能栏位数 随机技能数</summary>
		[ProtoMember(24)]
		public string Pet { get; set; }

	}
}
