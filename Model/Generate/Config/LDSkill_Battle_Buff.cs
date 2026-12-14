using System;
using System.Collections.Generic;
using MongoDB.Bson.Serialization.Attributes;
using ProtoBuf;

namespace ET
{
    [ProtoContract]
    [Config]
    public partial class LDSkill_Battle_BuffCategory : ProtoObject, IMerge
    {
        public static LDSkill_Battle_BuffCategory Instance;
		
        [ProtoIgnore]
        [BsonIgnore]
        private Dictionary<int, LDSkill_Battle_Buff> dict = new Dictionary<int, LDSkill_Battle_Buff>();
		
        [BsonElement]
        [ProtoMember(1)]
        private List<LDSkill_Battle_Buff> list = new List<LDSkill_Battle_Buff>();
		
        public LDSkill_Battle_BuffCategory()
        {
            Instance = this;
        }
        
        public void Merge(object o)
        {
            LDSkill_Battle_BuffCategory s = o as LDSkill_Battle_BuffCategory;
            this.list.AddRange(s.list);
        }
		
		public override void EndInit()
		{
			foreach (LDSkill_Battle_Buff config in list)
			{
				config.EndInit();
				if (this.dict.ContainsKey(config.Id))
				{
					throw new Exception($"配置表重复Id: 表={nameof(LDSkill_Battle_Buff)} Id={config.Id}");
				}
				this.dict.Add(config.Id, config);
			}
			this.AfterEndInit();
		}
		
        public LDSkill_Battle_Buff Get(int id)
        {
            this.dict.TryGetValue(id, out LDSkill_Battle_Buff item);

            if (item == null)
            {
                throw new Exception($"配置找不到，配置表名: {nameof (LDSkill_Battle_Buff)}，配置id: {id}");
            }

            return item;
        }
		
        public bool Contain(int id)
        {
            return this.dict.ContainsKey(id);
        }

        public Dictionary<int, LDSkill_Battle_Buff> GetAll()
        {
            return this.dict;
        }

        public LDSkill_Battle_Buff GetOne()
        {
            if (this.dict == null || this.dict.Count <= 0)
            {
                return null;
            }
            return this.dict.Values.GetEnumerator().Current;
        }
    }

    [ProtoContract]
	public partial class LDSkill_Battle_Buff: ProtoObject, IConfig
	{
		/// <summary>Id</summary>
		[ProtoMember(1)]
		public int Id { get; set; }
		/// <summary>名称</summary>
		[ProtoMember(2)]
		public int Name { get; set; }
		/// <summary>描述</summary>
		[ProtoMember(3)]
		public int Desc { get; set; }
		/// <summary>图标</summary>
		[ProtoMember(4)]
		public string Icon { get; set; }
		/// <summary>状态特效</summary>
		[ProtoMember(5)]
		public string Effect { get; set; }
		/// <summary>状态挂点</summary>
		[ProtoMember(6)]
		public string Socket { get; set; }
		/// <summary>显示 排序</summary>
		[ProtoMember(7)]
		public int Order_LS { get; set; }
		/// <summary>类型 0-无 1-增益 2-减益</summary>
		[ProtoMember(8)]
		public int Type_Effect { get; set; }
		/// <summary>添加 类型</summary>
		[ProtoMember(9)]
		public int Type_Add { get; set; }
		/// <summary>类型参数 0-无 1-上限数 2-无 3-共存数</summary>
		[ProtoMember(10)]
		public int Type_Add_Param { get; set; }
		/// <summary>自定组</summary>
		[ProtoMember(11)]
		public int[] Group { get; set; }
		/// <summary>互斥组</summary>
		[ProtoMember(12)]
		public int[] Group_Mutex { get; set; }
		/// <summary>互斥ID</summary>
		[ProtoMember(13)]
		public int[] Id_Mutex { get; set; }
		/// <summary>初始化 技能</summary>
		[ProtoMember(14)]
		public int Skill_Init { get; set; }
		/// <summary>刷新触发 技能</summary>
		[ProtoMember(15)]
		public int Skill_Refresh { get; set; }
		/// <summary>延时 触发 技能</summary>
		[ProtoMember(16)]
		public int Skill_Delay { get; set; }
		/// <summary>触发 技能</summary>
		[ProtoMember(17)]
		public int Skill_Trigger { get; set; }
		/// <summary>时间结束 技能</summary>
		[ProtoMember(18)]
		public int Skill_TimeEnd { get; set; }
		/// <summary>消失 技能</summary>
		[ProtoMember(19)]
		public int Skill_Remove { get; set; }
		/// <summary>免疫组</summary>
		[ProtoMember(20)]
		public int[] Immune_Group { get; set; }
		/// <summary>控制</summary>
		[ProtoMember(21)]
		public int[] Control { get; set; }
		/// <summary>免疫</summary>
		[ProtoMember(22)]
		public int[] Immune { get; set; }
		/// <summary>移动 移除 0-否 1-是</summary>
		[ProtoMember(23)]
		public int Remove_Move { get; set; }
		/// <summary>战斗 移除 0-否 1-是</summary>
		[ProtoMember(24)]
		public int Remove_Battle_Enter { get; set; }
		/// <summary>脱战 移除 0-否 1-是</summary>
		[ProtoMember(25)]
		public int Remove_Battle_Leave { get; set; }
		/// <summary>死亡 移除 0-否 1-是</summary>
		[ProtoMember(26)]
		public int Remove_Dead { get; set; }
		/// <summary>安全区 移除 0-否 1-是</summary>
		[ProtoMember(27)]
		public int Remove_SafeArea { get; set; }
		/// <summary>切场景 移除 0-否 1-是</summary>
		[ProtoMember(28)]
		public int Remove_ChangeScene { get; set; }
		/// <summary>下线 移除 0-否 1-是</summary>
		[ProtoMember(29)]
		public int Remove_Logout { get; set; }
		/// <summary>状态 动作</summary>
		[ProtoMember(30)]
		public string Act { get; set; }
		/// <summary>上升 时间 %</summary>
		[ProtoMember(31)]
		public double Time_Up_Rate { get; set; }
		/// <summary>悬停 时间 %</summary>
		[ProtoMember(32)]
		public double Time_Stop_Rate { get; set; }
		/// <summary>下降 时间 %</summary>
		[ProtoMember(33)]
		public double Time_Down_Rate { get; set; }
		/// <summary>上升 速度</summary>
		[ProtoMember(34)]
		public int Speed_Up { get; set; }
		/// <summary>上升 加速</summary>
		[ProtoMember(35)]
		public int Acceleration_Up { get; set; }
		/// <summary>下降 速度</summary>
		[ProtoMember(36)]
		public int Speed_Down { get; set; }
		/// <summary>下降 加速</summary>
		[ProtoMember(37)]
		public int Acceleration_Down { get; set; }
		/// <summary>特效1</summary>
		[ProtoMember(38)]
		public string VFX_1 { get; set; }
		/// <summary>挂点1</summary>
		[ProtoMember(39)]
		public string VFX_Socket1 { get; set; }
		/// <summary>特效2</summary>
		[ProtoMember(40)]
		public string VFX_2 { get; set; }
		/// <summary>挂点2</summary>
		[ProtoMember(41)]
		public string VFX_Socket2 { get; set; }
		/// <summary>特效3</summary>
		[ProtoMember(42)]
		public string VFX_3 { get; set; }
		/// <summary>挂点3</summary>
		[ProtoMember(43)]
		public string VFX_Socket3 { get; set; }
		/// <summary>替换 材质</summary>
		[ProtoMember(44)]
		public string Buff_Shader { get; set; }
		/// <summary>叠加 材质</summary>
		[ProtoMember(45)]
		public string Buff_Shader_Stack { get; set; }

	}
}
