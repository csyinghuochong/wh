using ET;
using ProtoBuf;
using System.Collections.Generic;
namespace ET
{
// 固定握手区：这两个协议必须保持为文件中的前两个 message，导出工具会校验 Opcode 和完整结构。
// 客户端 → 登录中心、账号服或网关：在发送业务协议前，一次检查协议指纹及玩法配置结构、内容版本。
	[ResponseType(nameof(R2C_CheckProtocolVersion))]
	[Message(OuterOpcode.C2R_CheckProtocolVersion)]
	[ProtoContract]
	public partial class C2R_CheckProtocolVersion: Object, IRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public string ProtocolHash { get; set; }

		[ProtoMember(2)]
		public string ConfigHash { get; set; }

	}

// 服务端 → 客户端：先校验协议，再校验配置；0 表示均一致，200002/200003 表示协议不匹配/检查失败，200004/200005 表示配置不匹配/检查失败。
	[Message(OuterOpcode.R2C_CheckProtocolVersion)]
	[ProtoContract]
	public partial class R2C_CheckProtocolVersion: Object, IResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

//IRequest   IResponse   请求返回配合使用   直连网关服的
//IActorLocationRequest  IActorLocationResponse   切场景请求   请求返回配合使用  需要网关服转换的
//IActorMessage           服务器主动发送给前端不需要返回值
	[ResponseType(nameof(R2C_Register))]
	[Message(OuterOpcode.C2R_Register)]
	[ProtoContract]
	public partial class C2R_Register: Object, IRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public string Account { get; set; }

		[ProtoMember(2)]
		public string Password { get; set; }

	}

	[Message(OuterOpcode.R2C_Register)]
	[ProtoContract]
	public partial class R2C_Register: Object, IResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[ResponseType(nameof(R2C_RealNameResponse))]
	[Message(OuterOpcode.C2R_RealNameRequest)]
	[ProtoContract]
	public partial class C2R_RealNameRequest: Object, IRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public string Name { get; set; }

		[ProtoMember(2)]
		public string IdCardNO { get; set; }

		[ProtoMember(3)]
		public int AiType { get; set; }

		[ProtoMember(4)]
		public long AccountId { get; set; }

	}

	[Message(OuterOpcode.R2C_RealNameResponse)]
	[ProtoContract]
	public partial class R2C_RealNameResponse: Object, IResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public int ErrorCode { get; set; }

	}

	[ResponseType(nameof(M2C_TestResponse))]
	[Message(OuterOpcode.C2M_TestRequest)]
	[ProtoContract]
	public partial class C2M_TestRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public string request { get; set; }

	}

	[Message(OuterOpcode.M2C_TestResponse)]
	[ProtoContract]
	public partial class M2C_TestResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public string response { get; set; }

	}

	[ResponseType(nameof(M2C_TransferResponse))]
	[Message(OuterOpcode.C2M_TransferRequest)]
	[ProtoContract]
	public partial class C2M_TransferRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public int SceneType { get; set; }

		[ProtoMember(2)]
		public int SceneId { get; set; }

		[ProtoMember(5)]
		public int Difficulty { get; set; }

		[ProtoMember(6)]
		public string paramInfo { get; set; }

	}

	[Message(OuterOpcode.M2C_TransferResponse)]
	[ProtoContract]
	public partial class M2C_TransferResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[ResponseType(nameof(R2C_CreateRoleResponse))]
	[Message(OuterOpcode.C2R_CreateRoleRequest)]
	[ProtoContract]
	public partial class C2R_CreateRoleRequest: Object, IRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(2)]
		public int CreateOcc { get; set; }

		[ProtoMember(3)]
		public string CreateName { get; set; }

		[ProtoMember(4)]
		public long AccountId { get; set; }

		[ProtoMember(5)]
		public string OAID { get; set; }

		[ProtoMember(6)]
		public int ServerId { get; set; }

		[ProtoMember(7)]
		public int Sex { get; set; }

	}

	[Message(OuterOpcode.R2C_CreateRoleResponse)]
	[ProtoContract]
	public partial class R2C_CreateRoleResponse: Object, IResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public CreateRoleInfo createRoleInfo { get; set; }

		[ProtoMember(13)]
		public int TodayCreateRole { get; set; }

	}

	[ResponseType(nameof(R2C_DeleteAccountResponse))]
	[Message(OuterOpcode.C2R_DeleteAccountRequest)]
	[ProtoContract]
	public partial class C2R_DeleteAccountRequest: Object, IRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public string Account { get; set; }

		[ProtoMember(2)]
		public string Password { get; set; }

	}

	[Message(OuterOpcode.R2C_DeleteAccountResponse)]
	[ProtoContract]
	public partial class R2C_DeleteAccountResponse: Object, IResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[ResponseType(nameof(R2C_DeleteRoleData))]
	[Message(OuterOpcode.C2R_DeleteRoleData)]
	[ProtoContract]
	public partial class C2R_DeleteRoleData: Object, IRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(2)]
		public int DeleXuhaoID { get; set; }

		[ProtoMember(3)]
		public long DeleUserID { get; set; }

		[ProtoMember(4)]
		public long AccountId { get; set; }

		[ProtoMember(5)]
		public int ServerId { get; set; }

	}

	[Message(OuterOpcode.R2C_DeleteRoleData)]
	[ProtoContract]
	public partial class R2C_DeleteRoleData: Object, IResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public long Cooldown { get; set; }

	}

	[ResponseType(nameof(R2C_RestoreRoleData))]
	[Message(OuterOpcode.C2R_RestoreRoleData)]
	[ProtoContract]
	public partial class C2R_RestoreRoleData: Object, IRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(3)]
		public long DeleUserID { get; set; }

		[ProtoMember(4)]
		public long AccountId { get; set; }

		[ProtoMember(5)]
		public int ServerId { get; set; }

	}

	[Message(OuterOpcode.R2C_RestoreRoleData)]
	[ProtoContract]
	public partial class R2C_RestoreRoleData: Object, IResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public long Cooldown { get; set; }

	}

	[ResponseType(nameof(Q2C_EnterQueue))]
	[Message(OuterOpcode.C2Q_EnterQueue)]
	[ProtoContract]
	public partial class C2Q_EnterQueue: Object, IRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public string Token { get; set; }

		[ProtoMember(3)]
		public long AccountId { get; set; }

	}

	[Message(OuterOpcode.Q2C_EnterQueue)]
	[ProtoContract]
	public partial class Q2C_EnterQueue: Object, IResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[Message(OuterOpcode.Q2C_EnterGame)]
	[ProtoContract]
	public partial class Q2C_EnterGame: Object, IMessage
	{
		[ProtoMember(1)]
		public int Error { get; set; }

		[ProtoMember(2)]
		public string Token { get; set; }

	}

	[ResponseType(nameof(R2C_GetRealmKey))]
	[Message(OuterOpcode.C2R_GetRealmKey)]
	[ProtoContract]
	public partial class C2R_GetRealmKey: Object, IRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public string Token { get; set; }

		[ProtoMember(2)]
		public int ServerId { get; set; }

		[ProtoMember(3)]
		public long AccountId { get; set; }

	}

	[Message(OuterOpcode.R2C_GetRealmKey)]
	[ProtoContract]
	public partial class R2C_GetRealmKey: Object, IResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public string RealmKey { get; set; }

		[ProtoMember(2)]
		public string RealmAddress { get; set; }

	}

	[ResponseType(nameof(R2C_LoginRealm))]
	[Message(OuterOpcode.C2R_LoginRealm)]
	[ProtoContract]
	public partial class C2R_LoginRealm: Object, IRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public long AccountId { get; set; }

		[ProtoMember(2)]
		public string RealmTokenKey { get; set; }

		[ProtoMember(3)]
		public int ServerId { get; set; }

	}

	[Message(OuterOpcode.R2C_LoginRealm)]
	[ProtoContract]
	public partial class R2C_LoginRealm: Object, IResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public string GateSessionKey { get; set; }

		[ProtoMember(2)]
		public string GateAddress { get; set; }

	}

	[ResponseType(nameof(G2C_LoginGameGate))]
	[Message(OuterOpcode.C2G_LoginGameGate)]
	[ProtoContract]
	public partial class C2G_LoginGameGate: Object, IRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public string Key { get; set; }

		[ProtoMember(2)]
		public long RoleId { get; set; }

		[ProtoMember(3)]
		public long Account { get; set; }

	}

	[Message(OuterOpcode.G2C_LoginGameGate)]
	[ProtoContract]
	public partial class G2C_LoginGameGate: Object, IResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

// 自己的unit id
		[ProtoMember(1)]
		public long PlayerId { get; set; }

	}

	[ResponseType(nameof(G2C_EnterGame))]
	[Message(OuterOpcode.C2G_EnterGame)]
	[ProtoContract]
	public partial class C2G_EnterGame: Object, IRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public int MapId { get; set; }

		[ProtoMember(2)]
		public long UserID { get; set; }

		[ProtoMember(3)]
		public long AccountId { get; set; }

		[ProtoMember(4)]
		public bool Relink { get; set; }

		[ProtoMember(5)]
		public string DeviceName { get; set; }

		[ProtoMember(6)]
		public int Version { get; set; }

		[ProtoMember(7)]
		public int Platform { get; set; }

		[ProtoMember(8)]
		public int Simulator { get; set; }

		[ProtoMember(9)]
		public int Root { get; set; }

		[ProtoMember(10)]
		public int IsRecharge { get; set; }

		[ProtoMember(11)]
		public string DeviceID { get; set; }

//当前系统设置语言
		[ProtoMember(12)]
		public int CurSystemLanguage { get; set; }

//系统设置的区域
		[ProtoMember(13)]
		public string CurSystemRegionCode { get; set; }

//ip地址对应的区域
		[ProtoMember(14)]
		public string ByIPRegionCode { get; set; }

		[ProtoMember(15)]
		public string UnityVersion { get; set; }

		[ProtoMember(16)]
		public int BigVersion { get; set; }

		[ProtoMember(17)]
		public int PlatformTwo { get; set; }

		[ProtoMember(18)]
		public string OAID { get; set; }

	}

	[Message(OuterOpcode.G2C_EnterGame)]
	[ProtoContract]
	public partial class G2C_EnterGame: Object, IResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

// 自己的unit id
		[ProtoMember(1)]
		public long MyId { get; set; }

		[ProtoMember(2)]
		public int IsPopUp { get; set; }

		[ProtoMember(3)]
		public string PopUpInfo { get; set; }

		[ProtoMember(4)]
		public long AccInfoID { get; set; }

	}

	[Message(OuterOpcode.MoveInfo)]
	[ProtoContract]
	public partial class MoveInfo: Object
	{
		[ProtoMember(1)]
		public List<float> X = new List<float>();

		[ProtoMember(2)]
		public List<float> Y = new List<float>();

		[ProtoMember(3)]
		public List<float> Z = new List<float>();

		[ProtoMember(4)]
		public float A { get; set; }

		[ProtoMember(5)]
		public float B { get; set; }

		[ProtoMember(6)]
		public float C { get; set; }

		[ProtoMember(7)]
		public float W { get; set; }

		[ProtoMember(8)]
		public int TurnSpeed { get; set; }

	}

// 地图服 -> 客户端：技能编辑器位移的独立速度分量，与普通移动叠加，不附加控制状态。
// 同时用于路径广播和单位创建快照；StartTime对应随包坐标已推进到的时刻。
	[Message(OuterOpcode.SkillDisplacementInfo)]
	[ProtoContract]
	public partial class SkillDisplacementInfo: Object
	{
		[ProtoMember(1)]
		public float VelocityX { get; set; }

		[ProtoMember(2)]
		public float VelocityY { get; set; }

		[ProtoMember(3)]
		public float VelocityZ { get; set; }

		[ProtoMember(4)]
		public long StartTime { get; set; }

		[ProtoMember(5)]
		public long EndTime { get; set; }

		[ProtoMember(6)]
		public bool Obstruct { get; set; }

		[ProtoMember(7)]
		public bool AllowDead { get; set; }

	}

//等级 经验 货币 或者不变的数值都放在这。
	[Message(OuterOpcode.RoleInfo)]
	[ProtoContract]
	public partial class RoleInfo: Object
	{
//职业
		[ProtoMember(5)]
		public int Occ { get; set; }

		[ProtoMember(6)]
		public long AccInfoID { get; set; }

		[ProtoMember(7)]
		public string Name { get; set; }

//头像id
		[ProtoMember(8)]
		public int RoleHeadId { get; set; }

//头像框
		[ProtoMember(9)]
		public int RoleHeadFrame { get; set; }

		[ProtoMember(10)]
		public int Sex { get; set; }

		[ProtoMember(11)]
		public int RobotId { get; set; }

// 等级
		[ProtoMember(12)]
		public int Lv { get; set; }

// 经验
		[ProtoMember(14)]
		public long Exp { get; set; }

		[ProtoMember(17)]
		public string UnionName { get; set; }

		[ProtoMember(18)]
		public long UserId { get; set; }

//职业
		[ProtoMember(19)]
		public int OccTwo { get; set; }

		[ProtoMember(20)]
		public int Combat { get; set; }

		[ProtoMember(24)]
		public List<int> MakeTypeList = new List<int>();

		[ProtoMember(25)]
		public List<int> MakeIdList = new List<int>();

		[ProtoMember(26)]
		public List<int> CompleteGuideIds = new List<int>();

		[ProtoMember(27)]
		public long RoleNo { get; set; }

		[ProtoMember(41)]
		public int ServerMailIdCur { get; set; }

		[ProtoMember(43)]
		public List<IntStringPair> GameSettingInfos = new List<IntStringPair>();

		[ProtoMember(50)]
		public long CreateTime { get; set; }

// 各塔通关进度 Key=MapTypeEnum Value=TowerId
		[ProtoMember(51)]
		public List<IntLongPair> TowerIds = new List<IntLongPair>();

// 终身购买数量 Key=LDShop_Goods.Id。不随商店刷新清空。上限见 LDShop_Goods.Limit_Num_Forever。
		[ProtoMember(68)]
		public List<IntLongPair> BuyStoreItemsForever = new List<IntLongPair>();

// 不进背包的持久个人资源（含虚拟道具），KeyId 为原始正数 LDItem.Id，Value 为持有数量。
		[ProtoMember(69)]
		public List<IntLongPair> ExtraCurrencies = new List<IntLongPair>();

// 个性签名
		[ProtoMember(70)]
		public string Sign { get; set; }

// 已拥有头像 Key=LDRoleHead.Id Value=激活时间
		[ProtoMember(71)]
		public List<IntLongPair> RoleHeadIdList = new List<IntLongPair>();

// 已拥有头像框 Key=LDRoleHeadFrame.Id Value=激活时间
		[ProtoMember(72)]
		public List<IntLongPair> RoleHeadFrameList = new List<IntLongPair>();

// 转职次数。0 未转过，首次免费，之后每次消耗 Global_Occupation_Transfer_Comsume
		[ProtoMember(73)]
		public int OccTransferCount { get; set; }

// 各制造类型等级。下标 = LDSkill_Make_Group.Type，0 不用。默认 1，不能超过角色等级
		[ProtoMember(76)]
		public List<int> MakeLevelList = new List<int>();

// 各制造类型经验。下标与 MakeLevel 相同。等级被角色等级卡住时继续累计，上限 20 亿
		[ProtoMember(77)]
		public List<int> MakeExpList = new List<int>();

// 道具累计使用次数 Key=LDItem.Id。不清空。上限见 LDItem.SumUseNum，0 不限制。
		[ProtoMember(78)]
		public List<IntLongPair> ItemUseTimes = new List<IntLongPair>();

// 未完成的新手引导进度，随角色保存并在登录时同步。完成组后从此列表移除。
		[ProtoMember(79)]
		public List<BeginnerGuideProgress> BeginnerGuideProgresses = new List<BeginnerGuideProgress>();

	}

	[Message(OuterOpcode.IntStringPair)]
	[ProtoContract]
	public partial class IntStringPair: Object
	{
		[ProtoMember(1)]
		public int KeyId { get; set; }

		[ProtoMember(2)]
		public string Value { get; set; }

		[ProtoMember(3)]
		public string Value2 { get; set; }

	}

	[Message(OuterOpcode.IntLongPair)]
	[ProtoContract]
	public partial class IntLongPair: Object
	{
		[ProtoMember(1)]
		public int KeyId { get; set; }

		[ProtoMember(2)]
		public long Value { get; set; }

	}

	[Message(OuterOpcode.LongLongPair)]
	[ProtoContract]
	public partial class LongLongPair: Object
	{
		[ProtoMember(1)]
		public long KeyId { get; set; }

		[ProtoMember(2)]
		public long Value { get; set; }

		[ProtoMember(3)]
		public long Value2 { get; set; }

	}

	[Message(OuterOpcode.CreateRoleInfo)]
	[ProtoContract]
	public partial class CreateRoleInfo: Object
	{
		[ProtoMember(2)]
		public long UserID { get; set; }

		[ProtoMember(4)]
		public int PlayerLv { get; set; }

		[ProtoMember(5)]
		public int PlayerOcc { get; set; }

		[ProtoMember(6)]
		public int WeaponId { get; set; }

		[ProtoMember(7)]
		public string PlayerName { get; set; }

		[ProtoMember(8)]
		public int OccTwo { get; set; }

		[ProtoMember(10)]
		public List<int> FashionIds = new List<int>();

		[ProtoMember(11)]
		public int ServerId { get; set; }

		[ProtoMember(12)]
		public int State { get; set; }

		[ProtoMember(13)]
		public long CreateTime { get; set; }

		[ProtoMember(14)]
		public int RobotId { get; set; }

		[ProtoMember(15)]
		public int Sex { get; set; }

		[ProtoMember(16)]
		public long LastLoginTime { get; set; }

		[ProtoMember(17)]
		public int LoginTag { get; set; }

		[ProtoMember(18)]
		public int RoleHeadId { get; set; }

		[ProtoMember(19)]
		public int RoleHeadFrame { get; set; }

		[ProtoMember(20)]
		public long RoleNo { get; set; }

		[ProtoMember(21)]
		public long Cooldown { get; set; }

	}

// 服务端 → 客户端：单位进入视野／创建时的完整快照；普通状态字段随创建下发。
	[Message(OuterOpcode.UnitInfo)]
	[ProtoContract]
	public partial class UnitInfo: Object
	{
		[ProtoMember(1)]
		public long UnitId { get; set; }

		[ProtoMember(2)]
		public int UnitType { get; set; }

		[ProtoMember(3)]
		public int ConfigId { get; set; }

		[ProtoMember(4)]
		public int RoleCamp { get; set; }

		[ProtoMember(5)]
		public int Scene_Creature { get; set; }

		[ProtoMember(6)]
		public float X { get; set; }

		[ProtoMember(7)]
		public float Y { get; set; }

		[ProtoMember(8)]
		public float Z { get; set; }

		[ProtoMember(9)]
		public List<int> Ks = new List<int>();

		[ProtoMember(10)]
		public List<long> Vs = new List<long>();

		[ProtoMember(14)]
		public float ForwardX { get; set; }

		[ProtoMember(15)]
		public float ForwardY { get; set; }

		[ProtoMember(16)]
		public float ForwardZ { get; set; }

		[ProtoMember(17)]
		public MoveInfo MoveInfo { get; set; }

// BUFF 快照：KeyId=BUFF ID，Value=技能ID_施法者名字，Value2=结束时间戳ms_实例层数；每个实例一条。
		[ProtoMember(19)]
		public List<IntStringPair> Buffs = new List<IntStringPair>();

		[ProtoMember(20)]
		public List<SkillInfo> Skills = new List<SkillInfo>();

		[ProtoMember(21)]
		public string UnitName { get; set; }

		[ProtoMember(22)]
		public string MasterName { get; set; }

		[ProtoMember(24)]
		public string UnionName { get; set; }

		[ProtoMember(26)]
		public List<int> FashionEquipList = new List<int>();

		[ProtoMember(27)]
		public int RideConfigId { get; set; }

		[ProtoMember(28)]
		public int WeaponId { get; set; }

		[ProtoMember(29)]
		public int OffHandId { get; set; }

		[ProtoMember(30)]
		public int RideLv { get; set; }

		[ProtoMember(31)]
		public int Sex { get; set; }

		[ProtoMember(32)]
		public int TitleId { get; set; }

		[ProtoMember(33)]
		public long MasterId { get; set; }

		[ProtoMember(34)]
		public long GatherStartTime { get; set; }

		[ProtoMember(35)]
		public int GatherNumber { get; set; }

		[ProtoMember(36)]
		public long GatherLastTime { get; set; }

		[ProtoMember(37)]
		public int GatherCellIndex { get; set; }

		[ProtoMember(38)]
		public int SkillEntityMoveType { get; set; }

		[ProtoMember(39)]
		public long SkillEntityTrackTargetId { get; set; }

		[ProtoMember(40)]
		public long SkillEntityStartTime { get; set; }

		[ProtoMember(41)]
		public int AttackMode { get; set; }

		[ProtoMember(42)]
		public int UnitCellIndex { get; set; }

		[ProtoMember(43)]
		public double SkillEntityMovedDistance { get; set; }

		[ProtoMember(44)]
		public long SkillEntityPositionTime { get; set; }

		[ProtoMember(45)]
		public SkillDisplacementInfo Displacement { get; set; }

	}

	[Message(OuterOpcode.M2C_CreateUnits)]
	[ProtoContract]
	public partial class M2C_CreateUnits: Object, IActorMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(2)]
		public List<UnitInfo> Units = new List<UnitInfo>();

		[ProtoMember(4)]
		public List<DropInfo> Drops = new List<DropInfo>();

		[ProtoMember(5)]
		public List<TeleportInfo> Teleports = new List<TeleportInfo>();

		[ProtoMember(8)]
		public int UpdateAll { get; set; }

	}

	[Message(OuterOpcode.M2C_CreateMyUnit)]
	[ProtoContract]
	public partial class M2C_CreateMyUnit: Object, IActorMessage
	{
		[ProtoMember(1)]
		public UnitInfo Unit { get; set; }

		[ProtoMember(2)]
		public int SceneType { get; set; }

// 地图服 -> 客户端：组队副本光墙全量快照；其他场景不填，用于入场或传送失败回退时恢复状态。
		[ProtoMember(3)]
		public M2C_TeamDungeonMechanismUpdate TeamDungeonMechanisms { get; set; }

	}

	[Message(OuterOpcode.M2C_StartSceneChange)]
	[ProtoContract]
	public partial class M2C_StartSceneChange: Object, IActorMessage
	{
		[ProtoMember(1)]
		public long SceneInstanceId { get; set; }

		[ProtoMember(2)]
		public int SceneType { get; set; }

		[ProtoMember(3)]
		public int ChapterId { get; set; }

		[ProtoMember(4)]
		public int Difficulty { get; set; }

		[ProtoMember(5)]
		public string ParamInfo { get; set; }

	}

	[Message(OuterOpcode.M2C_RemoveUnits)]
	[ProtoContract]
	public partial class M2C_RemoveUnits: Object, IActorMessage
	{
		[ProtoMember(2)]
		public List<long> Units = new List<long>();

	}

	[Message(OuterOpcode.C2M_PathfindingRequest)]
	[ProtoContract]
	public partial class C2M_PathfindingRequest: Object, IActorLocationMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public float X { get; set; }

		[ProtoMember(2)]
		public float Y { get; set; }

		[ProtoMember(3)]
		public float Z { get; set; }

		[ProtoMember(4)]
		public bool YaoGan { get; set; }

		[ProtoMember(5)]
		public long UnitId { get; set; }

		[ProtoMember(6)]
		public int Direction { get; set; }

		[ProtoMember(7)]
		public float Distance { get; set; }

		[ProtoMember(8)]
		public int TaskId { get; set; }

		[ProtoMember(9)]
		public int SpeedRate { get; set; }

		[ProtoMember(10)]
		public int SceneId { get; set; }

	}

///客户端寻路...
	[Message(OuterOpcode.C2M_PathfindingResult)]
	[ProtoContract]
	public partial class C2M_PathfindingResult: Object, IActorLocationMessage
	{
		[ProtoMember(1)]
		public int RpcId { get; set; }

		[ProtoMember(5)]
		public List<float> Xs = new List<float>();

		[ProtoMember(6)]
		public List<float> Ys = new List<float>();

		[ProtoMember(7)]
		public List<float> Zs = new List<float>();

		[ProtoMember(8)]
		public long ServerTime { get; set; }

		[ProtoMember(9)]
		public int SceneId { get; set; }

	}

	[Message(OuterOpcode.M2C_PathfindingResult)]
	[ProtoContract]
	public partial class M2C_PathfindingResult: Object, IActorMessage
	{
		[ProtoMember(1)]
		public long Id { get; set; }

		[ProtoMember(4)]
		public bool YaoGan { get; set; }

		[ProtoMember(5)]
		public List<float> Xs = new List<float>();

		[ProtoMember(6)]
		public List<float> Ys = new List<float>();

		[ProtoMember(7)]
		public List<float> Zs = new List<float>();

		[ProtoMember(8)]
		public float X { get; set; }

		[ProtoMember(9)]
		public float Y { get; set; }

		[ProtoMember(10)]
		public float Z { get; set; }

		[ProtoMember(11)]
		public long ServerTime { get; set; }

		[ProtoMember(12)]
		public int SceneId { get; set; }

	}

	[Message(OuterOpcode.C2M_StopResult)]
	[ProtoContract]
	public partial class C2M_StopResult: Object, IActorLocationMessage
	{
		[ProtoMember(1)]
		public int RpcId { get; set; }

		[ProtoMember(2)]
		public float X { get; set; }

		[ProtoMember(3)]
		public float Y { get; set; }

		[ProtoMember(4)]
		public float Z { get; set; }

	}

	[Message(OuterOpcode.M2C_StopResult)]
	[ProtoContract]
	public partial class M2C_StopResult: Object, IActorMessage
	{
		[ProtoMember(1)]
		public int Error { get; set; }

		[ProtoMember(2)]
		public long Id { get; set; }

		[ProtoMember(3)]
		public float X { get; set; }

		[ProtoMember(4)]
		public float Y { get; set; }

		[ProtoMember(5)]
		public float Z { get; set; }

		[ProtoMember(6)]
		public float A { get; set; }

		[ProtoMember(7)]
		public float B { get; set; }

		[ProtoMember(8)]
		public float C { get; set; }

		[ProtoMember(9)]
		public float W { get; set; }

	}

// 客户端向服务端请求停止本单位移动；技能位移完成由服务端推进，不由此请求上报。
	[Message(OuterOpcode.C2M_Stop)]
	[ProtoContract]
	public partial class C2M_Stop: Object, IActorLocationMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public int StopType { get; set; }

	}

	[Message(OuterOpcode.C2M_StopTest)]
	[ProtoContract]
	public partial class C2M_StopTest: Object, IActorLocationMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

	}

	[Message(OuterOpcode.M2C_PathfindingRequest)]
	[ProtoContract]
	public partial class M2C_PathfindingRequest: Object, IActorMessage
	{
		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long Id { get; set; }

		[ProtoMember(2)]
		public float X { get; set; }

		[ProtoMember(3)]
		public float Y { get; set; }

		[ProtoMember(4)]
		public float Z { get; set; }

		[ProtoMember(5)]
		public List<float> Xs = new List<float>();

		[ProtoMember(6)]
		public List<float> Ys = new List<float>();

		[ProtoMember(7)]
		public List<float> Zs = new List<float>();

		[ProtoMember(8)]
		public int MoveFlags { get; set; }

		[ProtoMember(9)]
		public int SpeedRate { get; set; }

		[ProtoMember(10)]
		public long FaceTargetId { get; set; }

		[ProtoMember(11)]
		public int SceneId { get; set; }

		[ProtoMember(12)]
		public SkillDisplacementInfo Displacement { get; set; }

	}

	[Message(OuterOpcode.M2C_PathfindingListRequest)]
	[ProtoContract]
	public partial class M2C_PathfindingListRequest: Object, IActorMessage
	{
		[ProtoMember(1)]
		public List<M2C_PathfindingRequest> PathList = new List<M2C_PathfindingRequest>();

	}

// 服务端向客户端广播最终位置、朝向；普通类型停止普通移动，技能位移完成类型仅结束位移分量，保留普通移动。
	[Message(OuterOpcode.M2C_Stop)]
	[ProtoContract]
	public partial class M2C_Stop: Object, IActorMessage
	{
		[ProtoMember(1)]
		public int StopType { get; set; }

		[ProtoMember(2)]
		public long Id { get; set; }

		[ProtoMember(3)]
		public float X { get; set; }

		[ProtoMember(4)]
		public float Y { get; set; }

		[ProtoMember(5)]
		public float Z { get; set; }

		[ProtoMember(6)]
		public float A { get; set; }

		[ProtoMember(7)]
		public float B { get; set; }

		[ProtoMember(8)]
		public float C { get; set; }

		[ProtoMember(9)]
		public float W { get; set; }

		[ProtoMember(10)]
		public bool FaceTargetOnArrive { get; set; }

		[ProtoMember(11)]
		public int SkillId { get; set; }

		[ProtoMember(12)]
		public long DisplacementEndTime { get; set; }

	}

	[ResponseType(nameof(G2C_Ping))]
	[Message(OuterOpcode.C2G_Ping)]
	[ProtoContract]
	public partial class C2G_Ping: Object, IRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

	}

	[Message(OuterOpcode.G2C_Ping)]
	[ProtoContract]
	public partial class G2C_Ping: Object, IResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public long Time { get; set; }

	}

	[Message(OuterOpcode.G2C_Test)]
	[ProtoContract]
	public partial class G2C_Test: Object, IMessage
	{
	}

	[ResponseType(nameof(G2C_Reload))]
	[Message(OuterOpcode.C2G_Reload)]
	[ProtoContract]
	public partial class C2G_Reload: Object, IRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public string Account { get; set; }

		[ProtoMember(2)]
		public string Password { get; set; }

		[ProtoMember(3)]
		public int LoadType { get; set; }

		[ProtoMember(4)]
		public string LoadValue { get; set; }

	}

	[Message(OuterOpcode.G2C_Reload)]
	[ProtoContract]
	public partial class G2C_Reload: Object, IResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[ResponseType(nameof(R2C_LoginAccount))]
	[Message(OuterOpcode.C2R_LoginAccount)]
	[ProtoContract]
	public partial class C2R_LoginAccount: Object, IRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public string AccountName { get; set; }

		[ProtoMember(2)]
		public string Password { get; set; }

		[ProtoMember(3)]
		public string Token { get; set; }

		[ProtoMember(4)]
		public int LoginType { get; set; }

		[ProtoMember(5)]
		public bool Relink { get; set; }

		[ProtoMember(7)]
		public int Simulator { get; set; }

		[ProtoMember(11)]
		public string DeviceID { get; set; }

		[ProtoMember(12)]
		public string OAID { get; set; }

		[ProtoMember(13)]
		public string DeviceName { get; set; }

		[ProtoMember(14)]
		public int ServerId { get; set; }

	}

	[Message(OuterOpcode.R2C_LoginAccount)]
	[ProtoContract]
	public partial class R2C_LoginAccount: Object, IResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public string Token { get; set; }

		[ProtoMember(2)]
		public long AccountId { get; set; }

		[ProtoMember(6)]
		public int QueueNumber { get; set; }

		[ProtoMember(7)]
		public string QueueAddres { get; set; }

		[ProtoMember(8)]
		public PlayerInfo PlayerInfo { get; set; }

		[ProtoMember(9)]
		public List<CreateRoleInfo> RoleLists = new List<CreateRoleInfo>();

		[ProtoMember(10)]
		public string TaprepRequest { get; set; }

		[ProtoMember(11)]
		public int ClintFindPath { get; set; }

		[ProtoMember(13)]
		public int TodayCreateRole { get; set; }

		[ProtoMember(14)]
		public int RelinkRecord { get; set; }

		[ProtoMember(15)]
		public int NewRegister { get; set; }

	}

	[Message(OuterOpcode.A2C_Disconnect)]
	[ProtoContract]
	public partial class A2C_Disconnect: Object, IMessage
	{
		[ProtoMember(1)]
		public int Error { get; set; }

	}

	[Message(OuterOpcode.PlayerInfo)]
	[ProtoContract]
	public partial class PlayerInfo: Object
	{
//int32 RealName = 1;	//0 游客 1 已认证
		[ProtoMember(2)]
		public string Name { get; set; }

		[ProtoMember(3)]
		public string IdCardNo { get; set; }

		[ProtoMember(4)]
		public int RealNameReward { get; set; }

		[ProtoMember(5)]
		public List<RechargeInfo> RechargeInfos = new List<RechargeInfo>();

		[ProtoMember(6)]
		public List<IntStringPair> DeleteUserList = new List<IntStringPair>();

		[ProtoMember(7)]
		public List<int> BuChangZone = new List<int>();

		[ProtoMember(8)]
		public string PhoneNumber { get; set; }

		[ProtoMember(9)]
		public List<long> ShareTimes = new List<long>();

		[ProtoMember(10)]
		public string TikTokGuanFuAccount { get; set; }

		[ProtoMember(1)]
		public int RealNameV2 { get; set; }

	}

	[ResponseType(nameof(C2R_TestCall))]
	[Message(OuterOpcode.C2R_TestCall)]
	[ProtoContract]
	public partial class C2R_TestCall: Object, IRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

	}

	[Message(OuterOpcode.R2C_TestResponse)]
	[ProtoContract]
	public partial class R2C_TestResponse: Object, IResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

	}

	[Message(OuterOpcode.ServerItem)]
	[ProtoContract]
	public partial class ServerItem: Object
	{
		[ProtoMember(1)]
		public int ServerId { get; set; }

		[ProtoMember(2)]
		public string ServerIp { get; set; }

		[ProtoMember(3)]
		public string ServerName { get; set; }

		[ProtoMember(4)]
		public long ServerOpenTime { get; set; }

		[ProtoMember(5)]
		public int Show { get; set; }

		[ProtoMember(6)]
		public int New { get; set; }

		[ProtoMember(7)]
		public List<int> PlatformList = new List<int>();

		[ProtoMember(8)]
		public int State { get; set; }

		[ProtoMember(9)]
		public int Tag { get; set; }

		[ProtoMember(10)]
		public int WarZone { get; set; }

		[ProtoMember(11)]
		public string WarZoneName { get; set; }

	}

	[ResponseType(nameof(R2C_ServerList))]
	[Message(OuterOpcode.C2R_ServerList)]
	[ProtoContract]
	public partial class C2R_ServerList: Object, IRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public string Account { get; set; }

		[ProtoMember(1)]
		public int Platform { get; set; }

	}

	[Message(OuterOpcode.R2C_ServerList)]
	[ProtoContract]
	public partial class R2C_ServerList: Object, IResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

		[ProtoMember(2)]
		public List<ServerItem> ServerItems = new List<ServerItem>();

		[ProtoMember(3)]
		public string NoticeVersion { get; set; }

		[ProtoMember(4)]
		public string NoticeText { get; set; }

		[ProtoMember(5)]
		public string NoticeVersion_EN { get; set; }

		[ProtoMember(6)]
		public string NoticeText_EN { get; set; }

		[ProtoMember(7)]
		public string AccountCenterIp { get; set; }

		[ProtoMember(8)]
		public string RealAndGate { get; set; }

		[ProtoMember(9)]
		public int SmsVerifyType { get; set; }

		[ProtoMember(10)]
		public bool ShowNotice { get; set; }

		[ProtoMember(11)]
		public List<CreateRoleInfo> RoleList = new List<CreateRoleInfo>();

		[ProtoMember(12)]
		public List<IntLongPair> ZoneMergeList = new List<IntLongPair>();

	}

	[ResponseType(nameof(Realm2C_SendSmsVerifyCode))]
	[Message(OuterOpcode.C2Realm_SendSmsVerifyCode)]
	[ProtoContract]
	public partial class C2Realm_SendSmsVerifyCode: Object, IRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public string PhoneNumber { get; set; }

	}

	[Message(OuterOpcode.Realm2C_SendSmsVerifyCode)]
	[ProtoContract]
	public partial class Realm2C_SendSmsVerifyCode: Object, IResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

	}

	[ResponseType(nameof(R2C_CheckSmsVerifyCode))]
	[Message(OuterOpcode.C2R_CheckSmsVerifyCode)]
	[ProtoContract]
	public partial class C2R_CheckSmsVerifyCode: Object, IRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public string PhoneNumber { get; set; }

		[ProtoMember(2)]
		public string Code { get; set; }

	}

	[Message(OuterOpcode.R2C_CheckSmsVerifyCode)]
	[ProtoContract]
	public partial class R2C_CheckSmsVerifyCode: Object, IResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

	}

	[Message(OuterOpcode.AttributeRandom)]
	[ProtoContract]
	public partial class AttributeRandom: Object
	{
		[ProtoMember(1)]
		public int AttributeID { get; set; }

		[ProtoMember(2)]
		public long AttributeValueMin { get; set; }

		[ProtoMember(3)]
		public long AttributeValueMax { get; set; }

	}

	[Message(OuterOpcode.AttributeItem)]
	[ProtoContract]
	public partial class AttributeItem: Object
	{
		[ProtoMember(1)]
		public int AttributeID { get; set; }

		[ProtoMember(2)]
		public long AttributeValue { get; set; }

	}

	[ResponseType(nameof(M2C_TestRobotCase))]
	[Message(OuterOpcode.C2M_TestRobotCase)]
	[ProtoContract]
	public partial class C2M_TestRobotCase: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public int N { get; set; }

	}

	[Message(OuterOpcode.M2C_TestRobotCase)]
	[ProtoContract]
	public partial class M2C_TestRobotCase: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public int N { get; set; }

	}

	[ResponseType(nameof(G2C_OffLine))]
	[Message(OuterOpcode.C2G_OffLine)]
	[ProtoContract]
	public partial class C2G_OffLine: Object, IRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int unitId { get; set; }

	}

	[Message(OuterOpcode.G2C_OffLine)]
	[ProtoContract]
	public partial class G2C_OffLine: Object, IResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[ResponseType(nameof(D2C_Test))]
	[Message(OuterOpcode.C2D_Test)]
	[ProtoContract]
	public partial class C2D_Test: Object, IDBCacheActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public string TestMsg { get; set; }

	}

	[Message(OuterOpcode.D2C_Test)]
	[ProtoContract]
	public partial class D2C_Test: Object, IDBCacheActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[Message(OuterOpcode.C2M_GMCommandRequest)]
	[ProtoContract]
	public partial class C2M_GMCommandRequest: Object, IActorLocationMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public string GMMsg { get; set; }

		[ProtoMember(2)]
		public string Account { get; set; }

	}

	[Message(OuterOpcode.BagInfo)]
	[ProtoContract]
	public partial class BagInfo: Object
	{
//int32 RpcId = 90;
//string Name = 91;
		[ProtoMember(1)]
		public long BagInfoID { get; set; }

		[ProtoMember(2)]
		public int ItemID { get; set; }

		[ProtoMember(3)]
		public int ItemNum { get; set; }

		[ProtoMember(5)]
		public int ItemType { get; set; }

		[ProtoMember(6)]
		public int Loc { get; set; }

		[ProtoMember(7)]
		public int Position { get; set; }

		[ProtoMember(8)]
		public List<AttributeItem> BaseAttrList = new List<AttributeItem>();

		[ProtoMember(9)]
		public List<AttributeItem> AppraiseAttrList = new List<AttributeItem>();

		[ProtoMember(10)]
		public int EnhanceLevel { get; set; }

		[ProtoMember(11)]
		public int ItemFlags { get; set; }

		[ProtoMember(12)]
		public bool IsLocked { get; set; }

		[ProtoMember(15)]
		public string GetWay { get; set; }

		[ProtoMember(16)]
		public string MakePlayer { get; set; }

		[ProtoMember(17)]
		public long MakeTime { get; set; }

		[ProtoMember(18)]
		public List<int> GemIdList = new List<int>();

	}

	[Message(OuterOpcode.RechargePro)]
	[ProtoContract]
	public partial class RechargePro: Object
	{
		[ProtoMember(1)]
		public long LastRechargeTime { get; set; }

		[ProtoMember(2)]
		public long TotalRechargeNum { get; set; }

// 已领取过首购额外奖励的 PayId（Activity_1 / LDPay.Id）
		[ProtoMember(3)]
		public List<int> FirstBuyPayIds = new List<int>();

		[ProtoMember(4)]
		public int VipLevel { get; set; }

		[ProtoMember(5)]
		public long VipExp { get; set; }

// 已领取特权福利的 VIP 等级（一次性）
		[ProtoMember(6)]
		public List<int> VipPrivilegeClaimed = new List<int>();

// 已购买特权礼包的 VIP 等级（一次性）
		[ProtoMember(7)]
		public List<int> VipGiftBought = new List<int>();

	}

//通过奖励
// 服务端向客户端返回的标准奖励；配置格式为 类型~ID~数量~状态，多项用 | 分隔。
	[Message(OuterOpcode.RewardItem)]
	[ProtoContract]
	public partial class RewardItem: Object
	{
		[ProtoMember(1)]
		public int ItemID { get; set; }

		[ProtoMember(2)]
		public int ItemNum { get; set; }

		[ProtoMember(3)]
		public int ItemType { get; set; }

		[ProtoMember(4)]
		public int ItemFlags { get; set; }

	}

	[ResponseType(nameof(M2C_GameSettingResponse))]
//游戏设置
	[Message(OuterOpcode.C2M_GameSettingRequest)]
	[ProtoContract]
	public partial class C2M_GameSettingRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public List<IntStringPair> GameSettingInfos = new List<IntStringPair>();

	}

	[Message(OuterOpcode.M2C_GameSettingResponse)]
	[ProtoContract]
	public partial class M2C_GameSettingResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

	}

	[ResponseType(nameof(M2C_ModifyNameResponse))]
//改游戏名
	[Message(OuterOpcode.C2M_ModifyNameRequest)]
	[ProtoContract]
	public partial class C2M_ModifyNameRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public string NewName { get; set; }

	}

	[Message(OuterOpcode.M2C_ModifyNameResponse)]
	[ProtoContract]
	public partial class M2C_ModifyNameResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

	}

// 客户端 -> 排行服：按页签查询排行榜，Scope 决定本服榜或战区榜。
	[ResponseType(nameof(R2C_RankListResponse))]
	[Message(OuterOpcode.C2R_RankListRequest)]
	[ProtoContract]
	public partial class C2R_RankListRequest: Object, IRankActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public int Scope { get; set; }

		[ProtoMember(2)]
		public int BelongId { get; set; }

	}

// 排行服 -> 客户端：返回所请求页签的排行数据，未实现的页签返回成功及空列表。
	[Message(OuterOpcode.R2C_RankListResponse)]
	[ProtoContract]
	public partial class R2C_RankListResponse: Object, IRankActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public List<RankingInfo> RankList = new List<RankingInfo>();

		[ProtoMember(2)]
		public List<UnionListItem> UnionRankList = new List<UnionListItem>();

	}

	[Message(OuterOpcode.RankingInfo)]
	[ProtoContract]
	public partial class RankingInfo: Object
	{
		[ProtoMember(1)]
		public long UserId { get; set; }

		[ProtoMember(2)]
		public string PlayerName { get; set; }

		[ProtoMember(3)]
		public int PlayerLv { get; set; }

		[ProtoMember(4)]
		public long Combat { get; set; }

		[ProtoMember(5)]
		public int Occ { get; set; }

		[ProtoMember(6)]
		public string UnionName { get; set; }

		[ProtoMember(7)]
		public int RoleHeadId { get; set; }

		[ProtoMember(8)]
		public int RoleHeadFrame { get; set; }

	}

	[Message(OuterOpcode.ShopGoodsItem)]
	[ProtoContract]
	public partial class ShopGoodsItem: Object
	{
		[ProtoMember(1)]
		public int ShopGoodId { get; set; }

		[ProtoMember(4)]
		public int ItemNumber { get; set; }

	}

//GM数据
	[ResponseType(nameof(R2C_GMInfoResponse))]
	[Message(OuterOpcode.C2R_GMInfoRequest)]
	[ProtoContract]
	public partial class C2R_GMInfoRequest: Object, IRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public string Account { get; set; }

	}

	[Message(OuterOpcode.R2C_GMInfoResponse)]
	[ProtoContract]
	public partial class R2C_GMInfoResponse: Object, IResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public int OnLineNumber { get; set; }

		[ProtoMember(2)]
		public int OnLineRobot { get; set; }

	}

//GM后台指令
	[ResponseType(nameof(R2C_GMCommonResponse))]
	[Message(OuterOpcode.C2R_GMCommonRequest)]
	[ProtoContract]
	public partial class C2R_GMCommonRequest: Object, IRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public string Account { get; set; }

		[ProtoMember(2)]
		public string Context { get; set; }

	}

	[Message(OuterOpcode.R2C_GMCommonResponse)]
	[ProtoContract]
	public partial class R2C_GMCommonResponse: Object, IResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[ResponseType(nameof(R2C_DBServerInfoResponse))]
	[Message(OuterOpcode.C2R_DBServerInfoRequest)]
	[ProtoContract]
	public partial class C2R_DBServerInfoRequest: Object, IRankActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

	}

	[Message(OuterOpcode.R2C_DBServerInfoResponse)]
	[ProtoContract]
	public partial class R2C_DBServerInfoResponse: Object, IRankActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public ServerInfo ServerInfo { get; set; }

	}

	[ResponseType(nameof(F2C_WatchPlayerResponse))]
	[Message(OuterOpcode.C2F_WatchPlayerRequest)]
	[ProtoContract]
	public partial class C2F_WatchPlayerRequest: Object, IFriendActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long UserId { get; set; }

		[ProtoMember(2)]
		public int WatchType { get; set; }

	}

	[Message(OuterOpcode.F2C_WatchPlayerResponse)]
	[ProtoContract]
	public partial class F2C_WatchPlayerResponse: Object, IFriendActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public string Name { get; set; }

		[ProtoMember(2)]
		public int Lv { get; set; }

		[ProtoMember(3)]
		public int Sex { get; set; }

		[ProtoMember(4)]
		public long TeamId { get; set; }

		[ProtoMember(5)]
		public int Occ { get; set; }

		[ProtoMember(6)]
		public int MainHandId { get; set; }

		[ProtoMember(7)]
		public int OffHandId { get; set; }

		[ProtoMember(16)]
		public int RoleHeadId { get; set; }

		[ProtoMember(17)]
		public int RoleHeadFrame { get; set; }

		[ProtoMember(18)]
		public string UnionName { get; set; }

		[ProtoMember(13)]
		public List<int> FashionIds = new List<int>();

	}

	[Message(OuterOpcode.RechargeInfo)]
	[ProtoContract]
	public partial class RechargeInfo: Object
	{
		[ProtoMember(1)]
		public int Amount { get; set; }

		[ProtoMember(2)]
		public long Time { get; set; }

		[ProtoMember(3)]
		public long UserId { get; set; }

		[ProtoMember(4)]
		public string OrderInfo { get; set; }

		[ProtoMember(5)]
		public int RechargeType { get; set; }

	}

// 服务端向客户端推送游戏通知；维护通知允许确认后提前返回登录，最迟按指定截止时间退出。
	[Message(OuterOpcode.M2C_GameNotice)]
	[ProtoContract]
	public partial class M2C_GameNotice: Object, IActorMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public int UpdateType { get; set; }

		[ProtoMember(2)]
		public string UpdateTypeValue { get; set; }

	}

	[ResponseType(nameof(M2C_ReddotReadResponse))]
	[Message(OuterOpcode.C2M_ReddotReadRequest)]
	[ProtoContract]
	public partial class C2M_ReddotReadRequest: Object, IActorLocationRequest
	{
		[ProtoMember(1)]
		public int RpcId { get; set; }

		[ProtoMember(2)]
		public int ReddotType { get; set; }

	}

	[Message(OuterOpcode.M2C_ReddotReadResponse)]
	[ProtoContract]
	public partial class M2C_ReddotReadResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

// 客户端→当前地图服：开始、推进或回溯新手引导；不发放奖励、不代替业务操作协议。
	[ResponseType(nameof(M2C_GuideUpdateResponse))]
	[Message(OuterOpcode.C2M_GuideUpdateRequest)]
	[ProtoContract]
	public partial class C2M_GuideUpdateRequest: Object, IActorLocationRequest
	{
		[ProtoMember(1)]
		public int RpcId { get; set; }

		[ProtoMember(2)]
		public int GuideId { get; set; }

		[ProtoMember(3)]
		public int GuideStep { get; set; }

		[ProtoMember(4)]
		public long ContextId { get; set; }

	}

// 地图服→客户端：Error=0才应用进度；失败不修改客户端或服务端进度。
	[Message(OuterOpcode.M2C_GuideUpdateResponse)]
	[ProtoContract]
	public partial class M2C_GuideUpdateResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public BeginnerGuideProgress Progress { get; set; }

		[ProtoMember(2)]
		public bool Completed { get; set; }

	}

	[Message(OuterOpcode.ServerInfo)]
	[ProtoContract]
	public partial class ServerInfo: Object
	{
		[ProtoMember(1)]
		public int WorldLv { get; set; }

		[ProtoMember(2)]
		public long ExChangeGold { get; set; }

		[ProtoMember(4)]
		public RankingInfo RankingInfo { get; set; }

		[ProtoMember(5)]
		public int TianQi { get; set; }

		[ProtoMember(6)]
		public bool ShouLieOpen { get; set; }

		[ProtoMember(7)]
		public int ChouKaDropId { get; set; }

		[ProtoMember(9)]
		public int WeeklyIndex { get; set; }

	}

	[ResponseType(nameof(M2C_GemHeChengQuickResponse))]
//宝石一键合成
	[Message(OuterOpcode.C2M_GemHeChengQuickRequest)]
	[ProtoContract]
	public partial class C2M_GemHeChengQuickRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public int LocType { get; set; }

	}

	[Message(OuterOpcode.M2C_GemHeChengQuickResponse)]
	[ProtoContract]
	public partial class M2C_GemHeChengQuickResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[ResponseType(nameof(G2C_ExitGameGate))]
	[Message(OuterOpcode.C2G_ExitGameGate)]
	[ProtoContract]
	public partial class C2G_ExitGameGate: Object, IRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public string Key { get; set; }

		[ProtoMember(2)]
		public long RoleId { get; set; }

		[ProtoMember(3)]
		public long Account { get; set; }

	}

	[Message(OuterOpcode.G2C_ExitGameGate)]
	[ProtoContract]
	public partial class G2C_ExitGameGate: Object, IResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

// 自己的unit id
		[ProtoMember(1)]
		public long PlayerId { get; set; }

	}

// 地图服 -> 本场客户端：双方积分、击杀及全部旗点的完整快照，不受 AOI 限制。
// 玩家正式入场时发送给本人；积分、旗点增删、进度、归属或阵营击杀数变化时广播，Flags 替换客户端旧列表。
	[Message(OuterOpcode.M2C_BattleInfoResult)]
	[ProtoContract]
	public partial class M2C_BattleInfoResult: Object, IActorMessage
	{
		[ProtoMember(1)]
		public long ActorId { get; set; }

		[ProtoMember(2)]
		public long UnitId { get; set; }

		[ProtoMember(3)]
		public int CampKill_1 { get; set; }

		[ProtoMember(4)]
		public int CampKill_2 { get; set; }

		[ProtoMember(5)]
		public int SceneType { get; set; }

		[ProtoMember(6)]
		public List<BattleFlagInfo> Flags = new List<BattleFlagInfo>();

		[ProtoMember(7)]
		public int CampScore_1 { get; set; }

		[ProtoMember(8)]
		public int CampScore_2 { get; set; }

		[ProtoMember(9)]
		public long LeftTimeMs { get; set; }

	}

//试炼副本结束
	[ResponseType(nameof(M2C_TrialDungeonFinishResponse))]
	[Message(OuterOpcode.C2M_TrialDungeonFinishRequest)]
	[ProtoContract]
	public partial class C2M_TrialDungeonFinishRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

	}

	[Message(OuterOpcode.M2C_TrialDungeonFinishResponse)]
	[ProtoContract]
	public partial class M2C_TrialDungeonFinishResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public int CombatResult { get; set; }

	}

//试炼副本开始
	[ResponseType(nameof(M2C_TrialDungeonBeginResponse))]
	[Message(OuterOpcode.C2M_TrialDungeonBeginRequest)]
	[ProtoContract]
	public partial class C2M_TrialDungeonBeginRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

	}

	[Message(OuterOpcode.M2C_TrialDungeonBeginResponse)]
	[ProtoContract]
	public partial class M2C_TrialDungeonBeginResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[ResponseType(nameof(M2C_TowerFightBeginResponse))]
//挑战之地开始战斗
	[Message(OuterOpcode.C2M_TowerFightBeginRequest)]
	[ProtoContract]
	public partial class C2M_TowerFightBeginRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(94)]
		public int SceneType { get; set; }

	}

	[Message(OuterOpcode.M2C_TowerFightBeginResponse)]
	[ProtoContract]
	public partial class M2C_TowerFightBeginResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[ResponseType(nameof(M2C_TowerExitResponse))]
	[Message(OuterOpcode.C2M_TowerExitRequest)]
	[ProtoContract]
	public partial class C2M_TowerExitRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

	}

	[Message(OuterOpcode.M2C_TowerExitResponse)]
	[ProtoContract]
	public partial class M2C_TowerExitResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[ResponseType(nameof(M2C_IOSPayVerifyResponse))]
	[Message(OuterOpcode.C2M_IOSPayVerifyRequest)]
	[ProtoContract]
	public partial class C2M_IOSPayVerifyRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(2)]
		public string payMessage { get; set; }

		[ProtoMember(3)]
		public int RechargeType { get; set; }

	}

	[Message(OuterOpcode.M2C_IOSPayVerifyResponse)]
	[ProtoContract]
	public partial class M2C_IOSPayVerifyResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[ResponseType(nameof(M2C_ShareSucessResponse))]
	[Message(OuterOpcode.C2M_ShareSucessRequest)]
	[ProtoContract]
	public partial class C2M_ShareSucessRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public int ShareType { get; set; }

	}

	[Message(OuterOpcode.M2C_ShareSucessResponse)]
	[ProtoContract]
	public partial class M2C_ShareSucessResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[ResponseType(nameof(M2C_UnitInfoResponse))]
	[Message(OuterOpcode.C2M_UnitInfoRequest)]
	[ProtoContract]
	public partial class C2M_UnitInfoRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long UnitID { get; set; }

	}

	[Message(OuterOpcode.M2C_UnitInfoResponse)]
	[ProtoContract]
	public partial class M2C_UnitInfoResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(6)]
		public List<int> Ks = new List<int>();

		[ProtoMember(7)]
		public List<long> Vs = new List<long>();

	}

	[ResponseType(nameof(R2C_IOSPayVerifyResponse))]
	[Message(OuterOpcode.C2R_IOSPayVerifyRequest)]
	[ProtoContract]
	public partial class C2R_IOSPayVerifyRequest: Object, IRechargeActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long UnitId { get; set; }

		[ProtoMember(2)]
		public string payMessage { get; set; }

		[ProtoMember(3)]
		public string UnitName { get; set; }

		[ProtoMember(4)]
		public int RechargeType { get; set; }

	}

	[Message(OuterOpcode.R2C_IOSPayVerifyResponse)]
	[ProtoContract]
	public partial class R2C_IOSPayVerifyResponse: Object, IRechargeActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[ResponseType(nameof(R2C_PhoneBinging))]
//手机号绑定
	[Message(OuterOpcode.C2R_PhoneBinging)]
	[ProtoContract]
	public partial class C2R_PhoneBinging: Object, IRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public string PhoneNumber { get; set; }

		[ProtoMember(2)]
		public long AccountId { get; set; }

		[ProtoMember(3)]
		public string Account { get; set; }

		[ProtoMember(4)]
		public string Password { get; set; }

	}

	[Message(OuterOpcode.R2C_PhoneBinging)]
	[ProtoContract]
	public partial class R2C_PhoneBinging: Object, IResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[ResponseType(nameof(A2C_ActivityInfoResponse))]
	[Message(OuterOpcode.C2A_ActivityInfoRequest)]
	[ProtoContract]
	public partial class C2A_ActivityInfoRequest: Object, IActivityActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public int ActivityType { get; set; }

	}

	[Message(OuterOpcode.A2C_ActivityInfoResponse)]
	[ProtoContract]
	public partial class A2C_ActivityInfoResponse: Object, IActivityActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public string ActivityContent { get; set; }

	}

//激活称号
	[ResponseType(nameof(M2C_TitleUseResponse))]
	[Message(OuterOpcode.C2M_TitleUseRequest)]
	[ProtoContract]
	public partial class C2M_TitleUseRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public int TitleId { get; set; }

		[ProtoMember(2)]
		public int OperateType { get; set; }

	}

	[Message(OuterOpcode.M2C_TitleUseResponse)]
	[ProtoContract]
	public partial class M2C_TitleUseResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[Message(OuterOpcode.M2C_TitleUpdateResult)]
	[ProtoContract]
	public partial class M2C_TitleUpdateResult: Object, IActorMessage
	{
		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long UnitId { get; set; }

		[ProtoMember(6)]
		public List<IntLongPair> TitleList = new List<IntLongPair>();

	}

//玩家被踢
	[Message(OuterOpcode.M2C_KickPlayerMessage)]
	[ProtoContract]
	public partial class M2C_KickPlayerMessage: Object, IActorMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[ResponseType(nameof(Popularize2C_ListResponse))]
//我的推广列表
	[Message(OuterOpcode.C2Popularize_ListRequest)]
	[ProtoContract]
	public partial class C2Popularize_ListRequest: Object, IPopularizeActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

	}

	[Message(OuterOpcode.Popularize2C_ListResponse)]
	[ProtoContract]
	public partial class Popularize2C_ListResponse: Object, IPopularizeActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

		[ProtoMember(1)]
		public long PopularizeCode { get; set; }

		[ProtoMember(2)]
		public long BePopularizeId { get; set; }

		[ProtoMember(3)]
		public List<PopularizeInfo> MyPopularizeList = new List<PopularizeInfo>();

	}

	[ResponseType(nameof(Popularize2C_RewardResponse))]
//我的推广奖励
	[Message(OuterOpcode.C2Popularize_RewardRequest)]
	[ProtoContract]
	public partial class C2Popularize_RewardRequest: Object, IPopularizeActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

	}

	[Message(OuterOpcode.Popularize2C_RewardResponse)]
	[ProtoContract]
	public partial class Popularize2C_RewardResponse: Object, IPopularizeActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

	}

	[ResponseType(nameof(Popularize2C_PlayerResponse))]
//我推广的玩家
	[Message(OuterOpcode.C2Popularize_PlayerRequest)]
	[ProtoContract]
	public partial class C2Popularize_PlayerRequest: Object, IPopularizeActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long PopularizeId { get; set; }

	}

	[Message(OuterOpcode.Popularize2C_PlayerResponse)]
	[ProtoContract]
	public partial class Popularize2C_PlayerResponse: Object, IPopularizeActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

	}

	[Message(OuterOpcode.PopularizeInfo)]
	[ProtoContract]
	public partial class PopularizeInfo: Object
	{
		[ProtoMember(1)]
		public long UnitId { get; set; }

		[ProtoMember(2)]
		public string Nmae { get; set; }

		[ProtoMember(3)]
		public int Level { get; set; }

		[ProtoMember(4)]
		public List<int> Rewards = new List<int>();

		[ProtoMember(5)]
		public int Occ { get; set; }

		[ProtoMember(6)]
		public int OccTwo { get; set; }

	}

	[ResponseType(nameof(M2C_SerialReardResponse))]
//序列号奖励
	[Message(OuterOpcode.C2M_SerialReardRequest)]
	[ProtoContract]
	public partial class C2M_SerialReardRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public string SerialNumber { get; set; }

	}

	[Message(OuterOpcode.M2C_SerialReardResponse)]
	[ProtoContract]
	public partial class M2C_SerialReardResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(5)]
		public List<RewardItem> ReardList = new List<RewardItem>();

	}

	[ResponseType(nameof(M2C_SoloMatchResponse))]
	[Message(OuterOpcode.C2M_SoloMatchRequest)]
	[ProtoContract]
	public partial class C2M_SoloMatchRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

	}

	[Message(OuterOpcode.M2C_SoloMatchResponse)]
	[ProtoContract]
	public partial class M2C_SoloMatchResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

//solo战绩
	[ResponseType(nameof(S2C_SoloMyInfoResponse))]
	[Message(OuterOpcode.C2S_SoloMyInfoRequest)]
	[ProtoContract]
	public partial class C2S_SoloMyInfoRequest: Object, ISoloActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

	}

	[Message(OuterOpcode.S2C_SoloMyInfoResponse)]
	[ProtoContract]
	public partial class S2C_SoloMyInfoResponse: Object, ISoloActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public long MathTime { get; set; }

		[ProtoMember(2)]
		public int WinTime { get; set; }

		[ProtoMember(3)]
		public int FailTime { get; set; }

		[ProtoMember(4)]
		public List<SoloPlayerResultInfo> SoloPlayerResultInfoList = new List<SoloPlayerResultInfo>();

	}

	[Message(OuterOpcode.M2C_SoloMatchResult)]
	[ProtoContract]
	public partial class M2C_SoloMatchResult: Object, IActorMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public int Result { get; set; }

		[ProtoMember(2)]
		public long FubenId { get; set; }

	}

	[Message(OuterOpcode.M2C_SoloDungeon)]
	[ProtoContract]
	public partial class M2C_SoloDungeon: Object, IActorMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public List<RewardItem> RewardItem = new List<RewardItem>();

		[ProtoMember(2)]
		public int SoloResult { get; set; }

	}

	[Message(OuterOpcode.SoloPlayerResultInfo)]
	[ProtoContract]
	public partial class SoloPlayerResultInfo: Object
	{
		[ProtoMember(1)]
		public long MatchTime { get; set; }

		[ProtoMember(2)]
		public long UnitId { get; set; }

		[ProtoMember(3)]
		public long Combat { get; set; }

		[ProtoMember(4)]
		public string Name { get; set; }

		[ProtoMember(5)]
		public int Occ { get; set; }

		[ProtoMember(6)]
		public int WinNum { get; set; }

		[ProtoMember(7)]
		public int FailNum { get; set; }

	}

	[Message(OuterOpcode.SoloPlayerInfo)]
	[ProtoContract]
	public partial class SoloPlayerInfo: Object
	{
		[ProtoMember(1)]
		public long MatchTime { get; set; }

		[ProtoMember(2)]
		public long UnitId { get; set; }

		[ProtoMember(3)]
		public long Combat { get; set; }

		[ProtoMember(4)]
		public string Name { get; set; }

		[ProtoMember(5)]
		public int Occ { get; set; }

		[ProtoMember(6)]
		public int WinNum { get; set; }

		[ProtoMember(7)]
		public int FailNum { get; set; }

	}

	[Message(OuterOpcode.SoloResultInfo)]
	[ProtoContract]
	public partial class SoloResultInfo: Object
	{
		[ProtoMember(3)]
		public int WinTime { get; set; }

		[ProtoMember(4)]
		public int FailTime { get; set; }

	}

	[Message(OuterOpcode.SoloMatchInfo)]
	[ProtoContract]
	public partial class SoloMatchInfo: Object
	{
		[ProtoMember(1)]
		public long UnitId_1 { get; set; }

		[ProtoMember(2)]
		public long UnitId_2 { get; set; }

		[ProtoMember(3)]
		public long FubenId { get; set; }

	}

	[ResponseType(nameof(M2C_FindNearMonsterResponse))]
	[Message(OuterOpcode.C2M_FindNearMonsterRequest)]
	[ProtoContract]
	public partial class C2M_FindNearMonsterRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

	}

	[Message(OuterOpcode.M2C_FindNearMonsterResponse)]
	[ProtoContract]
	public partial class M2C_FindNearMonsterResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

		[ProtoMember(1)]
		public float x { get; set; }

		[ProtoMember(2)]
		public float y { get; set; }

		[ProtoMember(3)]
		public float z { get; set; }

		[ProtoMember(4)]
		public bool IfFindStatus { get; set; }

		[ProtoMember(5)]
		public long MonsterID { get; set; }

	}

// 客户端 -> 地图服：查询可手动选择的敌对活怪物，半径由 Global_Select_Target_Max_Radius（米）控制。
// 无业务请求参数，使用当前玩家的服务端位置；返回数量由 Global_Select_Target_Repeat_Num 控制。
	[ResponseType(nameof(M2C_GetTargetMonstersResponse))]
	[Message(OuterOpcode.C2M_GetTargetMonstersRequest)]
	[ProtoContract]
	public partial class C2M_GetTargetMonstersRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

	}

// 地图服 -> 客户端：按水平距离从近到远返回候选；同距离按 UnitId 升序，保证静止目标顺序稳定。
	[Message(OuterOpcode.M2C_GetTargetMonstersResponse)]
	[ProtoContract]
	public partial class M2C_GetTargetMonstersResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public List<CombatTargetInfo> Targets = new List<CombatTargetInfo>();

	}

// 服务端查询时刻的怪物身份及位置快照，供客户端选择/轮换目标使用。
	[Message(OuterOpcode.CombatTargetInfo)]
	[ProtoContract]
	public partial class CombatTargetInfo: Object
	{
		[ProtoMember(1)]
		public long UnitId { get; set; }

		[ProtoMember(2)]
		public int ConfigId { get; set; }

		[ProtoMember(3)]
		public float X { get; set; }

		[ProtoMember(4)]
		public float Y { get; set; }

		[ProtoMember(5)]
		public float Z { get; set; }

	}

// 服务端维护的本场参战玩家数据；门派使用职业 ID，排名规则尚未定义。
	[Message(OuterOpcode.BattlePlayerInfo)]
	[ProtoContract]
	public partial class BattlePlayerInfo: Object
	{
		[ProtoMember(1)]
		public long UnitId { get; set; }

		[ProtoMember(2)]
		public string Name { get; set; }

		[ProtoMember(3)]
		public int Occ { get; set; }

		[ProtoMember(4)]
		public int Level { get; set; }

		[ProtoMember(5)]
		public long Damage { get; set; }

		[ProtoMember(6)]
		public long Heal { get; set; }

		[ProtoMember(7)]
		public int KillCount { get; set; }

		[ProtoMember(8)]
		public int DeathCount { get; set; }

		[ProtoMember(9)]
		public long Contribution { get; set; }

		[ProtoMember(10)]
		public int Camp { get; set; }

	}

	[ResponseType(nameof(M2C_BattlePlayersResponse))]
// 客户端 -> 当前地图服：查询自己所在战场实例的全部参战玩家，包含已经离场的玩家；入场沿用 C2M_TransferRequest（Battle，SceneId=40）。
	[Message(OuterOpcode.C2M_BattlePlayersRequest)]
	[ProtoContract]
	public partial class C2M_BattlePlayersRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

	}

// 地图服 -> 请求客户端：返回查询时刻的对战数据快照；仅当前战场玩家可查询，不按 AOI 限制。
	[Message(OuterOpcode.M2C_BattlePlayersResponse)]
	[ProtoContract]
	public partial class M2C_BattlePlayersResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public List<BattlePlayerInfo> Players = new List<BattlePlayerInfo>();

	}

// 服务端按旗点范围内双方存活玩家人数推进；随 M2C_BattleInfoResult 下发，客户端不提交占领结果。
	[Message(OuterOpcode.BattleFlagInfo)]
	[ProtoContract]
	public partial class BattleFlagInfo: Object
	{
		[ProtoMember(1)]
		public long FlagId { get; set; }

		[ProtoMember(2)]
		public int Progress { get; set; }

		[ProtoMember(3)]
		public int Camp { get; set; }

	}

// 属性变化项；用于 M2C_RoleAttributeChangeNotice 的同步列表或直接加成显示列表，不单独发送。
	[Message(OuterOpcode.RoleAttributeChangeInfo)]
	[ProtoContract]
	public partial class RoleAttributeChangeInfo: Object
	{
		[ProtoMember(1)]
		public int AttributeId { get; set; }

		[ProtoMember(2)]
		public long OldValue { get; set; }

		[ProtoMember(3)]
		public long NewValue { get; set; }

	}

// 地图服 -> 角色自己的客户端：静态属性重算后，一包完成一级属性、装备六维加成和战力同步，不再单独发送战力 M2C_RoleDataUpdate。
// 最终属性、直接加成、战力或装备六维加成任一变化即推送；表现层只用DisplayAttributes显示属性飘字，全部不变不推送。
	[Message(OuterOpcode.M2C_RoleAttributeChangeNotice)]
	[ProtoContract]
	public partial class M2C_RoleAttributeChangeNotice: Object, IActorMessage
	{
		[ProtoMember(1)]
		public long UnitId { get; set; }

		[ProtoMember(2)]
		public int OldCombat { get; set; }

		[ProtoMember(3)]
		public int NewCombat { get; set; }

		[ProtoMember(4)]
		public List<RoleAttributeChangeInfo> Attributes = new List<RoleAttributeChangeInfo>();

		[ProtoMember(5)]
		public List<long> EquipPointValues = new List<long>();

		[ProtoMember(6)]
		public int Source { get; set; }

		[ProtoMember(7)]
		public List<RoleAttributeChangeInfo> DisplayAttributes = new List<RoleAttributeChangeInfo>();

	}

	[ResponseType(nameof(R2C_RankTrialListResponse))]
	[Message(OuterOpcode.C2R_RankTrialListRequest)]
	[ProtoContract]
	public partial class C2R_RankTrialListRequest: Object, IRankActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

	}

	[Message(OuterOpcode.R2C_RankTrialListResponse)]
	[ProtoContract]
	public partial class R2C_RankTrialListResponse: Object, IRankActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public List<RankingTrialInfo> RankList = new List<RankingTrialInfo>();

	}

	[ResponseType(nameof(M2C_GMCustomResponse))]
	[Message(OuterOpcode.C2M_GMCustomRequest)]
	[ProtoContract]
	public partial class C2M_GMCustomRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

	}

	[Message(OuterOpcode.M2C_GMCustomResponse)]
	[ProtoContract]
	public partial class M2C_GMCustomResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[ResponseType(nameof(R2C_TikTokVerifyUser))]
	[Message(OuterOpcode.C2R_TikTokVerifyUser)]
	[ProtoContract]
	public partial class C2R_TikTokVerifyUser: Object, IRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public string access_token { get; set; }

		[ProtoMember(2)]
		public string sdk_open_id { get; set; }

		[ProtoMember(3)]
		public int age_type { get; set; }

	}

	[Message(OuterOpcode.R2C_TikTokVerifyUser)]
	[ProtoContract]
	public partial class R2C_TikTokVerifyUser: Object, IResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public string sdk_open_id { get; set; }

		[ProtoMember(2)]
		public int age_type { get; set; }

	}

	[ResponseType(nameof(A2C_QuDaoCheckUserInfor))]
	[Message(OuterOpcode.C2A_QuDaoCheckUserInfor)]
	[ProtoContract]
	public partial class C2A_QuDaoCheckUserInfor: Object, IRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(2)]
		public string token { get; set; }

		[ProtoMember(3)]
		public string uid { get; set; }

		[ProtoMember(4)]
		public string product_code { get; set; }

		[ProtoMember(5)]
		public string channel_code { get; set; }

	}

	[Message(OuterOpcode.A2C_QuDaoCheckUserInfor)]
	[ProtoContract]
	public partial class A2C_QuDaoCheckUserInfor: Object, IResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[ResponseType(nameof(R2C_TapTapAuther))]
	[Message(OuterOpcode.C2R_TapTapAuther)]
	[ProtoContract]
	public partial class C2R_TapTapAuther: Object, IRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public string Account { get; set; }

		[ProtoMember(2)]
		public string Password { get; set; }

		[ProtoMember(3)]
		public int LoginType { get; set; }

		[ProtoMember(4)]
		public int age_type { get; set; }

	}

	[Message(OuterOpcode.R2C_TapTapAuther)]
	[ProtoContract]
	public partial class R2C_TapTapAuther: Object, IResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[Message(OuterOpcode.RankingTrialInfo)]
	[ProtoContract]
	public partial class RankingTrialInfo: Object
	{
		[ProtoMember(1)]
		public long UserId { get; set; }

		[ProtoMember(2)]
		public string PlayerName { get; set; }

		[ProtoMember(3)]
		public int PlayerLv { get; set; }

		[ProtoMember(4)]
		public long Hurt { get; set; }

		[ProtoMember(5)]
		public int Occ { get; set; }

		[ProtoMember(6)]
		public int FubenId { get; set; }

	}

//一键存放
	[ResponseType(nameof(M2C_ItemQuickPutResponse))]
	[Message(OuterOpcode.C2M_ItemQuickPutRequest)]
	[ProtoContract]
	public partial class C2M_ItemQuickPutRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public int HorseId { get; set; }

	}

	[Message(OuterOpcode.M2C_ItemQuickPutResponse)]
	[ProtoContract]
	public partial class M2C_ItemQuickPutResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

	}

	[ResponseType(nameof(M2C_OneChallengeResponse))]
	[Message(OuterOpcode.C2M_OneChallengeRequest)]
	[ProtoContract]
	public partial class C2M_OneChallengeRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public long OtherId { get; set; }

		[ProtoMember(2)]
		public int Operatate { get; set; }

	}

	[Message(OuterOpcode.M2C_OneChallengeResponse)]
	[ProtoContract]
	public partial class M2C_OneChallengeResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

		[ProtoMember(1)]
		public int Operatate { get; set; }

	}

	[Message(OuterOpcode.M2C_OneChallenge)]
	[ProtoContract]
	public partial class M2C_OneChallenge: Object, IActorMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public int Operatate { get; set; }

		[ProtoMember(2)]
		public long OtherId { get; set; }

		[ProtoMember(3)]
		public string OtherName { get; set; }

	}

	[ResponseType(nameof(R2C_TikTokGetOpenId))]
	[Message(OuterOpcode.C2R_TikTokGetOpenId)]
	[ProtoContract]
	public partial class C2R_TikTokGetOpenId: Object, IRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public string AuthCode { get; set; }

		[ProtoMember(2)]
		public string ClientToken { get; set; }

		[ProtoMember(3)]
		public string AccessToken { get; set; }

		[ProtoMember(4)]
		public string OpenId { get; set; }

	}

	[Message(OuterOpcode.R2C_TikTokGetOpenId)]
	[ProtoContract]
	public partial class R2C_TikTokGetOpenId: Object, IResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public int age_type { get; set; }

		[ProtoMember(2)]
		public string sdk_open_id { get; set; }

		[ProtoMember(3)]
		public string access_token { get; set; }

	}

	[ResponseType(nameof(M2C_GetWeChatOACode))]
	[Message(OuterOpcode.C2M_GetWeChatOACode)]
	[ProtoContract]
	public partial class C2M_GetWeChatOACode: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

	}

	[Message(OuterOpcode.M2C_GetWeChatOACode)]
	[ProtoContract]
	public partial class M2C_GetWeChatOACode: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

		[ProtoMember(1)]
		public int Code { get; set; }

	}

//寄售begin####################################################
// 寄售商品快照，由角色逻辑服提交给交易服保存，交易服返回给客户端展示及购买。
	[Message(OuterOpcode.ConsignItemInfo)]
	[ProtoContract]
	public partial class ConsignItemInfo: Object
	{
		[ProtoMember(1)]
		public long Id { get; set; }

		[ProtoMember(2)]
		public long UserId { get; set; }

		[ProtoMember(3)]
		public BagInfo BagInfo { get; set; }

		[ProtoMember(4)]
		public long Price { get; set; }

		[ProtoMember(5)]
		public string PlayerName { get; set; }

		[ProtoMember(6)]
		public string Account { get; set; }

		[ProtoMember(7)]
		public int BelongId { get; set; }

		[ProtoMember(8)]
		public string TargetPlayer { get; set; }

		[ProtoMember(9)]
		public long TargetUserId { get; set; }

		[ProtoMember(10)]
		public long SellTime { get; set; }

		[ProtoMember(11)]
		public int OverTime { get; set; }

	}

	[ResponseType(nameof(M2C_ConsignBuyResponse))]
	[Message(OuterOpcode.C2M_ConsignBuyRequest)]
	[ProtoContract]
	public partial class C2M_ConsignBuyRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public ConsignItemInfo ConsignItemInfo { get; set; }

		[ProtoMember(2)]
		public int BuyNum { get; set; }

	}

	[Message(OuterOpcode.M2C_ConsignBuyResponse)]
	[ProtoContract]
	public partial class M2C_ConsignBuyResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[ResponseType(nameof(M2C_ConsignShangJiaResponse))]
	[Message(OuterOpcode.C2M_ConsignShangJiaRequest)]
	[ProtoContract]
	public partial class C2M_ConsignShangJiaRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public ConsignItemInfo ConsignItemInfo { get; set; }

		[ProtoMember(4)]
		public string TargetPlayer { get; set; }

	}

	[Message(OuterOpcode.M2C_ConsignShangJiaResponse)]
	[ProtoContract]
	public partial class M2C_ConsignShangJiaResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public ConsignItemInfo ConsignItemInfo { get; set; }

	}

// 客户端向寄售服查询购买列表，网关写入当前角色 ID。服务端先过滤不可见商品再分页，每页最多 10 条。
	[ResponseType(nameof(Consign2C_ListResponse))]
	[Message(OuterOpcode.C2Consign_ListRequest)]
	[ProtoContract]
	public partial class C2Consign_ListRequest: Object, IConsignmentRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long UserId { get; set; }

		[ProtoMember(3)]
		public int Page { get; set; }

		[ProtoMember(5)]
		public int BelongId2 { get; set; }

		[ProtoMember(6)]
		public int ListType { get; set; }

	}

	[Message(OuterOpcode.Consign2C_ListResponse)]
	[ProtoContract]
	public partial class Consign2C_ListResponse: Object, IConsignmentResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public List<ConsignItemInfo> ConsignItemInfo = new List<ConsignItemInfo>();

		[ProtoMember(2)]
		public int NextPage { get; set; }

		[ProtoMember(3)]
		public int TotalPage { get; set; }

	}

	[ResponseType(nameof(M2C_ConsignXiaJiaResponse))]
	[Message(OuterOpcode.C2M_ConsignXiaJiaRequest)]
	[ProtoContract]
	public partial class C2M_ConsignXiaJiaRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public int BelongId { get; set; }

		[ProtoMember(2)]
		public long ConsignItemInfoId { get; set; }

	}

	[Message(OuterOpcode.M2C_ConsignXiaJiaResponse)]
	[ProtoContract]
	public partial class M2C_ConsignXiaJiaResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

// 客户端向寄售服定位公开商品，过滤范围与当前角色的购买列表一致。
	[ResponseType(nameof(Consign2C_FindResponse))]
	[Message(OuterOpcode.C2Consign_FindRequest)]
	[ProtoContract]
	public partial class C2Consign_FindRequest: Object, IConsignmentRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public int BelongId { get; set; }

		[ProtoMember(2)]
		public long ConsignItemInfoId { get; set; }

		[ProtoMember(3)]
		public long UserId { get; set; }

	}

	[Message(OuterOpcode.Consign2C_FindResponse)]
	[ProtoContract]
	public partial class Consign2C_FindResponse: Object, IConsignmentResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public int Page { get; set; }

	}

	[ResponseType(nameof(Consign2C_SearchResponse))]
	[Message(OuterOpcode.C2Consign_SearchRequest)]
	[ProtoContract]
	public partial class C2Consign_SearchRequest: Object, IConsignmentRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public int BelongId { get; set; }

		[ProtoMember(2)]
		public int ItemType { get; set; }

		[ProtoMember(3)]
		public int ItemId { get; set; }

	}

	[Message(OuterOpcode.Consign2C_SearchResponse)]
	[ProtoContract]
	public partial class Consign2C_SearchResponse: Object, IConsignmentResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public List<ConsignItemInfo> ConsignItemInfos = new List<ConsignItemInfo>();

	}

// 客户端向交易服查询我的货架，一次返回本人在售和过期暂存的商品。
	[ResponseType(nameof(Consign2C_SelfListResponse))]
	[Message(OuterOpcode.C2Consign_SelfListRequest)]
	[ProtoContract]
	public partial class C2Consign_SelfListRequest: Object, IConsignmentRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long UserId { get; set; }

	}

// 交易服返回本人全部货架商品，客户端按截止时间区分在售和过期。
	[Message(OuterOpcode.Consign2C_SelfListResponse)]
	[ProtoContract]
	public partial class Consign2C_SelfListResponse: Object, IConsignmentResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public List<ConsignItemInfo> ConsignItemInfo = new List<ConsignItemInfo>();

		[ProtoMember(2)]
		public List<ConsignItemInfo> StorageItems = new List<ConsignItemInfo>();

	}

// 求购记录快照，由角色逻辑服提交给交易服保存，并返回给客户端展示；发布时预扣总价。
	[Message(OuterOpcode.ConsignWantBuyInfo)]
	[ProtoContract]
	public partial class ConsignWantBuyInfo: Object
	{
		[ProtoMember(1)]
		public long Id { get; set; }

		[ProtoMember(2)]
		public long UserId { get; set; }

		[ProtoMember(3)]
		public string PlayerName { get; set; }

		[ProtoMember(4)]
		public string Account { get; set; }

		[ProtoMember(5)]
		public int ItemType { get; set; }

		[ProtoMember(6)]
		public int ItemId { get; set; }

		[ProtoMember(7)]
		public int ItemNum { get; set; }

		[ProtoMember(8)]
		public long Price { get; set; }

		[ProtoMember(9)]
		public long Time { get; set; }

	}

	[ResponseType(nameof(Consign2C_WantBuyListResponse))]
	[Message(OuterOpcode.C2Consign_WantBuyListRequest)]
	[ProtoContract]
	public partial class C2Consign_WantBuyListRequest: Object, IConsignmentRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long UserId { get; set; }

		[ProtoMember(2)]
		public int ItemType { get; set; }

		[ProtoMember(3)]
		public int ItemId { get; set; }

	}

	[Message(OuterOpcode.Consign2C_WantBuyListResponse)]
	[ProtoContract]
	public partial class Consign2C_WantBuyListResponse: Object, IConsignmentResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public List<ConsignWantBuyInfo> WantBuyInfo = new List<ConsignWantBuyInfo>();

	}

	[ResponseType(nameof(Consign2C_ItemListResponse))]
	[Message(OuterOpcode.C2Consign_ItemListRequest)]
	[ProtoContract]
	public partial class C2Consign_ItemListRequest: Object, IConsignmentRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public int ItemType { get; set; }

		[ProtoMember(2)]
		public int ItemId { get; set; }

	}

	[Message(OuterOpcode.Consign2C_ItemListResponse)]
	[ProtoContract]
	public partial class Consign2C_ItemListResponse: Object, IConsignmentResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public List<ConsignItemInfo> ConsignList = new List<ConsignItemInfo>();

	}

// 客户端 → 角色逻辑服：发布求购，校验并预扣总价后交由交易服保存，响应返回发布结果。
	[ResponseType(nameof(M2C_ConsignWantBuyAddResponse))]
	[Message(OuterOpcode.C2M_ConsignWantBuyAddRequest)]
	[ProtoContract]
	public partial class C2M_ConsignWantBuyAddRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public int ItemType { get; set; }

		[ProtoMember(2)]
		public int ItemId { get; set; }

		[ProtoMember(3)]
		public int ItemNum { get; set; }

		[ProtoMember(4)]
		public long Price { get; set; }

		[ProtoMember(5)]
		public int Day { get; set; }

	}

	[Message(OuterOpcode.M2C_ConsignWantBuyAddResponse)]
	[ProtoContract]
	public partial class M2C_ConsignWantBuyAddResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public ConsignWantBuyInfo WantBuyInfo { get; set; }

	}

	[ResponseType(nameof(M2C_ConsignWantBuyCancelResponse))]
	[Message(OuterOpcode.C2M_ConsignWantBuyCancelRequest)]
	[ProtoContract]
	public partial class C2M_ConsignWantBuyCancelRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long WantBuyId { get; set; }

	}

	[Message(OuterOpcode.M2C_ConsignWantBuyCancelResponse)]
	[ProtoContract]
	public partial class M2C_ConsignWantBuyCancelResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[ResponseType(nameof(M2C_ConsignWantBuyDealResponse))]
	[Message(OuterOpcode.C2M_ConsignWantBuyDealRequest)]
	[ProtoContract]
	public partial class C2M_ConsignWantBuyDealRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long WantBuyId { get; set; }

		[ProtoMember(2)]
		public int ItemType { get; set; }

		[ProtoMember(3)]
		public int ItemId { get; set; }

		[ProtoMember(4)]
		public long BagInfoID { get; set; }

		[ProtoMember(5)]
		public int SellNum { get; set; }

	}

	[Message(OuterOpcode.M2C_ConsignWantBuyDealResponse)]
	[ProtoContract]
	public partial class M2C_ConsignWantBuyDealResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[ResponseType(nameof(Consign2C_CollectResponse))]
	[Message(OuterOpcode.C2Consign_CollectRequest)]
	[ProtoContract]
	public partial class C2Consign_CollectRequest: Object, IConsignmentRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long UserId { get; set; }

		[ProtoMember(2)]
		public long ConsignItemInfoId { get; set; }

		[ProtoMember(3)]
		public int BelongId { get; set; }

		[ProtoMember(4)]
		public int Collect { get; set; }

	}

	[Message(OuterOpcode.Consign2C_CollectResponse)]
	[ProtoContract]
	public partial class Consign2C_CollectResponse: Object, IConsignmentResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public int Collect { get; set; }

	}

	[ResponseType(nameof(Consign2C_CollectListResponse))]
	[Message(OuterOpcode.C2Consign_CollectListRequest)]
	[ProtoContract]
	public partial class C2Consign_CollectListRequest: Object, IConsignmentRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long UserId { get; set; }

	}

	[Message(OuterOpcode.Consign2C_CollectListResponse)]
	[ProtoContract]
	public partial class Consign2C_CollectListResponse: Object, IConsignmentResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public List<ConsignItemInfo> ConsignItemInfo = new List<ConsignItemInfo>();

	}

// 单笔交易的成交快照；普通寄售和求购成交共用，部分成交每次生成独立记录。
	[Message(OuterOpcode.ConsignRecordInfo)]
	[ProtoContract]
	public partial class ConsignRecordInfo: Object
	{
		[ProtoMember(1)]
		public long Id { get; set; }

		[ProtoMember(2)]
		public long BuyerUserId { get; set; }

		[ProtoMember(3)]
		public string BuyerPlayerName { get; set; }

		[ProtoMember(4)]
		public long SellerUserId { get; set; }

		[ProtoMember(5)]
		public string SellerPlayerName { get; set; }

		[ProtoMember(6)]
		public BagInfo BagInfo { get; set; }

		[ProtoMember(7)]
		public long PurchaseGold { get; set; }

		[ProtoMember(8)]
		public long SellGold { get; set; }

		[ProtoMember(9)]
		public long DealTime { get; set; }

	}

// 客户端 → 角色逻辑服：查询当前登录角色的购买和出售记录，不允许指定他人角色。
	[ResponseType(nameof(M2C_ConsignRecordListResponse))]
	[Message(OuterOpcode.C2M_ConsignRecordListRequest)]
	[ProtoContract]
	public partial class C2M_ConsignRecordListRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

	}

// 角色逻辑服 → 客户端：两个列表分别按成交时间倒序，数量分别受 GlobalValue 1108、1109 限制。
	[Message(OuterOpcode.M2C_ConsignRecordListResponse)]
	[ProtoContract]
	public partial class M2C_ConsignRecordListResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public List<ConsignRecordInfo> PurchaseRecords = new List<ConsignRecordInfo>();

		[ProtoMember(2)]
		public List<ConsignRecordInfo> SellRecords = new List<ConsignRecordInfo>();

	}

//寄售  end####################################################
//合成begin####################################################
// 客户端 → Map：按 Compose_Goods 配方合成一次，Compose_Id 关联 Compose 分类；无需学习。
// 成功扣除配置材料和货币并推送背包/货币变化；产物继承指定主材料交易码，状态3操作成功后转9。
	[ResponseType(nameof(M2C_ComposeGoodsResponse))]
	[Message(OuterOpcode.C2M_ComposeGoodsRequest)]
	[ProtoContract]
	public partial class C2M_ComposeGoodsRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public int Compose_Goods { get; set; }

		[ProtoMember(2)]
		public long BagInfoID { get; set; }

	}

// Map → 客户端：合成结果及实际入包道具；Error=0成功，非0为失败提示码，失败时BagInfos为空。
	[Message(OuterOpcode.M2C_ComposeGoodsResponse)]
	[ProtoContract]
	public partial class M2C_ComposeGoodsResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public List<BagInfo> BagInfos = new List<BagInfo>();

	}

//合成  end####################################################
//制造begin####################################################
	[ResponseType(nameof(M2C_SkillMakeLearnResponse))]
	[Message(OuterOpcode.C2M_SkillMakeLearnRequest)]
	[ProtoContract]
	public partial class C2M_SkillMakeLearnRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public int OperatateType { get; set; }

		[ProtoMember(2)]
		public int SkillMakeType { get; set; }

	}

	[Message(OuterOpcode.M2C_SkillMakeLearnResponse)]
	[ProtoContract]
	public partial class M2C_SkillMakeLearnResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[ResponseType(nameof(M2C_SkillMakeItemsResponse))]
	[Message(OuterOpcode.C2M_SkillMakeItemsRequest)]
	[ProtoContract]
	public partial class C2M_SkillMakeItemsRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public int SkillMakeId { get; set; }

	}

	[Message(OuterOpcode.M2C_SkillMakeItemsResponse)]
	[ProtoContract]
	public partial class M2C_SkillMakeItemsResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public List<int> MakeLevel = new List<int>();

		[ProtoMember(2)]
		public List<int> MakeExp = new List<int>();

		[ProtoMember(3)]
		public List<int> MakeIdList = new List<int>();

	}

//制造  end####################################################
//背包begin####################################################
//背包道具初始化
	[ResponseType(nameof(M2C_BagGetAllItemResponse))]
	[Message(OuterOpcode.C2M_BagGetAllItemRequest)]
	[ProtoContract]
	public partial class C2M_BagGetAllItemRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

	}

	[Message(OuterOpcode.M2C_BagGetAllItemResponse)]
	[ProtoContract]
	public partial class M2C_BagGetAllItemResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

		[ProtoMember(1)]
		public List<BagInfo> BagInfos = new List<BagInfo>();

		[ProtoMember(2)]
		public List<IntLongPair> AddedCellNum = new List<IntLongPair>();

		[ProtoMember(6)]
		public List<FashionInfo> FashionActiveList = new List<FashionInfo>();

		[ProtoMember(7)]
		public List<int> FashionEquipList = new List<int>();

		[ProtoMember(8)]
		public int CangKuNumber { get; set; }

	}

//背包排序
	[ResponseType(nameof(M2C_BagSortResponse))]
	[Message(OuterOpcode.C2M_BagSortRequest)]
	[ProtoContract]
	public partial class C2M_BagSortRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public int ItemLocType { get; set; }

	}

	[Message(OuterOpcode.M2C_BagSortResponse)]
	[ProtoContract]
	public partial class M2C_BagSortResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

	}

// 客户端 -> 地图服：按当前已扩容格数扣个人配置费用，为角色常规背包增加一格。
	[ResponseType(nameof(M2C_BagBuyCellResponse))]
	[Message(OuterOpcode.C2M_BagBuyCellRequest)]
	[ProtoContract]
	public partial class C2M_BagBuyCellRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public int OperateType { get; set; }

	}

	[Message(OuterOpcode.M2C_BagBuyCellResponse)]
	[ProtoContract]
	public partial class M2C_BagBuyCellResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

		[ProtoMember(2)]
		public List<IntLongPair> AddedCellNum = new List<IntLongPair>();

		[ProtoMember(3)]
		public string GetItem { get; set; }

	}

	[ResponseType(nameof(M2C_ItemSellResponse))]
// 客户端 -> 地图服：出售本人背包中 ItemType.Is_Sell=1 的道具；货币 ID 取 Item.Sell_ID，数量按 Item.Sell_Num 乘以 SellNum 发放，装备走 C2M_EquipDecomposeRequest。
	[Message(OuterOpcode.C2M_ItemSellRequest)]
	[ProtoContract]
	public partial class C2M_ItemSellRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

// 原字段 1（OperateType）已停用，编号不再复用。
		[ProtoMember(2)]
		public long OperateBagID { get; set; }

		[ProtoMember(3)]
		public int SellNum { get; set; }

		[ProtoMember(4)]
		public int LocType { get; set; }

	}

// 地图服 -> 客户端：Error=0 表示出售成功；失败不扣物品、不发货币，Error 为 Word_Prompt 提示码。
// 成功后的物品和货币分别通过 M2C_RoleBagUpdate、M2C_RoleDataUpdate 同步。
	[Message(OuterOpcode.M2C_ItemSellResponse)]
	[ProtoContract]
	public partial class M2C_ItemSellResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

// 原字段 1（OperatePar）已停用，编号不再复用。
	}

//道具[装备]更新
	[Message(OuterOpcode.M2C_RoleBagUpdate)]
	[ProtoContract]
	public partial class M2C_RoleBagUpdate: Object, IActorMessage
	{
		[ProtoMember(1)]
		public List<BagInfo> BagInfoAdd = new List<BagInfo>();

		[ProtoMember(2)]
		public List<BagInfo> BagInfoUpdate = new List<BagInfo>();

		[ProtoMember(3)]
		public List<BagInfo> BagInfoDelete = new List<BagInfo>();

	}

	[ResponseType(nameof(M2C_EquipWearResponse))]
	[Message(OuterOpcode.C2M_EquipWearRequest)]
	[ProtoContract]
	public partial class C2M_EquipWearRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public int OperateType { get; set; }

		[ProtoMember(2)]
		public long OperateBagID { get; set; }

		[ProtoMember(3)]
		public string OperatePar { get; set; }

	}

	[Message(OuterOpcode.M2C_EquipWearResponse)]
	[ProtoContract]
	public partial class M2C_EquipWearResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

		[ProtoMember(1)]
		public string OperatePar { get; set; }

	}

	[ResponseType(nameof(M2C_EquipDecomposeResponse))]
// 客户端 -> 地图服：分解本人背包中的装备，已穿戴装备不能分解。
	[Message(OuterOpcode.C2M_EquipDecomposeRequest)]
	[ProtoContract]
	public partial class C2M_EquipDecomposeRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(2)]
		public List<long> OperateBagID = new List<long>();

	}

// 地图服 -> 客户端：装备分解处理结果，Error=0 表示请求处理成功；背包扣除通过 M2C_RoleBagUpdate 同步。
	[Message(OuterOpcode.M2C_EquipDecomposeResponse)]
	[ProtoContract]
	public partial class M2C_EquipDecomposeResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

	}

	[ResponseType(nameof(M2C_ItemMeltingResponse))]
//装备熔炼
	[Message(OuterOpcode.C2M_ItemMeltingRequest)]
	[ProtoContract]
	public partial class C2M_ItemMeltingRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(2)]
		public List<long> OperateBagID = new List<long>();

		[ProtoMember(3)]
		public int MakeType { get; set; }

		[ProtoMember(4)]
		public int Plan { get; set; }

	}

	[Message(OuterOpcode.M2C_ItemMeltingResponse)]
	[ProtoContract]
	public partial class M2C_ItemMeltingResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

	}

	[ResponseType(nameof(M2C_ItemQiangHuaResponse))]
//强化槽位
	[Message(OuterOpcode.C2M_ItemQiangHuaRequest)]
	[ProtoContract]
	public partial class C2M_ItemQiangHuaRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public int WeiZhi { get; set; }

	}

	[Message(OuterOpcode.M2C_ItemQiangHuaResponse)]
	[ProtoContract]
	public partial class M2C_ItemQiangHuaResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

		[ProtoMember(1)]
		public int QiangHuaLevel { get; set; }

	}

	[ResponseType(nameof(M2C_ItemProtectResponse))]
//装备锁定
	[Message(OuterOpcode.C2M_ItemProtectRequest)]
	[ProtoContract]
	public partial class C2M_ItemProtectRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public long OperateBagID { get; set; }

		[ProtoMember(2)]
		public bool IsLocked { get; set; }

	}

	[Message(OuterOpcode.M2C_ItemProtectResponse)]
	[ProtoContract]
	public partial class M2C_ItemProtectResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

	}

	[ResponseType(nameof(M2C_ItemOperateResponse))]
//穿戴装备
	[Message(OuterOpcode.C2M_ItemOperateRequest)]
	[ProtoContract]
	public partial class C2M_ItemOperateRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public int OperateType { get; set; }

		[ProtoMember(2)]
		public long OperateBagID { get; set; }

		[ProtoMember(3)]
		public string OperatePar { get; set; }

	}

	[Message(OuterOpcode.M2C_ItemOperateResponse)]
	[ProtoContract]
	public partial class M2C_ItemOperateResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

		[ProtoMember(1)]
		public string OperatePar { get; set; }

	}

	[ResponseType(nameof(M2C_EquipAppraiseResponse))]
// 客户端 -> 地图服：鉴定本人背包中或已穿戴的装备；首次消耗鉴定符，再次鉴定按 Global_Equip_Appraise_Consume 消耗。
	[Message(OuterOpcode.C2M_EquipAppraiseRequest)]
	[ProtoContract]
	public partial class C2M_EquipAppraiseRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(2)]
		public long OperateItemID { get; set; }

		[ProtoMember(3)]
		public long CostItemId { get; set; }

	}

// 地图服 -> 客户端：Error=0 表示鉴定成功；失败不扣费、不修改装备，背包和货币变化沿用现有同步协议。
	[Message(OuterOpcode.M2C_EquipAppraiseResponse)]
	[ProtoContract]
	public partial class M2C_EquipAppraiseResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

		[ProtoMember(1)]
		public string OperatePar { get; set; }

		[ProtoMember(2)]
		public BagInfo EquipInfo { get; set; }

	}

	[ResponseType(nameof(M2C_ItemUseResponse))]
// 客户端 -> 地图服：使用本人背包中的道具，成功后推送背包变化。
	[Message(OuterOpcode.C2M_ItemUseRequest)]
	[ProtoContract]
	public partial class C2M_ItemUseRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long OperateBagID { get; set; }

		[ProtoMember(2)]
		public string OperatePar { get; set; }

		[ProtoMember(3)]
		public int Loc { get; set; }

		[ProtoMember(4)]
		public int UseNum { get; set; }

	}

// 地图服 -> 客户端：使用结果；失败不扣包裹、不发奖。11/12/13 成功时先入包，溢出奖励通过邮件发送。
	[Message(OuterOpcode.M2C_ItemUseResponse)]
	[ProtoContract]
	public partial class M2C_ItemUseResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

		[ProtoMember(1)]
		public string OperatePar { get; set; }

	}

// 批量使用中的一项；只引用本人当前持有的道具格子，各项可指定不同数量与礼包选项。
	[Message(OuterOpcode.ItemUseInfo)]
	[ProtoContract]
	public partial class ItemUseInfo: Object
	{
		[ProtoMember(1)]
		public long OperateBagID { get; set; }

		[ProtoMember(2)]
		public string OperatePar { get; set; }

		[ProtoMember(3)]
		public int Loc { get; set; }

		[ProtoMember(4)]
		public int UseNum { get; set; }

	}

	[ResponseType(nameof(M2C_ItemBatchUseResponse))]
// 客户端 -> 地图服：按列表顺序使用多个道具格子；能用的使用，不能用的保留并继续下一项。
	[Message(OuterOpcode.C2M_ItemBatchUseRequest)]
	[ProtoContract]
	public partial class C2M_ItemBatchUseRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public List<ItemUseInfo> Items = new List<ItemUseInfo>();

	}

// 地图服 -> 客户端：返回一个错误码，成功项的背包变化由 M2C_RoleBagUpdate 推送；礼包溢出奖励直接发邮件，仍视为成功。
	[Message(OuterOpcode.M2C_ItemBatchUseResponse)]
	[ProtoContract]
	public partial class M2C_ItemBatchUseResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

		[ProtoMember(1)]
		public string OperatePar { get; set; }

	}

	[ResponseType(nameof(M2C_ItemTradeConfirmResponse))]
// 客户端 -> 地图服：显式将本人整格道具状态3改为9。取消确认不发送。
// 客户端主动弹窗确认后调用本协议；收到成功回包后再发送原业务请求。服务端推送整格状态变化。
	[Message(OuterOpcode.C2M_ItemTradeConfirmRequest)]
	[ProtoContract]
	public partial class C2M_ItemTradeConfirmRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long BagInfoID { get; set; }

		[ProtoMember(2)]
		public int Loc { get; set; }

	}

// 地图服 -> 客户端：确认结果；成功同时推送 M2C_RoleBagUpdate，不再允许副本交易。
	[Message(OuterOpcode.M2C_ItemTradeConfirmResponse)]
	[ProtoContract]
	public partial class M2C_ItemTradeConfirmResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

	}

	[ResponseType(nameof(M2C_ItemOperateGemResponse))]
	[Message(OuterOpcode.C2M_ItemOperateGemRequest)]
	[ProtoContract]
	public partial class C2M_ItemOperateGemRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public int OperateType { get; set; }

		[ProtoMember(2)]
		public long OperateBagID { get; set; }

		[ProtoMember(3)]
		public string OperatePar { get; set; }

	}

	[Message(OuterOpcode.M2C_ItemOperateGemResponse)]
	[ProtoContract]
	public partial class M2C_ItemOperateGemResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

		[ProtoMember(1)]
		public string OperatePar { get; set; }

	}

	[ResponseType(nameof(M2C_ItemSplitResponse))]
	[Message(OuterOpcode.C2M_ItemSplitRequest)]
	[ProtoContract]
	public partial class C2M_ItemSplitRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public int OperateType { get; set; }

		[ProtoMember(2)]
		public long OperateBagID { get; set; }

		[ProtoMember(3)]
		public string OperatePar { get; set; }

	}

	[Message(OuterOpcode.M2C_ItemSplitResponse)]
	[ProtoContract]
	public partial class M2C_ItemSplitResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

		[ProtoMember(1)]
		public string OperatePar { get; set; }

	}

	[ResponseType(nameof(M2C_ItemDestoryResponse))]
//销毁装备
	[Message(OuterOpcode.C2M_ItemDestoryRequest)]
	[ProtoContract]
	public partial class C2M_ItemDestoryRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public int OperateType { get; set; }

		[ProtoMember(2)]
		public long OperateBagID { get; set; }

	}

	[Message(OuterOpcode.M2C_ItemDestoryResponse)]
	[ProtoContract]
	public partial class M2C_ItemDestoryResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

//一键取出
	[ResponseType(nameof(M2C_TakeOutAllResponse))]
	[Message(OuterOpcode.C2M_TakeOutAllRequest)]
	[ProtoContract]
	public partial class C2M_TakeOutAllRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public int HorseId { get; set; }

	}

	[Message(OuterOpcode.M2C_TakeOutAllResponse)]
	[ProtoContract]
	public partial class M2C_TakeOutAllResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

	}

	[ResponseType(nameof(M2C_ItemOneSellResponse))]
//一键盘出售
	[Message(OuterOpcode.C2M_ItemOneSellRequest)]
	[ProtoContract]
	public partial class C2M_ItemOneSellRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public int OperateType { get; set; }

		[ProtoMember(2)]
		public List<long> BagInfoIds = new List<long>();

	}

	[Message(OuterOpcode.M2C_ItemOneSellResponse)]
	[ProtoContract]
	public partial class M2C_ItemOneSellResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

	}

//背包  end####################################################
//商店begin####################################################
//获取商品列表（Type1 2/3 个人随机货架在 Map；Type9 全服经 M2A_GoldShopList 到 Activity）
	[ResponseType(nameof(M2C_ShopListResponse))]
	[Message(OuterOpcode.C2M_ShopListRequest)]
	[ProtoContract]
	public partial class C2M_ShopListRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public int ShopId { get; set; }

	}

	[Message(OuterOpcode.M2C_ShopListResponse)]
	[ProtoContract]
	public partial class M2C_ShopListResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public List<ShopGoodsItem> ShopGoodsItems = new List<ShopGoodsItem>();

	}

	[ResponseType(nameof(M2C_ShopBuyResponse))]
//商店购买
	[Message(OuterOpcode.C2M_ShopBuyRequest)]
	[ProtoContract]
	public partial class C2M_ShopBuyRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public int ShopId { get; set; }

		[ProtoMember(2)]
		public int ShopGoodsID { get; set; }

		[ProtoMember(3)]
		public int BuyNumber { get; set; }

	}

	[Message(OuterOpcode.M2C_ShopBuyResponse)]
	[ProtoContract]
	public partial class M2C_ShopBuyResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

	}

//商店  end####################################################
//活动  end####################################################
//活动信息
	[ResponseType(nameof(M2C_ActivityInfoResponse))]
	[Message(OuterOpcode.C2M_ActivityInfoRequest)]
	[ProtoContract]
	public partial class C2M_ActivityInfoRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

	}

	[Message(OuterOpcode.M2C_ActivityInfoResponse)]
	[ProtoContract]
	public partial class M2C_ActivityInfoResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public ActivityInfo ActivityInfo { get; set; }

		[ProtoMember(2)]
		public List<int> ActivityReceiveIds = new List<int>();

	}

	[Message(OuterOpcode.ActivityInfo)]
	[ProtoContract]
	public partial class ActivityInfo: Object
	{
		[ProtoMember(1)]
		public int SignInLoginDays { get; set; }

		[ProtoMember(2)]
		public int SignInReceivedId { get; set; }

	}

// ========== 每日签到 Activity_Sign_In（ActivityId=101）==========
	[ResponseType(nameof(M2C_ActivitySignInListResponse))]
	[Message(OuterOpcode.C2M_ActivitySignInListRequest)]
	[ProtoContract]
	public partial class C2M_ActivitySignInListRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public int ActivityId { get; set; }

	}

	[Message(OuterOpcode.M2C_ActivitySignInListResponse)]
	[ProtoContract]
	public partial class M2C_ActivitySignInListResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public List<int> SignInIds = new List<int>();

		[ProtoMember(2)]
		public int SignInLoginDays { get; set; }

		[ProtoMember(3)]
		public int SignInReceivedId { get; set; }

	}

// 在线日清：活动信息推送（签到登录天数等）
	[Message(OuterOpcode.M2C_ActivityInfoUpdate)]
	[ProtoContract]
	public partial class M2C_ActivityInfoUpdate: Object, IActorMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public ActivityInfo ActivityInfo { get; set; }

	}

	[ResponseType(nameof(M2C_ActivitySignInReceiveResponse))]
	[Message(OuterOpcode.C2M_ActivitySignInReceiveRequest)]
	[ProtoContract]
	public partial class C2M_ActivitySignInReceiveRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public int ActivityId { get; set; }

		[ProtoMember(2)]
		public int SignInId { get; set; }

	}

	[Message(OuterOpcode.M2C_ActivitySignInReceiveResponse)]
	[ProtoContract]
	public partial class M2C_ActivitySignInReceiveResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(2)]
		public int SignInLoginDays { get; set; }

		[ProtoMember(3)]
		public int SignInReceivedId { get; set; }

	}

// 客户端 -> 当前角色所在地图服：领取活动奖励；全区通用兑换码每个角色每个 ID 仅可领取一次
	[ResponseType(nameof(M2C_ActivityReceiveResponse))]
	[Message(OuterOpcode.C2M_ActivityReceiveRequest)]
	[ProtoContract]
	public partial class C2M_ActivityReceiveRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public int ActivityType { get; set; }

		[ProtoMember(2)]
		public int ActivityId { get; set; }

	}

// 地图服 -> 客户端：活动奖励领取结果；成功时奖励已入包，失败时奖励列表为空且不记录领取
	[Message(OuterOpcode.M2C_ActivityReceiveResponse)]
	[ProtoContract]
	public partial class M2C_ActivityReceiveResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public List<RewardItem> ReardList = new List<RewardItem>();

	}

	[Message(OuterOpcode.TokenRecvive)]
	[ProtoContract]
	public partial class TokenRecvive: Object
	{
		[ProtoMember(1)]
		public int ActivityId { get; set; }

		[ProtoMember(2)]
		public int ReceiveIndex { get; set; }

	}

//活动  end####################################################
//玩家杂项（只推自己）
	[Message(OuterOpcode.RoleContextPro)]
	[ProtoContract]
	public partial class RoleContextPro: Object
	{
		[ProtoMember(1)]
		public long UnionIdLeaveTime { get; set; }

		[ProtoMember(2)]
		public int RefuseUnionInvite { get; set; }

		[ProtoMember(3)]
		public long LastTeamDungeonInstanceId { get; set; }

	}

	[Message(OuterOpcode.M2C_RoleContextUpdate)]
	[ProtoContract]
	public partial class M2C_RoleContextUpdate: Object, IActorMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public RoleContextPro RoleContext { get; set; }

	}

//Pet start####################################################
	[ResponseType(nameof(M2C_PetList))]
	[Message(OuterOpcode.C2M_PetList)]
	[ProtoContract]
	public partial class C2M_PetList: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

	}

	[Message(OuterOpcode.M2C_PetList)]
	[ProtoContract]
	public partial class M2C_PetList: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

		[ProtoMember(1)]
		public List<PetInfo> PetInfos = new List<PetInfo>();

		[ProtoMember(2)]
		public long FightPetId { get; set; }

		[ProtoMember(4)]
		public List<long> PetFormations = new List<long>();

	}

//宠物列表增量：获得/取出/分解等
	[Message(OuterOpcode.M2C_PetListUpdate)]
	[ProtoContract]
	public partial class M2C_PetListUpdate: Object, IActorMessage
	{
		[ProtoMember(1)]
		public List<PetInfo> PetInfoAdd = new List<PetInfo>();

		[ProtoMember(2)]
		public List<PetInfo> PetInfoUpdate = new List<PetInfo>();

		[ProtoMember(3)]
		public List<PetInfo> PetInfoDelete = new List<PetInfo>();

		[ProtoMember(4)]
		public int GetWay { get; set; }

	}

	[Message(OuterOpcode.M2C_PetDataUpdate)]
	[ProtoContract]
	public partial class M2C_PetDataUpdate: Object, IActorMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public long PetId { get; set; }

		[ProtoMember(2)]
		public int UpdateType { get; set; }

		[ProtoMember(3)]
		public string UpdateTypeValue { get; set; }

	}

	[Message(OuterOpcode.M2C_PetDataBroadcast)]
	[ProtoContract]
	public partial class M2C_PetDataBroadcast: Object, IActorMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public long PetId { get; set; }

		[ProtoMember(2)]
		public int UpdateType { get; set; }

		[ProtoMember(3)]
		public string UpdateTypeValue { get; set; }

		[ProtoMember(4)]
		public long UnitId { get; set; }

	}

	[ResponseType(nameof(M2C_PetEquipResponse))]
//宠物装备
	[Message(OuterOpcode.C2M_PetEquipRequest)]
	[ProtoContract]
	public partial class C2M_PetEquipRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public long PetInfoId { get; set; }

		[ProtoMember(2)]
		public long BagInfoId { get; set; }

		[ProtoMember(4)]
		public int OperateType { get; set; }

	}

	[Message(OuterOpcode.M2C_PetEquipResponse)]
	[ProtoContract]
	public partial class M2C_PetEquipResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

		[ProtoMember(1)]
		public PetInfo PetInfo { get; set; }

	}

	[Message(OuterOpcode.PetFubenInfo)]
	[ProtoContract]
	public partial class PetFubenInfo: Object
	{
		[ProtoMember(1)]
		public int PetFubenId { get; set; }

		[ProtoMember(2)]
		public int Star { get; set; }

		[ProtoMember(3)]
		public int Reward { get; set; }

	}

	[ResponseType(nameof(M2C_PetBestExchangeResponse))]
//神兽兑换。服务端在神兽里随机一只，可重复获得。消耗读 Global_Pet_Best_Exchange
	[Message(OuterOpcode.C2M_PetBestExchangeRequest)]
	[ProtoContract]
	public partial class C2M_PetBestExchangeRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

	}

	[Message(OuterOpcode.M2C_PetBestExchangeResponse)]
	[ProtoContract]
	public partial class M2C_PetBestExchangeResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

		[ProtoMember(1)]
		public PetInfo PetInfo { get; set; }

	}

	[ResponseType(nameof(M2C_PetBestConvertResponse))]
//神兽转换。消耗读 Pet_Star.Best_Convert，按神兽 Star 取
	[Message(OuterOpcode.C2M_PetBestConvertRequest)]
	[ProtoContract]
	public partial class C2M_PetBestConvertRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public long PetInfoId { get; set; }

		[ProtoMember(2)]
		public int TargetConfigId { get; set; }

	}

	[Message(OuterOpcode.M2C_PetBestConvertResponse)]
	[ProtoContract]
	public partial class M2C_PetBestConvertResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

		[ProtoMember(1)]
		public PetInfo PetInfo { get; set; }

	}

	[ResponseType(nameof(M2C_PetFormationSet))]
//宠物出战设置  [宠物战斗副本可能用上]
	[Message(OuterOpcode.C2M_PetFormationSet)]
	[ProtoContract]
	public partial class C2M_PetFormationSet: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public int Index { get; set; }

		[ProtoMember(2)]
		public long PetId { get; set; }

		[ProtoMember(3)]
		public int OperateType { get; set; }

		[ProtoMember(4)]
		public int SceneType { get; set; }

		[ProtoMember(5)]
		public List<long> PetFormat = new List<long>();

		[ProtoMember(6)]
		public List<long> PetPosition = new List<long>();

	}

	[Message(OuterOpcode.M2C_PetFormationSet)]
	[ProtoContract]
	public partial class M2C_PetFormationSet: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

	}

	[ResponseType(nameof(M2C_PetRName))]
//宠物改名
	[Message(OuterOpcode.C2M_PetRName)]
	[ProtoContract]
	public partial class C2M_PetRName: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public long PetInfoId { get; set; }

		[ProtoMember(2)]
		public string PetName { get; set; }

	}

	[Message(OuterOpcode.M2C_PetRName)]
	[ProtoContract]
	public partial class M2C_PetRName: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

	}

	[ResponseType(nameof(M2C_PetFight))]
//宠物出战[1出战 0休息]
	[Message(OuterOpcode.C2M_PetFight)]
	[ProtoContract]
	public partial class C2M_PetFight: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public long PetInfoId { get; set; }

		[ProtoMember(2)]
		public int PetStatus { get; set; }

	}

	[Message(OuterOpcode.M2C_PetFight)]
	[ProtoContract]
	public partial class M2C_PetFight: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

	}

	[ResponseType(nameof(M2C_PetFenjie))]
//宠物分解
	[Message(OuterOpcode.C2M_PetFenjie)]
	[ProtoContract]
	public partial class C2M_PetFenjie: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public long PetInfoId { get; set; }

	}

	[Message(OuterOpcode.M2C_PetFenjie)]
	[ProtoContract]
	public partial class M2C_PetFenjie: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

	}

	[ResponseType(nameof(M2C_PetHeCheng))]
// 宠物合成 [1合2 2合3]
// Pet表备注：同种同星的宠物合成，增加星级；合成时只要有异化则结果必异化；合体前对副宠进行重置，把药退出来
// 合成后上限 = 主宠 + 读表提升值；合成后当前值 = 主宠值 + rand(副宠当前值/上限值, 1) * 提升上限
	[Message(OuterOpcode.C2M_PetHeCheng)]
	[ProtoContract]
	public partial class C2M_PetHeCheng: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public long PetInfoId1 { get; set; }

		[ProtoMember(2)]
		public long PetInfoId2 { get; set; }

	}

	[Message(OuterOpcode.M2C_PetHeCheng)]
	[ProtoContract]
	public partial class M2C_PetHeCheng: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

		[ProtoMember(1)]
		public PetInfo PetInfo { get; set; }

		[ProtoMember(2)]
		public long DeletePetInfoId { get; set; }

	}

	[ResponseType(nameof(M2C_PetCultivate))]
// 培养。只收 ItemType 38。38 的 Param3：0 加当前 F，1 加上限 G；Param4：0 全部，1 随机。不写 XiLianResult，不需要保存。洗练 35 走 C2M_PetRefined
	[Message(OuterOpcode.C2M_PetCultivate)]
	[ProtoContract]
	public partial class C2M_PetCultivate: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public long PetInfoId { get; set; }

		[ProtoMember(2)]
		public long BagInfoID { get; set; }

		[ProtoMember(3)]
		public int CostItemNum { get; set; }

	}

	[Message(OuterOpcode.M2C_PetCultivate)]
	[ProtoContract]
	public partial class M2C_PetCultivate: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

		[ProtoMember(1)]
		public PetInfo PetInfo { get; set; }

		[ProtoMember(2)]
		public PetRefinedResult XiLianResult { get; set; }

	}

// 单条资质运行时。A/B/C 读 LDPet.Aptitude_n（A初始最低值 B最低值上限 C最高值），不入库
// 初始化：D=A，E=A~C 随机
// 洗练：有概率增加 D（达到 B 不再增加），E=D~C 随机
// 资质丹（ItemType=38）：Param3=0 记 F，Param3=1 记 G；吃过记 PetInfo.EatItems
// F 全额累加可溢出，E+F >= C+G 后不能再吃 F 类；G 类只受 LDItem.SumUseNum 次数限制
// 最终值由 E+F 派生；面板显示 min(E+F, C+G)
// 异化效果二：A|B|C 用 LDPet.Aptitude_Add_Change 叠在配置上算，不另存
// 合成后上限=主宠+LDPet.Aptitude_Add_Star；合成后当前值=主宠值+rand(副宠当前/上限,1)*提升上限
	[Message(OuterOpcode.PetAptitudeInfo)]
	[ProtoContract]
	public partial class PetAptitudeInfo: Object
	{
		[ProtoMember(1)]
		public int D { get; set; }

		[ProtoMember(2)]
		public int E { get; set; }

		[ProtoMember(3)]
		public int F { get; set; }

		[ProtoMember(4)]
		public int G { get; set; }

// 字段 5 已废弃（原 Z=最终值，由 E+F 派生并显示封顶 C+G），勿复用
	}

	[Message(OuterOpcode.PetInfo)]
	[ProtoContract]
	public partial class PetInfo: Object
	{
		[ProtoMember(1)]
		public long Id { get; set; }

		[ProtoMember(2)]
		public int PetStatus { get; set; }

		[ProtoMember(3)]
		public int ConfigId { get; set; }

		[ProtoMember(4)]
		public int PetLv { get; set; }

		[ProtoMember(5)]
		public int Star { get; set; }

		[ProtoMember(7)]
		public int PetExp { get; set; }

		[ProtoMember(8)]
		public string PetName { get; set; }

// 字段 10、11 已废弃（原手动加点剩余点数、已分配点数），勿复用；六维点数由等级和有效资质计算。
		[ProtoMember(13)]
		public PetAptitudeInfo Aptitude_1 { get; set; }

		[ProtoMember(14)]
		public PetAptitudeInfo Aptitude_2 { get; set; }

		[ProtoMember(15)]
		public PetAptitudeInfo Aptitude_3 { get; set; }

		[ProtoMember(16)]
		public PetAptitudeInfo Aptitude_4 { get; set; }

		[ProtoMember(17)]
		public PetAptitudeInfo Aptitude_5 { get; set; }

		[ProtoMember(18)]
		public PetAptitudeInfo Aptitude_6 { get; set; }

// Pet表备注：固定技能1：3个先天技能（直接拥有）读 LDPet.Skill，不入库。固定技能2：1个异化技能（显示，异化后才激活）读 LDPet.Skill_Change。神兽默认异化；普通宠出生不异化。异化后洗练保持不退回
		[ProtoMember(19)]
		public int IfChange { get; set; }

// Pet表备注：打书/洗练技能才入库。洗练时，会同时随机 槽位 和 A。结果在 XiLianResult，保存后才覆盖
		[ProtoMember(22)]
		public int Skill_Extra_Position_Num { get; set; }

		[ProtoMember(23)]
		public List<int> Skill_Extra_A = new List<int>();

		[ProtoMember(24)]
		public List<int> Skill_Extra_B = new List<int>();

		[ProtoMember(25)]
		public List<RewardItem> EatItems = new List<RewardItem>();

		[ProtoMember(30)]
		public List<int> Ks = new List<int>();

		[ProtoMember(31)]
		public List<long> Vs = new List<long>();

		[ProtoMember(32)]
		public PetRefinedResult XiLianResult { get; set; }

		[ProtoMember(33)]
		public string PlayerName { get; set; }

	}

	[ResponseType(nameof(R2C_RankPetListResponse))]
	[Message(OuterOpcode.C2R_RankPetListRequest)]
	[ProtoContract]
	public partial class C2R_RankPetListRequest: Object, IRankActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(94)]
		public long UserId { get; set; }

	}

	[Message(OuterOpcode.R2C_RankPetListResponse)]
	[ProtoContract]
	public partial class R2C_RankPetListResponse: Object, IRankActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public int LeftCombatTime { get; set; }

		[ProtoMember(2)]
		public List<RankPetInfo> RankPetList = new List<RankPetInfo>();

		[ProtoMember(3)]
		public long RankNumber { get; set; }

	}

	[Message(OuterOpcode.RankPetInfo)]
	[ProtoContract]
	public partial class RankPetInfo: Object
	{
		[ProtoMember(1)]
		public long UserId { get; set; }

		[ProtoMember(2)]
		public string PlayerName { get; set; }

		[ProtoMember(3)]
		public string TeamName { get; set; }

		[ProtoMember(4)]
		public int RankId { get; set; }

		[ProtoMember(5)]
		public List<int> PetConfigId = new List<int>();

		[ProtoMember(6)]
		public List<long> PetUId = new List<long>();

	}

	[ResponseType(nameof(M2C_PetFubenBeginResponse))]
//宠物副本开始战斗
	[Message(OuterOpcode.C2M_PetFubenBeginRequest)]
	[ProtoContract]
	public partial class C2M_PetFubenBeginRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

	}

	[Message(OuterOpcode.M2C_PetFubenBeginResponse)]
	[ProtoContract]
	public partial class M2C_PetFubenBeginResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

//宠物副本结束战斗
	[Message(OuterOpcode.C2M_PetFubenOverRequest)]
	[ProtoContract]
	public partial class C2M_PetFubenOverRequest: Object, IActorLocationMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

	}

	[ResponseType(nameof(M2C_PetFubenRewardResponse))]
//宠物副本星级奖励
	[Message(OuterOpcode.C2M_PetFubenRewardRequest)]
	[ProtoContract]
	public partial class C2M_PetFubenRewardRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

	}

	[Message(OuterOpcode.M2C_PetFubenRewardResponse)]
	[ProtoContract]
	public partial class M2C_PetFubenRewardResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[ResponseType(nameof(F2C_WatchPetResponse))]
	[Message(OuterOpcode.C2F_WatchPetRequest)]
	[ProtoContract]
	public partial class C2F_WatchPetRequest: Object, IFriendActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long UnitID { get; set; }

		[ProtoMember(2)]
		public long PetId { get; set; }

	}

	[Message(OuterOpcode.F2C_WatchPetResponse)]
	[ProtoContract]
	public partial class F2C_WatchPetResponse: Object, IFriendActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(7)]
		public PetInfo PetInfos { get; set; }

		[ProtoMember(9)]
		public List<int> Ks = new List<int>();

		[ProtoMember(10)]
		public List<long> Vs = new List<long>();

	}

//Pet   end####################################################
//Mount start####################################################
// 坐骑实例。资质结构复用 PetAptitudeInfo（D最低 E当前 F强化 G上限）
// 表 LDMount.Aptitude_1~6：长度为1时 D=E=该值；长度为3时按宠物 A/B/C 初始化
	[Message(OuterOpcode.MountInfo)]
	[ProtoContract]
	public partial class MountInfo: Object
	{
		[ProtoMember(1)]
		public long Id { get; set; }

		[ProtoMember(2)]
		public int Status { get; set; }

		[ProtoMember(3)]
		public int ConfigId { get; set; }

		[ProtoMember(4)]
		public int MountLv { get; set; }

		[ProtoMember(5)]
		public int MountExp { get; set; }

		[ProtoMember(6)]
		public string MountName { get; set; }

		[ProtoMember(10)]
		public int AddPropretyNum { get; set; }

		[ProtoMember(11)]
		public List<int> AddPropretyValue = new List<int>();

		[ProtoMember(13)]
		public PetAptitudeInfo Aptitude_1 { get; set; }

		[ProtoMember(14)]
		public PetAptitudeInfo Aptitude_2 { get; set; }

		[ProtoMember(15)]
		public PetAptitudeInfo Aptitude_3 { get; set; }

		[ProtoMember(16)]
		public PetAptitudeInfo Aptitude_4 { get; set; }

		[ProtoMember(17)]
		public PetAptitudeInfo Aptitude_5 { get; set; }

		[ProtoMember(18)]
		public PetAptitudeInfo Aptitude_6 { get; set; }

		[ProtoMember(30)]
		public List<int> Ks = new List<int>();

		[ProtoMember(31)]
		public List<long> Vs = new List<long>();

		[ProtoMember(32)]
		public MountXiLianResult XiLianResult { get; set; }

	}

	[ResponseType(nameof(M2C_MountList))]
	[Message(OuterOpcode.C2M_MountList)]
	[ProtoContract]
	public partial class C2M_MountList: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

	}

	[Message(OuterOpcode.M2C_MountList)]
	[ProtoContract]
	public partial class M2C_MountList: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

		[ProtoMember(1)]
		public List<MountInfo> MountInfos = new List<MountInfo>();

		[ProtoMember(2)]
		public long UseMountId { get; set; }

		[ProtoMember(3)]
		public long RideMountId { get; set; }

	}

	[Message(OuterOpcode.M2C_MountListUpdate)]
	[ProtoContract]
	public partial class M2C_MountListUpdate: Object, IActorMessage
	{
		[ProtoMember(1)]
		public List<MountInfo> MountInfoAdd = new List<MountInfo>();

		[ProtoMember(2)]
		public List<MountInfo> MountInfoUpdate = new List<MountInfo>();

		[ProtoMember(3)]
		public List<MountInfo> MountInfoDelete = new List<MountInfo>();

		[ProtoMember(4)]
		public int GetWay { get; set; }

	}

	[Message(OuterOpcode.M2C_MountDataUpdate)]
	[ProtoContract]
	public partial class M2C_MountDataUpdate: Object, IActorMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public long MountId { get; set; }

		[ProtoMember(2)]
		public int UpdateType { get; set; }

		[ProtoMember(3)]
		public string UpdateTypeValue { get; set; }

	}

	[ResponseType(nameof(M2C_MountUse))]
//坐骑使用[1使用/已激活 0休息]
	[Message(OuterOpcode.C2M_MountUse)]
	[ProtoContract]
	public partial class C2M_MountUse: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public long MountInfoId { get; set; }

		[ProtoMember(2)]
		public int Status { get; set; }

	}

	[Message(OuterOpcode.M2C_MountUse)]
	[ProtoContract]
	public partial class M2C_MountUse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

		[ProtoMember(1)]
		public long UseMountId { get; set; }

	}

	[ResponseType(nameof(M2C_MountRName))]
	[Message(OuterOpcode.C2M_MountRName)]
	[ProtoContract]
	public partial class C2M_MountRName: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public long MountInfoId { get; set; }

		[ProtoMember(2)]
		public string MountName { get; set; }

	}

	[Message(OuterOpcode.M2C_MountRName)]
	[ProtoContract]
	public partial class M2C_MountRName: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

	}

	[ResponseType(nameof(M2C_MountRide))]
//上下马：有骑乘则下马，否则骑乘当前使用的坐骑
	[Message(OuterOpcode.C2M_MountRide)]
	[ProtoContract]
	public partial class C2M_MountRide: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

	}

	[Message(OuterOpcode.M2C_MountRide)]
	[ProtoContract]
	public partial class M2C_MountRide: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

		[ProtoMember(1)]
		public long RideMountId { get; set; }

		[ProtoMember(2)]
		public int RideConfigId { get; set; }

		[ProtoMember(3)]
		public int RideLv { get; set; }

	}

	[Message(OuterOpcode.M2C_MountRideUpdate)]
	[ProtoContract]
	public partial class M2C_MountRideUpdate: Object, IActorMessage
	{
		[ProtoMember(1)]
		public long UnitId { get; set; }

		[ProtoMember(2)]
		public long RideMountId { get; set; }

		[ProtoMember(3)]
		public int RideConfigId { get; set; }

		[ProtoMember(4)]
		public int RideLv { get; set; }

	}

	[ResponseType(nameof(M2C_MountXiLian))]
// 坐骑洗练丹 SubType_Mount_XiLian_30。只出结果，不改当前资质、不刷属性
// 结果写入 MountInfo.XiLianResult，重登仍在；C2M_MountXiLianSave 才写入并置空
// 吃经验走 C2M_MountExp（协议定义在文件末尾、M2C_UpdateVersion 之前）
	[Message(OuterOpcode.C2M_MountXiLian)]
	[ProtoContract]
	public partial class C2M_MountXiLian: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public long MountInfoId { get; set; }

		[ProtoMember(2)]
		public long BagInfoID { get; set; }

		[ProtoMember(3)]
		public int CostItemNum { get; set; }

	}

	[Message(OuterOpcode.M2C_MountXiLian)]
	[ProtoContract]
	public partial class M2C_MountXiLian: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

		[ProtoMember(1)]
		public MountInfo MountInfo { get; set; }

		[ProtoMember(2)]
		public MountXiLianResult XiLianResult { get; set; }

	}

// 未保存的坐骑洗练结果。六个资质，保存成功后整段置空
	[Message(OuterOpcode.MountXiLianResult)]
	[ProtoContract]
	public partial class MountXiLianResult: Object
	{
		[ProtoMember(1)]
		public PetAptitudeInfo Aptitude_1 { get; set; }

		[ProtoMember(2)]
		public PetAptitudeInfo Aptitude_2 { get; set; }

		[ProtoMember(3)]
		public PetAptitudeInfo Aptitude_3 { get; set; }

		[ProtoMember(4)]
		public PetAptitudeInfo Aptitude_4 { get; set; }

		[ProtoMember(5)]
		public PetAptitudeInfo Aptitude_5 { get; set; }

		[ProtoMember(6)]
		public PetAptitudeInfo Aptitude_6 { get; set; }

	}

	[ResponseType(nameof(M2C_MountXiLianSave))]
// 保存洗练结果：写入资质并刷新属性，成功后 XiLianResult 置空
	[Message(OuterOpcode.C2M_MountXiLianSave)]
	[ProtoContract]
	public partial class C2M_MountXiLianSave: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public long MountInfoId { get; set; }

	}

	[Message(OuterOpcode.M2C_MountXiLianSave)]
	[ProtoContract]
	public partial class M2C_MountXiLianSave: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

		[ProtoMember(1)]
		public MountInfo MountInfo { get; set; }

	}

	[ResponseType(nameof(M2C_MountEatExp))]
// 坐骑经验丹 SubType_Mount_Exp_31。ItemTypeParam1 为单颗经验，CostItemNum 为数量
	[Message(OuterOpcode.C2M_MountEatExp)]
	[ProtoContract]
	public partial class C2M_MountEatExp: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public long MountInfoId { get; set; }

		[ProtoMember(2)]
		public int ItemID { get; set; }

		[ProtoMember(3)]
		public int CostItemNum { get; set; }

	}

	[Message(OuterOpcode.M2C_MountEatExp)]
	[ProtoContract]
	public partial class M2C_MountEatExp: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

		[ProtoMember(1)]
		public MountInfo MountInfo { get; set; }

	}

	[ResponseType(nameof(M2C_MountAddPoint))]
// 坐骑潜力点分配。AddPropretyValue 为六维已分配（体~迅）；每维独立，上限均为 (Lv-1)×Global_Mount_LevelUp_Potential_Points
	[Message(OuterOpcode.C2M_MountAddPoint)]
	[ProtoContract]
	public partial class C2M_MountAddPoint: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public long MountInfoId { get; set; }

		[ProtoMember(2)]
		public List<int> AddPropretyValue = new List<int>();

	}

	[Message(OuterOpcode.M2C_MountAddPoint)]
	[ProtoContract]
	public partial class M2C_MountAddPoint: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

		[ProtoMember(1)]
		public MountInfo MountInfo { get; set; }

	}

	[ResponseType(nameof(M2C_MountPointReset))]
// 坐骑洗点。消耗读 Global_Mount_Potential_Points_Reset_Consume，清空已分配并返还全部潜力点
	[Message(OuterOpcode.C2M_MountPointReset)]
	[ProtoContract]
	public partial class C2M_MountPointReset: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public long MountInfoId { get; set; }

	}

	[Message(OuterOpcode.M2C_MountPointReset)]
	[ProtoContract]
	public partial class M2C_MountPointReset: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

		[ProtoMember(1)]
		public MountInfo MountInfo { get; set; }

	}

//Mount end####################################################
//公会start####################################################
//创建公会
	[ResponseType(nameof(M2C_UnionCreateResponse))]
	[Message(OuterOpcode.C2M_UnionCreateRequest)]
	[ProtoContract]
	public partial class C2M_UnionCreateRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public string UnionName { get; set; }

		[ProtoMember(5)]
		public string UnionNotice { get; set; }

		[ProtoMember(2)]
		public string UnionPurpose { get; set; }

		[ProtoMember(3)]
		public int UnionBanner { get; set; }

		[ProtoMember(4)]
		public int UnionPattern { get; set; }

	}

	[Message(OuterOpcode.M2C_UnionCreateResponse)]
	[ProtoContract]
	public partial class M2C_UnionCreateResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public long UnionId { get; set; }

	}

//按名称或编号搜索公会。Keyword 空则返回全部
	[ResponseType(nameof(U2C_UnionSearchResponse))]
	[Message(OuterOpcode.C2U_UnionSearchRequest)]
	[ProtoContract]
	public partial class C2U_UnionSearchRequest: Object, IUnionActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public string Keyword { get; set; }

	}

	[Message(OuterOpcode.U2C_UnionSearchResponse)]
	[ProtoContract]
	public partial class U2C_UnionSearchResponse: Object, IUnionActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public List<UnionListItem> UnionList = new List<UnionListItem>();

	}

//邀请列表：在线公会成员
	[ResponseType(nameof(U2C_UnionOnlineResponse))]
	[Message(OuterOpcode.C2U_UnionOnlineRequest)]
	[ProtoContract]
	public partial class C2U_UnionOnlineRequest: Object, IUnionActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long UnionId { get; set; }

		[ProtoMember(2)]
		public long UserId { get; set; }

	}

	[Message(OuterOpcode.U2C_UnionOnlineResponse)]
	[ProtoContract]
	public partial class U2C_UnionOnlineResponse: Object, IUnionActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public List<UnionPlayerInfo> PlayerList = new List<UnionPlayerInfo>();

	}

//邀请玩家加入家族
	[Message(OuterOpcode.C2M_UnionInviteRequest)]
	[ProtoContract]
	public partial class C2M_UnionInviteRequest: Object, IActorLocationMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long InviteId { get; set; }

	}

	[Message(OuterOpcode.M2C_UnionInviteMessage)]
	[ProtoContract]
	public partial class M2C_UnionInviteMessage: Object, IActorMessage
	{
		[ProtoMember(1)]
		public string UnionName { get; set; }

		[ProtoMember(2)]
		public string PlayerName { get; set; }

		[ProtoMember(3)]
		public string Message { get; set; }

		[ProtoMember(4)]
		public long UnionId { get; set; }

	}

//邀请回复
	[Message(OuterOpcode.C2M_UnionInviteReplyRequest)]
	[ProtoContract]
	public partial class C2M_UnionInviteReplyRequest: Object, IActorLocationMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long UnionId { get; set; }

		[ProtoMember(2)]
		public int ReplyCode { get; set; }

	}

//公会打工：一次接一个，不走 C2M_TaskGetRequest / InitAllTaskGroups
	[ResponseType(nameof(M2C_UnionWorkStartResponse))]
	[Message(OuterOpcode.C2M_UnionWorkStartRequest)]
	[ProtoContract]
	public partial class C2M_UnionWorkStartRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public int TaskId { get; set; }

	}

	[Message(OuterOpcode.M2C_UnionWorkStartResponse)]
	[ProtoContract]
	public partial class M2C_UnionWorkStartResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public TaskPro TaskPro { get; set; }

	}

// 客户端 -> 公会服：查询本服有效公会列表；排行服也复用此请求读取公会服内存中的最新数据。
	[ResponseType(nameof(U2C_UnionListResponse))]
	[Message(OuterOpcode.C2U_UnionListRequest)]
	[ProtoContract]
	public partial class C2U_UnionListRequest: Object, IUnionActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

	}

// 公会服 -> 调用方：返回本服有效公会的当前快照，排序由调用方按用途处理。
	[Message(OuterOpcode.U2C_UnionListResponse)]
	[ProtoContract]
	public partial class U2C_UnionListResponse: Object, IUnionActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public List<UnionListItem> UnionList = new List<UnionListItem>();

	}

//申请入会
	[ResponseType(nameof(U2C_UnionApplyResponse))]
	[Message(OuterOpcode.C2U_UnionApplyRequest)]
	[ProtoContract]
	public partial class C2U_UnionApplyRequest: Object, IUnionActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long UnionId { get; set; }

		[ProtoMember(2)]
		public long UserId { get; set; }

	}

	[Message(OuterOpcode.U2C_UnionApplyResponse)]
	[ProtoContract]
	public partial class U2C_UnionApplyResponse: Object, IUnionActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

//我的公会
	[ResponseType(nameof(U2C_UnionMyInfoResponse))]
	[Message(OuterOpcode.C2U_UnionMyInfoRequest)]
	[ProtoContract]
	public partial class C2U_UnionMyInfoRequest: Object, IUnionActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long UnionId { get; set; }

	}

	[Message(OuterOpcode.U2C_UnionMyInfoResponse)]
	[ProtoContract]
	public partial class U2C_UnionMyInfoResponse: Object, IUnionActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public UnionInfo UnionMyInfo { get; set; }

		[ProtoMember(2)]
		public List<long> OnLinePlayer = new List<long>();

	}

//捐献记录
	[ResponseType(nameof(U2C_UnionRecordResponse))]
	[Message(OuterOpcode.C2U_UnionRecordRequest)]
	[ProtoContract]
	public partial class C2U_UnionRecordRequest: Object, IUnionActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long UnionId { get; set; }

	}

	[Message(OuterOpcode.U2C_UnionRecordResponse)]
	[ProtoContract]
	public partial class U2C_UnionRecordResponse: Object, IUnionActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(11)]
		public List<DonationRecord> DonationRecords = new List<DonationRecord>();

	}

//离开公会
	[ResponseType(nameof(M2C_UnionLeaveResponse))]
	[Message(OuterOpcode.C2M_UnionLeaveRequest)]
	[ProtoContract]
	public partial class C2M_UnionLeaveRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

	}

	[Message(OuterOpcode.M2C_UnionLeaveResponse)]
	[ProtoContract]
	public partial class M2C_UnionLeaveResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

//转让族长
	[ResponseType(nameof(M2C_UnionTransferResponse))]
	[Message(OuterOpcode.C2M_UnionTransferRequest)]
	[ProtoContract]
	public partial class C2M_UnionTransferRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long NewLeader { get; set; }

	}

	[Message(OuterOpcode.M2C_UnionTransferResponse)]
	[ProtoContract]
	public partial class M2C_UnionTransferResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

//申请列表
	[ResponseType(nameof(U2C_UnionApplyListResponse))]
	[Message(OuterOpcode.C2U_UnionApplyListRequest)]
	[ProtoContract]
	public partial class C2U_UnionApplyListRequest: Object, IUnionActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long UnionId { get; set; }

	}

	[Message(OuterOpcode.U2C_UnionApplyListResponse)]
	[ProtoContract]
	public partial class U2C_UnionApplyListResponse: Object, IUnionActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(10)]
		public List<UnionApplyItem> ApplyList = new List<UnionApplyItem>();

	}

//申请回复
	[ResponseType(nameof(U2C_UnionApplyReplyResponse))]
	[Message(OuterOpcode.C2U_UnionApplyReplyRequest)]
	[ProtoContract]
	public partial class C2U_UnionApplyReplyRequest: Object, IUnionActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long UserId { get; set; }

		[ProtoMember(2)]
		public int ReplyCode { get; set; }

		[ProtoMember(3)]
		public long UnionId { get; set; }

	}

	[Message(OuterOpcode.U2C_UnionApplyReplyResponse)]
	[ProtoContract]
	public partial class U2C_UnionApplyReplyResponse: Object, IUnionActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

//公会操作
	[ResponseType(nameof(U2C_UnionOperatateResponse))]
	[Message(OuterOpcode.C2U_UnionOperatateRequest)]
	[ProtoContract]
	public partial class C2U_UnionOperatateRequest: Object, IUnionActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long UnitId { get; set; }

		[ProtoMember(2)]
		public long UnionId { get; set; }

		[ProtoMember(3)]
		public int Operatate { get; set; }

		[ProtoMember(4)]
		public string Value { get; set; }

	}

	[Message(OuterOpcode.U2C_UnionOperatateResponse)]
	[ProtoContract]
	public partial class U2C_UnionOperatateResponse: Object, IUnionActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

//公会踢人
	[ResponseType(nameof(U2C_UnionKickOutResponse))]
	[Message(OuterOpcode.C2U_UnionKickOutRequest)]
	[ProtoContract]
	public partial class C2U_UnionKickOutRequest: Object, IUnionActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long UnionId { get; set; }

		[ProtoMember(2)]
		public long UserId { get; set; }

	}

	[Message(OuterOpcode.U2C_UnionKickOutResponse)]
	[ProtoContract]
	public partial class U2C_UnionKickOutResponse: Object, IUnionActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[Message(OuterOpcode.M2C_UnionApplyResult)]
	[ProtoContract]
	public partial class M2C_UnionApplyResult: Object, IActorMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[ResponseType(nameof(U2C_UnionRaceInfoResponse))]
	[Message(OuterOpcode.C2U_UnionRaceInfoRequest)]
	[ProtoContract]
	public partial class C2U_UnionRaceInfoRequest: Object, IUnionActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public int RankType { get; set; }

	}

	[Message(OuterOpcode.U2C_UnionRaceInfoResponse)]
	[ProtoContract]
	public partial class U2C_UnionRaceInfoResponse: Object, IUnionActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public List<UnionListItem> UnionInfoList = new List<UnionListItem>();

		[ProtoMember(2)]
		public long TotalDonation { get; set; }

	}

//报名
	[ResponseType(nameof(U2C_UnionSignUpResponse))]
	[Message(OuterOpcode.C2U_UnionSignUpRequest)]
	[ProtoContract]
	public partial class C2U_UnionSignUpRequest: Object, IUnionActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long UnionId { get; set; }

	}

	[Message(OuterOpcode.U2C_UnionSignUpResponse)]
	[ProtoContract]
	public partial class U2C_UnionSignUpResponse: Object, IUnionActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

//家族竞选
	[ResponseType(nameof(U2C_UnionJingXuanResponse))]
	[Message(OuterOpcode.C2U_UnionJingXuanRequest)]
	[ProtoContract]
	public partial class C2U_UnionJingXuanRequest: Object, IUnionActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long UnionId { get; set; }

		[ProtoMember(2)]
		public long UnitId { get; set; }

		[ProtoMember(3)]
		public int OperateType { get; set; }

	}

	[Message(OuterOpcode.U2C_UnionJingXuanResponse)]
	[ProtoContract]
	public partial class U2C_UnionJingXuanResponse: Object, IUnionActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(12)]
		public List<long> JingXuanList = new List<long>();

		[ProtoMember(13)]
		public long JingXuanEndTime { get; set; }

	}

//科技升级
	[ResponseType(nameof(U2C_UnionKeJiActiteResponse))]
	[Message(OuterOpcode.C2U_UnionKeJiActiteRequest)]
	[ProtoContract]
	public partial class C2U_UnionKeJiActiteRequest: Object, IUnionActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long UnionId { get; set; }

		[ProtoMember(2)]
		public int Position { get; set; }

	}

	[Message(OuterOpcode.U2C_UnionKeJiActiteResponse)]
	[ProtoContract]
	public partial class U2C_UnionKeJiActiteResponse: Object, IUnionActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public UnionInfo UnionInfo { get; set; }

	}

//加速完成
	[ResponseType(nameof(U2C_UnionKeJiQuickResponse))]
	[Message(OuterOpcode.C2U_UnionKeJiQuickRequest)]
	[ProtoContract]
	public partial class C2U_UnionKeJiQuickRequest: Object, IUnionActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long UnionId { get; set; }

		[ProtoMember(2)]
		public int Position { get; set; }

	}

	[Message(OuterOpcode.U2C_UnionKeJiQuickResponse)]
	[ProtoContract]
	public partial class U2C_UnionKeJiQuickResponse: Object, IUnionActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public UnionInfo UnionInfo { get; set; }

	}

//科技学习
	[ResponseType(nameof(M2C_UnionKeJiLearnResponse))]
	[Message(OuterOpcode.C2M_UnionKeJiLearnRequest)]
	[ProtoContract]
	public partial class C2M_UnionKeJiLearnRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(2)]
		public int Position { get; set; }

	}

	[Message(OuterOpcode.M2C_UnionKeJiLearnResponse)]
	[ProtoContract]
	public partial class M2C_UnionKeJiLearnResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public List<int> UnionKeJiList = new List<int>();

	}

	[Message(OuterOpcode.UnionInfo)]
	[ProtoContract]
	public partial class UnionInfo: Object
	{
		[ProtoMember(1)]
		public string UnionName { get; set; }

		[ProtoMember(2)]
		public long LeaderId { get; set; }

		[ProtoMember(3)]
		public string LeaderName { get; set; }

		[ProtoMember(4)]
		public int LevelLimit { get; set; }

		[ProtoMember(5)]
		public string UnionPurpose { get; set; }

		[ProtoMember(6)]
		public List<long> ApplyList = new List<long>();

		[ProtoMember(7)]
		public long UnionId { get; set; }

		[ProtoMember(8)]
		public int Level { get; set; }

		[ProtoMember(9)]
		public int Exp { get; set; }

		[ProtoMember(10)]
		public List<UnionPlayerInfo> UnionPlayerList = new List<UnionPlayerInfo>();

		[ProtoMember(11)]
		public List<DonationRecord> DonationRecords = new List<DonationRecord>();

		[ProtoMember(12)]
		public List<long> JingXuanList = new List<long>();

		[ProtoMember(13)]
		public long JingXuanEndTime { get; set; }

		[ProtoMember(14)]
		public List<int> UnionKeJiList = new List<int>();

		[ProtoMember(15)]
		public int KeJiActitePos { get; set; }

		[ProtoMember(16)]
		public long KeJiActiteTime { get; set; }

		[ProtoMember(17)]
		public long UnionGold { get; set; }

		[ProtoMember(18)]
		public List<string> ActiveRecord = new List<string>();

		[ProtoMember(19)]
		public int UnionBanner { get; set; }

		[ProtoMember(20)]
		public int UnionPattern { get; set; }

		[ProtoMember(21)]
		public List<RewardItem> ResourceList = new List<RewardItem>();

		[ProtoMember(22)]
		public List<BagInfo> WarehouseList = new List<BagInfo>();

		[ProtoMember(23)]
		public long WarehouseGold { get; set; }

		[ProtoMember(24)]
		public int HasWarehousePassword { get; set; }

		[ProtoMember(25)]
		public int UnionNo { get; set; }

		[ProtoMember(26)]
		public int CombatLimit { get; set; }

		[ProtoMember(27)]
		public string UnionNotice { get; set; }

		[ProtoMember(28)]
		public int WarehouseAddedCellNum { get; set; }

	}

//公会仓库：仅会长改密；会员先独立验密再取出，会长免验证；金额统一铜币 Gold=4
	[ResponseType(nameof(M2C_UnionWarehousePasswordResponse))]
	[Message(OuterOpcode.C2M_UnionWarehousePasswordRequest)]
	[ProtoContract]
	public partial class C2M_UnionWarehousePasswordRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public string OldPassword { get; set; }

		[ProtoMember(2)]
		public string NewPassword { get; set; }

	}

	[Message(OuterOpcode.M2C_UnionWarehousePasswordResponse)]
	[ProtoContract]
	public partial class M2C_UnionWarehousePasswordResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public int HasWarehousePassword { get; set; }

	}

//存入道具 / 存款
	[ResponseType(nameof(M2C_UnionWarehousePutResponse))]
	[Message(OuterOpcode.C2M_UnionWarehousePutRequest)]
	[ProtoContract]
	public partial class C2M_UnionWarehousePutRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long BagInfoID { get; set; }

		[ProtoMember(2)]
		public int ItemID { get; set; }

		[ProtoMember(3)]
		public int ItemNum { get; set; }

	}

	[Message(OuterOpcode.M2C_UnionWarehousePutResponse)]
	[ProtoContract]
	public partial class M2C_UnionWarehousePutResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public List<BagInfo> WarehouseList = new List<BagInfo>();

		[ProtoMember(2)]
		public long WarehouseGold { get; set; }

	}

//取出道具 / 取款
	[ResponseType(nameof(M2C_UnionWarehouseTakeResponse))]
	[Message(OuterOpcode.C2M_UnionWarehouseTakeRequest)]
	[ProtoContract]
	public partial class C2M_UnionWarehouseTakeRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long BagInfoID { get; set; }

		[ProtoMember(2)]
		public int ItemID { get; set; }

		[ProtoMember(3)]
		public int ItemNum { get; set; }

// 字段 4 原密码字段停用，取出通过服务端验证凭证授权。
	}

	[Message(OuterOpcode.M2C_UnionWarehouseTakeResponse)]
	[ProtoContract]
	public partial class M2C_UnionWarehouseTakeResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public List<BagInfo> WarehouseList = new List<BagInfo>();

		[ProtoMember(2)]
		public long WarehouseGold { get; set; }

	}

	[Message(OuterOpcode.DonationRecord)]
	[ProtoContract]
	public partial class DonationRecord: Object
	{
		[ProtoMember(1)]
		public long UnitId { get; set; }

		[ProtoMember(2)]
		public long Time { get; set; }

		[ProtoMember(3)]
		public int Gold { get; set; }

		[ProtoMember(4)]
		public string Name { get; set; }

		[ProtoMember(5)]
		public int Occ { get; set; }

		[ProtoMember(6)]
		public int Diamond { get; set; }

	}

	[Message(OuterOpcode.UnionApplyItem)]
	[ProtoContract]
	public partial class UnionApplyItem: Object
	{
		[ProtoMember(1)]
		public string PlayerName { get; set; }

		[ProtoMember(2)]
		public int PlayerLevel { get; set; }

		[ProtoMember(3)]
		public int Combat { get; set; }

		[ProtoMember(4)]
		public int RoleHeadId { get; set; }

		[ProtoMember(5)]
		public int Occ { get; set; }

		[ProtoMember(6)]
		public long UserID { get; set; }

		[ProtoMember(7)]
		public int OccTwo { get; set; }

		[ProtoMember(8)]
		public int RoleHeadFrame { get; set; }

	}

	[Message(OuterOpcode.UnionPlayerInfo)]
	[ProtoContract]
	public partial class UnionPlayerInfo: Object
	{
		[ProtoMember(1)]
		public string PlayerName { get; set; }

		[ProtoMember(2)]
		public int PlayerLevel { get; set; }

		[ProtoMember(3)]
		public int Position { get; set; }

		[ProtoMember(4)]
		public long UserID { get; set; }

		[ProtoMember(5)]
		public int Combat { get; set; }

		[ProtoMember(6)]
		public int Occ { get; set; }

		[ProtoMember(7)]
		public int OccTwo { get; set; }

		[ProtoMember(8)]
		public int GongXianDu { get; set; }

		[ProtoMember(9)]
		public long JoinTime { get; set; }

		[ProtoMember(10)]
		public int WeekGongXianDu { get; set; }

		[ProtoMember(11)]
		public int TotalGongXianDu { get; set; }

		[ProtoMember(12)]
		public long LastOfflineTime { get; set; }

		[ProtoMember(13)]
		public int RoleHeadId { get; set; }

		[ProtoMember(14)]
		public int RoleHeadFrame { get; set; }

	}

// 公会列表及排行榜共用条目；排行榜显示排名（列表下标+1）、UnionName、UnionLevel、PlayerNumber、UnionLeader。
	[Message(OuterOpcode.UnionListItem)]
	[ProtoContract]
	public partial class UnionListItem: Object
	{
		[ProtoMember(1)]
		public string UnionName { get; set; }

		[ProtoMember(2)]
		public long UnionId { get; set; }

		[ProtoMember(3)]
		public int PlayerNumber { get; set; }

		[ProtoMember(4)]
		public int LevelLimit { get; set; }

		[ProtoMember(5)]
		public int UnionLevel { get; set; }

		[ProtoMember(6)]
		public string UnionLeader { get; set; }

		[ProtoMember(7)]
		public int UnionBanner { get; set; }

		[ProtoMember(8)]
		public int UnionPattern { get; set; }

		[ProtoMember(9)]
		public string UnionPurpose { get; set; }

		[ProtoMember(10)]
		public long LeaderId { get; set; }

		[ProtoMember(11)]
		public int UnionNo { get; set; }

		[ProtoMember(12)]
		public int CombatLimit { get; set; }

		[ProtoMember(13)]
		public int PlayerLimit { get; set; }

		[ProtoMember(14)]
		public int RoleHeadId { get; set; }

		[ProtoMember(15)]
		public int RoleHeadFrame { get; set; }

		[ProtoMember(16)]
		public int Occ { get; set; }

		[ProtoMember(17)]
		public long CreateTime { get; set; }

		[ProtoMember(20)]
		public List<UnionPlayerInfo> ViceLeaderList = new List<UnionPlayerInfo>();

	}

	[ResponseType(nameof(M2C_UnionDonationResponse))]
	[Message(OuterOpcode.C2M_UnionDonationRequest)]
	[ProtoContract]
	public partial class C2M_UnionDonationRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long Price { get; set; }

		[ProtoMember(2)]
		public int Type { get; set; }

	}

	[Message(OuterOpcode.M2C_UnionDonationResponse)]
	[ProtoContract]
	public partial class M2C_UnionDonationResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[Message(OuterOpcode.M2C_UnionRaceInfoResult)]
	[ProtoContract]
	public partial class M2C_UnionRaceInfoResult: Object, IActorMessage
	{
		[ProtoMember(1)]
		public long ActorId { get; set; }

		[ProtoMember(2)]
		public long UnitId { get; set; }

		[ProtoMember(5)]
		public int SceneType { get; set; }

	}

//设置是否接受公会邀请
	[ResponseType(nameof(M2C_UnionInviteRefuseResponse))]
	[Message(OuterOpcode.C2M_UnionInviteRefuseRequest)]
	[ProtoContract]
	public partial class C2M_UnionInviteRefuseRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public int RefuseUnionInvite { get; set; }

	}

	[Message(OuterOpcode.M2C_UnionInviteRefuseResponse)]
	[ProtoContract]
	public partial class M2C_UnionInviteRefuseResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public int RefuseUnionInvite { get; set; }

	}

//公会  end####################################################
//Home begin####################################################
//家园植物
	[Message(OuterOpcode.HomePlant)]
	[ProtoContract]
	public partial class HomePlant: Object
	{
		[ProtoMember(1)]
		public int CellIndex { get; set; }

		[ProtoMember(2)]
		public int ItemId { get; set; }

		[ProtoMember(3)]
		public long StartTime { get; set; }

		[ProtoMember(4)]
		public int GatherNumber { get; set; }

		[ProtoMember(5)]
		public long GatherLastTime { get; set; }

		[ProtoMember(6)]
		public long UnitId { get; set; }

		[ProtoMember(7)]
		public int StealNumber { get; set; }

	}

//家园动物
	[Message(OuterOpcode.HomePastures)]
	[ProtoContract]
	public partial class HomePastures: Object
	{
		[ProtoMember(2)]
		public int ConfigId { get; set; }

		[ProtoMember(3)]
		public long StartTime { get; set; }

		[ProtoMember(4)]
		public int GatherNumber { get; set; }

		[ProtoMember(5)]
		public long GatherLastTime { get; set; }

		[ProtoMember(6)]
		public long UnitId { get; set; }

		[ProtoMember(7)]
		public int StealNumber { get; set; }

	}

	[ResponseType(nameof(M2C_HomeInitResponse))]
	[Message(OuterOpcode.C2M_HomeInitRequest)]
	[ProtoContract]
	public partial class C2M_HomeInitRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public long MasterId { get; set; }

	}

	[Message(OuterOpcode.M2C_HomeInitResponse)]
	[ProtoContract]
	public partial class M2C_HomeInitResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

		[ProtoMember(3)]
		public int HomeLv { get; set; }

		[ProtoMember(4)]
		public string MasterName { get; set; }

		[ProtoMember(7)]
		public long HomeFund { get; set; }

		[ProtoMember(8)]
		public long HomeExp { get; set; }

		[ProtoMember(10)]
		public List<int> PlanOpenList = new List<int>();

		[ProtoMember(14)]
		public List<HomePastures> HomePastureList = new List<HomePastures>();

		[ProtoMember(16)]
		public List<HomePlant> HomePlantList = new List<HomePlant>();

	}

//种植植物
	[ResponseType(nameof(M2C_HomePlantResponse))]
	[Message(OuterOpcode.C2M_HomePlantRequest)]
	[ProtoContract]
	public partial class C2M_HomePlantRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public int CellIndex { get; set; }

		[ProtoMember(2)]
		public int ItemId { get; set; }

		[ProtoMember(3)]
		public long OperateBagID { get; set; }

	}

	[Message(OuterOpcode.M2C_HomePlantResponse)]
	[ProtoContract]
	public partial class M2C_HomePlantResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

	}

//家园收获果实
	[ResponseType(nameof(M2C_HomeGatherResponse))]
	[Message(OuterOpcode.C2M_HomeGatherRequest)]
	[ProtoContract]
	public partial class C2M_HomeGatherRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(2)]
		public int CellIndex { get; set; }

		[ProtoMember(3)]
		public long UnitId { get; set; }

		[ProtoMember(4)]
		public int OperateType { get; set; }

	}

	[Message(OuterOpcode.M2C_HomeGatherResponse)]
	[ProtoContract]
	public partial class M2C_HomeGatherResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

	}

//铲除植物
	[ResponseType(nameof(M2C_HomeUprootResponse))]
	[Message(OuterOpcode.C2M_HomeUprootRequest)]
	[ProtoContract]
	public partial class C2M_HomeUprootRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(2)]
		public int CellIndex { get; set; }

		[ProtoMember(3)]
		public long UnitId { get; set; }

		[ProtoMember(4)]
		public int OperateType { get; set; }

	}

	[Message(OuterOpcode.M2C_HomeUprootResponse)]
	[ProtoContract]
	public partial class M2C_HomeUprootResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

		[ProtoMember(2)]
		public int CellIndex { get; set; }

		[ProtoMember(4)]
		public List<HomePastures> HomePastureList = new List<HomePastures>();

	}

//家园购买天地
	[ResponseType(nameof(M2C_HomePlanOpenResponse))]
	[Message(OuterOpcode.C2M_HomePlanOpenRequest)]
	[ProtoContract]
	public partial class C2M_HomePlanOpenRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public int CellIndex { get; set; }

	}

	[Message(OuterOpcode.M2C_HomePlanOpenResponse)]
	[ProtoContract]
	public partial class M2C_HomePlanOpenResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

		[ProtoMember(1)]
		public List<int> PlanOpenList = new List<int>();

	}

	[ResponseType(nameof(M2C_HomeUpLvResponse))]
//家园升级
	[Message(OuterOpcode.C2M_HomeUpLvRequest)]
	[ProtoContract]
	public partial class C2M_HomeUpLvRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

	}

	[Message(OuterOpcode.M2C_HomeUpLvResponse)]
	[ProtoContract]
	public partial class M2C_HomeUpLvResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

	}

//家园访问列表
	[Message(OuterOpcode.HomeVisit)]
	[ProtoContract]
	public partial class HomeVisit: Object
	{
		[ProtoMember(1)]
		public long UnitId { get; set; }

		[ProtoMember(2)]
		public int Occ { get; set; }

		[ProtoMember(3)]
		public int OccTwo { get; set; }

		[ProtoMember(4)]
		public int Rubbish { get; set; }

		[ProtoMember(5)]
		public int Gather { get; set; }

		[ProtoMember(6)]
		public string PlayerName { get; set; }

	}

//好友家园
	[ResponseType(nameof(M2C_HomeVisitListResponse))]
	[Message(OuterOpcode.C2M_HomeVisitListRequest)]
	[ProtoContract]
	public partial class C2M_HomeVisitListRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long UnitId { get; set; }

		[ProtoMember(2)]
		public long MasterId { get; set; }

		[ProtoMember(3)]
		public int OperateType { get; set; }

	}

	[Message(OuterOpcode.M2C_HomeVisitListResponse)]
	[ProtoContract]
	public partial class M2C_HomeVisitListResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public List<HomeVisit> HomeVisit_1 = new List<HomeVisit>();

		[ProtoMember(2)]
		public List<HomeVisit> JHomeVisit_2 = new List<HomeVisit>();

	}

//偷菜
	[ResponseType(nameof(M2C_HomeGatherOtherResponse))]
	[Message(OuterOpcode.C2M_HomeGatherOtherRequest)]
	[ProtoContract]
	public partial class C2M_HomeGatherOtherRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(2)]
		public int CellIndex { get; set; }

		[ProtoMember(3)]
		public long UnitId { get; set; }

		[ProtoMember(4)]
		public long MasterId { get; set; }

		[ProtoMember(5)]
		public int OperateType { get; set; }

	}

	[Message(OuterOpcode.M2C_HomeGatherOtherResponse)]
	[ProtoContract]
	public partial class M2C_HomeGatherOtherResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

	}

//家园通过操作
	[Message(OuterOpcode.HomeOperate)]
	[ProtoContract]
	public partial class HomeOperate: Object
	{
		[ProtoMember(1)]
		public long Time { get; set; }

		[ProtoMember(2)]
		public string PlayerName { get; set; }

		[ProtoMember(3)]
		public int OperateType { get; set; }

		[ProtoMember(4)]
		public int OperateId { get; set; }

		[ProtoMember(5)]
		public string OperatePar { get; set; }

		[ProtoMember(6)]
		public long UnitId { get; set; }

		[ProtoMember(7)]
		public long PlayerId { get; set; }

	}

//Home   end####################################################
//Chat begin####################################################
	[ResponseType(nameof(C2C_SendChatResponse))]
	[Message(OuterOpcode.C2C_SendChatRequest)]
	[ProtoContract]
	public partial class C2C_SendChatRequest: Object, IChatActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public ChatInfo ChatInfo { get; set; }

	}

	[Message(OuterOpcode.C2C_SendChatResponse)]
	[ProtoContract]
	public partial class C2C_SendChatResponse: Object, IChatActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public string ChatMsg { get; set; }

		[ProtoMember(2)]
		public int ChannelId { get; set; }

	}

	[Message(OuterOpcode.ChatInfo)]
	[ProtoContract]
	public partial class ChatInfo: Object
	{
		[ProtoMember(1)]
		public long UserId { get; set; }

		[ProtoMember(3)]
		public string ChatMsg { get; set; }

		[ProtoMember(4)]
		public string PlayerName { get; set; }

		[ProtoMember(2)]
		public int ChannelId { get; set; }

		[ProtoMember(5)]
		public long ParamId { get; set; }

		[ProtoMember(6)]
		public long Time { get; set; }

		[ProtoMember(7)]
		public int Occ { get; set; }

		[ProtoMember(8)]
		public int PlayerLevel { get; set; }

		[ProtoMember(10)]
		public int ServerId { get; set; }

		[ProtoMember(11)]
		public int RoleHeadId { get; set; }

		[ProtoMember(12)]
		public int RoleHeadFrame { get; set; }

		[ProtoMember(13)]
		public RecruitChat Recruit { get; set; }

		[ProtoMember(14)]
		public int VipLevel { get; set; }

		[ProtoMember(15)]
		public int TitleId { get; set; }

		[ProtoMember(20)]
		public string ChatMsg_EN { get; set; }

	}

	[Message(OuterOpcode.RecruitChat)]
	[ProtoContract]
	public partial class RecruitChat: Object
	{
		[ProtoMember(1)]
		public int SceneId { get; set; }

		[ProtoMember(2)]
		public int LevelMin { get; set; }

		[ProtoMember(3)]
		public int LevelMax { get; set; }

		[ProtoMember(4)]
		public int MemberCount { get; set; }

		[ProtoMember(5)]
		public int MemberMax { get; set; }

	}

	[Message(OuterOpcode.M2C_SyncChatInfo)]
	[ProtoContract]
	public partial class M2C_SyncChatInfo: Object, IActorMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public ChatInfo ChatInfo { get; set; }

	}

	[ResponseType(nameof(C2C_SendBroadcastResponse))]
	[Message(OuterOpcode.C2C_SendBroadcastRequest)]
	[ProtoContract]
	public partial class C2C_SendBroadcastRequest: Object, IChatActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public ChatInfo ChatInfo { get; set; }

		[ProtoMember(2)]
		public int ZoneType { get; set; }

	}

	[Message(OuterOpcode.C2C_SendBroadcastResponse)]
	[ProtoContract]
	public partial class C2C_SendBroadcastResponse: Object, IChatActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[Message(OuterOpcode.ChatUnitInfo)]
	[ProtoContract]
	public partial class ChatUnitInfo: Object
	{
		[ProtoMember(1)]
		public long UserId { get; set; }

		[ProtoMember(2)]
		public long UnionId { get; set; }

		[ProtoMember(6)]
		public long GateSessionActorId { get; set; }

	}

	[ResponseType(nameof(Chat2C_GetChatResponse))]
	[Message(OuterOpcode.C2Chat_GetChatRequest)]
	[ProtoContract]
	public partial class C2Chat_GetChatRequest: Object, IChatActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

	}

	[Message(OuterOpcode.Chat2C_GetChatResponse)]
	[ProtoContract]
	public partial class Chat2C_GetChatResponse: Object, IChatActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public List<ChatInfo> ChatInfos = new List<ChatInfo>();

	}

//Chat  end####################################################
//FuBen begin####################################################
	[ResponseType(nameof(M2C_QuitFubenResponse))]
	[Message(OuterOpcode.C2M_QuitFubenRequest)]
	[ProtoContract]
	public partial class C2M_QuitFubenRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public int MapIndex { get; set; }

	}

	[Message(OuterOpcode.M2C_QuitFubenResponse)]
	[ProtoContract]
	public partial class M2C_QuitFubenResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[ResponseType(nameof(M2C_SendReviveResponse))]
	[Message(OuterOpcode.C2M_SendReviveRequest)]
	[ProtoContract]
	public partial class C2M_SendReviveRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public int MapIndex { get; set; }

		[ProtoMember(2)]
		public bool Revive { get; set; }

	}

	[Message(OuterOpcode.M2C_SendReviveResponse)]
	[ProtoContract]
	public partial class M2C_SendReviveResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

// 地图服 -> 客户端：副本结算；战场达到积分胜利阈值后向本场玩家发送各自胜负及临时金币展示，不实际发放奖励。
	[Message(OuterOpcode.M2C_FubenSettlement)]
	[ProtoContract]
	public partial class M2C_FubenSettlement: Object, IActorMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public int BattleResult { get; set; }

		[ProtoMember(2)]
		public int BattleGrade { get; set; }

		[ProtoMember(3)]
		public int RewardExp { get; set; }

		[ProtoMember(4)]
		public int RewardGold { get; set; }

		[ProtoMember(5)]
		public List<RewardItem> ReardList = new List<RewardItem>();

		[ProtoMember(6)]
		public List<RewardItem> ReardListExcess = new List<RewardItem>();

		[ProtoMember(7)]
		public List<int> StarInfos = new List<int>();

	}

	[ResponseType(nameof(M2C_GetFubenRewardReponse))]
	[Message(OuterOpcode.C2M_GetFubenRewardRequest)]
	[ProtoContract]
	public partial class C2M_GetFubenRewardRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public RewardItem RewardItem { get; set; }

	}

	[Message(OuterOpcode.M2C_GetFubenRewardReponse)]
	[ProtoContract]
	public partial class M2C_GetFubenRewardReponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

	}

// 客户端 -> 地图服：点击死亡怪物，查询当前玩家有权查看的剩余掉落；不执行拾取。
	[ResponseType(nameof(M2C_MonsterDropsResponse))]
	[Message(OuterOpcode.C2M_MonsterDropsRequest)]
	[ProtoContract]
	public partial class C2M_MonsterDropsRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long MonsterId { get; set; }

	}

// 地图服 -> 客户端：返回该尸体的剩余掉落；成功且 Drops 为空表示没有可查看的掉落。
	[Message(OuterOpcode.M2C_MonsterDropsResponse)]
	[ProtoContract]
	public partial class M2C_MonsterDropsResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public long MonsterId { get; set; }

		[ProtoMember(2)]
		public List<DropInfo> Drops = new List<DropInfo>();

	}

// 客户端 -> 地图服：通知掉落界面的打开/关闭，不执行拾取。
	[ResponseType(nameof(M2C_MonsterDropViewResponse))]
	[Message(OuterOpcode.C2M_MonsterDropViewRequest)]
	[ProtoContract]
	public partial class C2M_MonsterDropViewRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long MonsterId { get; set; }

		[ProtoMember(2)]
		public bool IsOpen { get; set; }

	}

// 地图服 -> 客户端：Error=0 表示已处理查看状态；尸体已不存在时关闭仍成功。
	[Message(OuterOpcode.M2C_MonsterDropViewResponse)]
	[ProtoContract]
	public partial class M2C_MonsterDropViewResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public List<DropInfo> Drops = new List<DropInfo>();

	}

// 客户端 -> 地图服：拾取当前地图中指定的公共掉落实例；已登记打开该尸体界面的玩家不再校验拾取距离，其余情况校验距离后入包。
// 按列表顺序逐项入包并优先叠加，首个放不下的实例及后续实例保留；容量不足返回 Prompt_PickUp_Over_Bag_Volume 对应的 Word_Prompt.Id。
	[ResponseType(nameof(M2C_PickItemResponse))]
	[Message(OuterOpcode.C2M_PickItemRequest)]
	[ProtoContract]
	public partial class C2M_PickItemRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public List<DropInfo> ItemIds = new List<DropInfo>();

		[ProtoMember(2)]
		public long MonsterId { get; set; }

	}

	[Message(OuterOpcode.M2C_PickItemResponse)]
	[ProtoContract]
	public partial class M2C_PickItemResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public List<long> RemoveIds = new List<long>();

	}

// 地图服 -> 正在查看这具尸体的客户端：移除已被领取的条目，不推送未打开尸体的掉落详情。
	[Message(OuterOpcode.M2C_MonsterDropsRemove)]
	[ProtoContract]
	public partial class M2C_MonsterDropsRemove: Object, IActorMessage
	{
		[ProtoMember(1)]
		public long MonsterId { get; set; }

		[ProtoMember(2)]
		public List<long> RemoveIds = new List<long>();

	}

//FuBen  end####################################################
//Task begin####################################################
// 客户端向地图服请求任务列表和完整分支记录，登录或重连后恢复同一份随机结果与任选结果。
	[ResponseType(nameof(M2C_TaskInitResponse))]
	[Message(OuterOpcode.C2M_TaskInitRequest)]
	[ProtoContract]
	public partial class C2M_TaskInitRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

	}

	[Message(OuterOpcode.M2C_TaskInitResponse)]
	[ProtoContract]
	public partial class M2C_TaskInitResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public List<TaskPro> RoleTaskList_2 = new List<TaskPro>();

		[ProtoMember(2)]
		public List<int> RoleComoleteTaskList_2 = new List<int>();

		[ProtoMember(3)]
		public List<TaskPro> RoleTaskList_1 = new List<TaskPro>();

		[ProtoMember(4)]
		public List<int> RoleComoleteTaskList_1 = new List<int>();

		[ProtoMember(6)]
		public int NextUnionWorkTaskId { get; set; }

		[ProtoMember(7)]
		public List<TaskBranchPro> TaskBranches = new List<TaskBranchPro>();

	}

// 客户端向地图服接取指定任务。任选分支复用本请求，接取成功后服务器记录选择并关闭同组其他分支。
	[ResponseType(nameof(M2C_TaskGetResponse))]
	[Message(OuterOpcode.C2M_TaskGetRequest)]
	[ProtoContract]
	public partial class C2M_TaskGetRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public int TaskId { get; set; }

		[ProtoMember(2)]
		public int TaskStatus { get; set; }

		[ProtoMember(3)]
		public int TaskTable { get; set; }

		[ProtoMember(4)]
		public int NpcId { get; set; }

	}

	[Message(OuterOpcode.M2C_TaskGetResponse)]
	[ProtoContract]
	public partial class M2C_TaskGetResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public TaskPro TaskPro { get; set; }

		[ProtoMember(2)]
		public int TaskTable { get; set; }

		[ProtoMember(3)]
		public List<TaskBranchPro> TaskBranches = new List<TaskBranchPro>();

	}

//放弃任务
	[ResponseType(nameof(M2C_TaskGiveUpResponse))]
	[Message(OuterOpcode.C2M_TaskGiveUpRequest)]
	[ProtoContract]
	public partial class C2M_TaskGiveUpRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public int TaskId { get; set; }

		[ProtoMember(2)]
		public int TaskTable { get; set; }

	}

	[Message(OuterOpcode.M2C_TaskGiveUpResponse)]
	[ProtoContract]
	public partial class M2C_TaskGiveUpResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

//追踪任务 / 取消追踪
	[ResponseType(nameof(M2C_TaskTrackResponse))]
	[Message(OuterOpcode.C2M_TaskTrackRequest)]
	[ProtoContract]
	public partial class C2M_TaskTrackRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public int TaskId { get; set; }

		[ProtoMember(2)]
		public int TaskTable { get; set; }

		[ProtoMember(3)]
		public int TrackStatus { get; set; }

	}

	[Message(OuterOpcode.M2C_TaskTrackResponse)]
	[ProtoContract]
	public partial class M2C_TaskTrackResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

// 客户端 -> 地图服：按角色实际任务状态查询找怪/NPC目标及当前地图到目标的传送点路线，不执行传送。
	[ResponseType(nameof(M2C_TaskNavigateResponse))]
	[Message(OuterOpcode.C2M_TaskNavigateRequest)]
	[ProtoContract]
	public partial class C2M_TaskNavigateRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public int TaskId { get; set; }

		[ProtoMember(2)]
		public int TaskTable { get; set; }

	}

// 地图服 -> 客户端：Error=0 时返回目标和路线；每次切图后重新查询，以当前进度为准。
	[Message(OuterOpcode.M2C_TaskNavigateResponse)]
	[ProtoContract]
	public partial class M2C_TaskNavigateResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public int SourceSceneId { get; set; }

		[ProtoMember(2)]
		public int CreatureId { get; set; }

		[ProtoMember(3)]
		public List<int> TeleportIds = new List<int>();

		[ProtoMember(4)]
		public bool NeedReturn { get; set; }

	}

//任务通知【目前用于对话完成】
	[ResponseType(nameof(M2C_TaskNoticeResponse))]
	[Message(OuterOpcode.C2M_TaskNoticeRequest)]
	[ProtoContract]
	public partial class C2M_TaskNoticeRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public int TaskId { get; set; }

		[ProtoMember(2)]
		public int TaskStatus { get; set; }

		[ProtoMember(3)]
		public int TaskTable { get; set; }

	}

	[Message(OuterOpcode.M2C_TaskNoticeResponse)]
	[ProtoContract]
	public partial class M2C_TaskNoticeResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

// 客户端通知地图服完成 NPC 对话，只推进对话条件。
	[ResponseType(nameof(M2C_TaskNpcTalkCompleteResponse))]
	[Message(OuterOpcode.C2M_TaskNpcTalkCompleteRequest)]
	[ProtoContract]
	public partial class C2M_TaskNpcTalkCompleteRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public int TaskId { get; set; }

		[ProtoMember(2)]
		public int NpcId { get; set; }

	}

	[Message(OuterOpcode.M2C_TaskNpcTalkCompleteResponse)]
	[ProtoContract]
	public partial class M2C_TaskNpcTalkCompleteResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

// 客户端向地图服提交 Task_1 的一个物品或装备子任务。300 按指定 ID 交齐数量，301 按大类和小类选一件，302 按 ID 列表选一件。
// 三种均校验配置的提交 NPC，不校验距离；扣需求量后按 Finish_Destroy_Id 清掉对应背包页该 ID 的全部剩余物品，再标记完成，不发奖励。
// 310 只检查持有，不调用此协议；配置 Finish_Destroy_Id 时在主任务交付清理，未配置不清理。
	[ResponseType(nameof(M2C_TaskRequirementCommitResponse))]
	[Message(OuterOpcode.C2M_TaskRequirementCommitRequest)]
	[ProtoContract]
	public partial class C2M_TaskRequirementCommitRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public int TaskId { get; set; }

		[ProtoMember(2)]
		public int RequirementIndex { get; set; }

		[ProtoMember(3)]
		public int NpcId { get; set; }

		[ProtoMember(4)]
		public long BagInfoID { get; set; }

	}

// 地图服返回本次交付结果。Error 为 0 表示已扣除并记录提交，背包和任务另行推送。
	[Message(OuterOpcode.M2C_TaskRequirementCommitResponse)]
	[ProtoContract]
	public partial class M2C_TaskRequirementCommitResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

// 客户端读条结束后向地图服发送一次采集请求。开始读条或中途取消时不发请求。
	[ResponseType(nameof(M2C_TaskGatherResponse))]
	[Message(OuterOpcode.C2M_TaskGatherRequest)]
	[ProtoContract]
	public partial class C2M_TaskGatherRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public int TaskId { get; set; }

		[ProtoMember(2)]
		public int RequirementIndex { get; set; }

		[ProtoMember(3)]
		public long UnitId { get; set; }

	}

// 地图服按 Interaction_Reward 的六段配置结算并消耗一次采集次数：第六段 0（留空默认 0）生成公共掉落，1 直接进背包。
// 奖励段数不是六段或参数非法时记录配置错误，不结算、不消耗次数。
// 自动进包失败会另推 M2C_TaskRewardBagFull，该奖励不补掉落，仍消耗次数；自动进包成功立即刷新任务，公共掉落拾取后刷新。
	[Message(OuterOpcode.M2C_TaskGatherResponse)]
	[ProtoContract]
	public partial class M2C_TaskGatherResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(2)]
		public int GatherNumber { get; set; }

		[ProtoMember(3)]
		public List<DropInfo> Drops = new List<DropInfo>();

	}

// 地图服 -> 客户端：击杀或采集的任务奖励选择自动进包，但对应背包放不下时推送。奖励已丢弃，不补公共掉落。
	[Message(OuterOpcode.M2C_TaskRewardBagFull)]
	[ProtoContract]
	public partial class M2C_TaskRewardBagFull: Object, IActorMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(1)]
		public int BagBelongId { get; set; }

	}

// 客户端向地图服提交整个任务并领取奖励，Task_1 必须先完成全部要求。
	[ResponseType(nameof(M2C_TaskCommitResponse))]
	[Message(OuterOpcode.C2M_TaskCommitRequest)]
	[ProtoContract]
	public partial class C2M_TaskCommitRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public int TaskId { get; set; }

		[ProtoMember(2)]
		public long BagInfoID { get; set; }

		[ProtoMember(3)]
		public int NpcId { get; set; }

		[ProtoMember(4)]
		public int RewardIndex { get; set; }

		[ProtoMember(5)]
		public int TaskTable { get; set; }

	}

	[Message(OuterOpcode.M2C_TaskCommitResponse)]
	[ProtoContract]
	public partial class M2C_TaskCommitResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public List<int> RoleComoleteTaskList_2 = new List<int>();

		[ProtoMember(2)]
		public List<int> RoleComoleteTaskList_1 = new List<int>();

		[ProtoMember(4)]
		public int NextUnionWorkTaskId { get; set; }

		[ProtoMember(5)]
		public List<RewardItem> RewardList = new List<RewardItem>();

		[ProtoMember(6)]
		public List<TaskBranchPro> TaskBranches = new List<TaskBranchPro>();

	}

	[Message(OuterOpcode.M2C_TaskUpdate)]
	[ProtoContract]
	public partial class M2C_TaskUpdate: Object, IActorMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public List<TaskPro> RoleTaskList_2 = new List<TaskPro>();

// 有值：只替换这些 Group 的展示条；空：整表覆盖（与登录下发一致）
		[ProtoMember(3)]
		public List<int> GroupIds = new List<int>();

		[ProtoMember(4)]
		public List<TaskPro> RoleTaskList_1 = new List<TaskPro>();

		[ProtoMember(7)]
		public int NextUnionWorkTaskId { get; set; }

		[ProtoMember(8)]
		public List<int> RoleComoleteTaskList_1 = new List<int>();

		[ProtoMember(9)]
		public List<TaskBranchPro> TaskBranches = new List<TaskBranchPro>();

	}

// Task_1 分支记录，按前置任务分别保存。全开无需记录；随机在前置交付时记录，任选在后继接取成功时记录。
	[Message(OuterOpcode.TaskBranchPro)]
	[ProtoContract]
	public partial class TaskBranchPro: Object
	{
		[ProtoMember(1)]
		public int ParentTaskId { get; set; }

		[ProtoMember(2)]
		public int SelectedTaskId { get; set; }

	}

// Task_1 单个子任务进度，随任务存档、登录同步和任务更新下发。
	[Message(OuterOpcode.TaskRequirementPro)]
	[ProtoContract]
	public partial class TaskRequirementPro: Object
	{
		[ProtoMember(1)]
		public int RequirementIndex { get; set; }

		[ProtoMember(2)]
		public int Progress { get; set; }

		[ProtoMember(3)]
		public bool Completed { get; set; }

		[ProtoMember(4)]
		public int SubmittedItemId { get; set; }

	}

// 任务进度。Task_1 使用 Requirements，Task_2 沿用单个计数。
	[Message(OuterOpcode.TaskPro)]
	[ProtoContract]
	public partial class TaskPro: Object
	{
		[ProtoMember(1)]
		public int taskID { get; set; }

		[ProtoMember(2)]
		public int taskTargetNum_1 { get; set; }

		[ProtoMember(3)]
		public int taskStatus { get; set; }

		[ProtoMember(4)]
		public int TrackStatus { get; set; }

		[ProtoMember(7)]
		public int FubenId { get; set; }

		[ProtoMember(8)]
		public int WaveId { get; set; }

		[ProtoMember(14)]
		public List<TaskRequirementPro> Requirements = new List<TaskRequirementPro>();

	}

//Task  end####################################################
//Mail begin####################################################
	[Message(OuterOpcode.M2C_UpdateMailInfo)]
	[ProtoContract]
	public partial class M2C_UpdateMailInfo: Object, IActorMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public List<MailInfo> MailInfos = new List<MailInfo>();

	}

	[Message(OuterOpcode.MailInfo)]
	[ProtoContract]
	public partial class MailInfo: Object
	{
		[ProtoMember(1)]
		public int Status { get; set; }

		[ProtoMember(2)]
		public int ConfigId { get; set; }

		[ProtoMember(3)]
		public long MailId { get; set; }

		[ProtoMember(7)]
		public List<BagInfo> ItemList = new List<BagInfo>();

		[ProtoMember(8)]
		public long ValidTime { get; set; }

		[ProtoMember(9)]
		public string Form { get; set; }

		[ProtoMember(10)]
		public List<string> ParamList = new List<string>();

		[ProtoMember(11)]
		public bool IsRead { get; set; }

		[ProtoMember(12)]
		public bool RewardReceived { get; set; }

		[ProtoMember(13)]
		public int BelongId { get; set; }

		[ProtoMember(14)]
		public long SendTime { get; set; }

		[ProtoMember(16)]
		public List<IntLongPair> ResourceList = new List<IntLongPair>();

	}

//客户端 -> 地图服：一键领取当前页签，发放未领奖励并标已读；正常邮件保留，过期或附件 ItemType=0 的旧邮件删除
	[ResponseType(nameof(M2C_ReceiveAllMailResponse))]
	[Message(OuterOpcode.C2M_ReceiveAllMailRequest)]
	[ProtoContract]
	public partial class C2M_ReceiveAllMailRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public int BelongId { get; set; }

	}

	[Message(OuterOpcode.M2C_ReceiveAllMailResponse)]
	[ProtoContract]
	public partial class M2C_ReceiveAllMailResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

//删除当前邮件
	[ResponseType(nameof(M2C_DeleteMailResponse))]
	[Message(OuterOpcode.C2M_DeleteMailRequest)]
	[ProtoContract]
	public partial class C2M_DeleteMailRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long MailId { get; set; }

	}

	[Message(OuterOpcode.M2C_DeleteMailResponse)]
	[ProtoContract]
	public partial class M2C_DeleteMailResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

//已读邮件，直达邮件服
	[ResponseType(nameof(Mail2C_ReadMailResponse))]
	[Message(OuterOpcode.C2Mail_ReadMailRequest)]
	[ProtoContract]
	public partial class C2Mail_ReadMailRequest: Object, IMailActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long MailId { get; set; }

	}

	[Message(OuterOpcode.Mail2C_ReadMailResponse)]
	[ProtoContract]
	public partial class Mail2C_ReadMailResponse: Object, IMailActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

//GM邮件
	[ResponseType(nameof(E2C_GMEMailResponse))]
	[Message(OuterOpcode.C2E_GMEMailRequest)]
	[ProtoContract]
	public partial class C2E_GMEMailRequest: Object, IMailActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(2)]
		public string MailInfo { get; set; }

	}

	[Message(OuterOpcode.E2C_GMEMailResponse)]
	[ProtoContract]
	public partial class E2C_GMEMailResponse: Object, IMailActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

//客户端 -> 地图服：领取指定邮件附件；过期或附件 ItemType=0 的旧邮件删除并返回 Prompt_Mail_Not_Exist，客户端刷新列表
	[ResponseType(nameof(M2C_ReceiveMailResponse))]
	[Message(OuterOpcode.C2M_ReceiveMailRequest)]
	[ProtoContract]
	public partial class C2M_ReceiveMailRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long MailId { get; set; }

	}

	[Message(OuterOpcode.M2C_ReceiveMailResponse)]
	[ProtoContract]
	public partial class M2C_ReceiveMailResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[ResponseType(nameof(M2C_DeleteAllMailResponse))]
	[Message(OuterOpcode.C2M_DeleteAllMailRequest)]
	[ProtoContract]
	public partial class C2M_DeleteAllMailRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public int BelongId { get; set; }

	}

	[Message(OuterOpcode.M2C_DeleteAllMailResponse)]
	[ProtoContract]
	public partial class M2C_DeleteAllMailResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[ResponseType(nameof(Mail2C_GetAllMailResponse))]
	[Message(OuterOpcode.C2Mail_GetAllMailRequest)]
	[ProtoContract]
	public partial class C2Mail_GetAllMailRequest: Object, IMailActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

	}

	[Message(OuterOpcode.Mail2C_GetAllMailResponse)]
	[ProtoContract]
	public partial class Mail2C_GetAllMailResponse: Object, IMailActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public List<MailInfo> MailInfos = new List<MailInfo>();

	}

//Mail  end####################################################
//Battle  end####################################################
// 击退/击飞表现包。服务器已落到终点，客户端按时长自己插值，不走寻路。
	[Message(OuterOpcode.M2C_HitFly)]
	[ProtoContract]
	public partial class M2C_HitFly: Object, IActorMessage
	{
		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long UnitId { get; set; }

		[ProtoMember(2)]
		public float StartX { get; set; }

		[ProtoMember(3)]
		public float StartY { get; set; }

		[ProtoMember(4)]
		public float StartZ { get; set; }

		[ProtoMember(5)]
		public float DestX { get; set; }

		[ProtoMember(6)]
		public float DestY { get; set; }

		[ProtoMember(7)]
		public float DestZ { get; set; }

		[ProtoMember(8)]
		public int DurationMs { get; set; }

	}

//终止技能
	[Message(OuterOpcode.M2C_UnitFinishSkill)]
	[ProtoContract]
	public partial class M2C_UnitFinishSkill: Object, IActorMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long UnitId { get; set; }

	}

// 客户端向地图服务端请求施法；SkillID 保留原技能身份，服务端根据自身 Buff 状态重新计算 RealSkillID。
	[ResponseType(nameof(M2C_SkillCmd))]
	[Message(OuterOpcode.C2M_SkillCmd)]
	[ProtoContract]
	public partial class C2M_SkillCmd: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public int SkillID { get; set; }

		[ProtoMember(2)]
		public long TargetID { get; set; }

		[ProtoMember(3)]
		public int TargetAngle { get; set; }

		[ProtoMember(4)]
		public float TargetDistance { get; set; }

		[ProtoMember(5)]
		public int RealSkillID { get; set; }

		[ProtoMember(6)]
		public int ItemId { get; set; }

		[ProtoMember(7)]
		public float SingValue { get; set; }

	}

// 地图服务端回复客户端本次施法是否被接受；冷却由客户端公共 CD 与独立个人 CD 通知处理。
	[Message(OuterOpcode.M2C_SkillCmd)]
	[ProtoContract]
	public partial class M2C_SkillCmd: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

// 地图服务端向客户端广播施法动作和特效；不携带冷却数据。
	[Message(OuterOpcode.M2C_UnitUseSkill)]
	[ProtoContract]
	public partial class M2C_UnitUseSkill: Object, IActorMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(94)]
		public long UnitId { get; set; }

		[ProtoMember(1)]
		public int SkillID { get; set; }

		[ProtoMember(3)]
		public int TargetAngle { get; set; }

		[ProtoMember(4)]
		public List<SkillInfo> SkillInfos = new List<SkillInfo>();

		[ProtoMember(6)]
		public int ItemId { get; set; }

	}

// 地图服务端在 Time_1 生效点单独通知施法者个人 CD；子弹技能在发射时通知，不等待命中。
// Time_1 前被打断的技能不发送；公共 CD 由客户端按 Group / GroupCD 自行启动和判断。
// GM 清空 CD 时，服务端向当前玩家发送 SkillID=0、CDEndTime=0，客户端清空个人及组 CD。
	[Message(OuterOpcode.M2C_SkillCD)]
	[ProtoContract]
	public partial class M2C_SkillCD: Object, IActorMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long UnitId { get; set; }

		[ProtoMember(2)]
		public int SkillID { get; set; }

		[ProtoMember(3)]
		public long CDEndTime { get; set; }

	}

// 服务端向施法方、受击方玩家推送命中结果，用于客户端伤害、治疗及未命中飘字。
	[Message(OuterOpcode.M2C_InformClientHit)]
	[ProtoContract]
	public partial class M2C_InformClientHit: Object, IActorMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

// 受击或接受治疗的目标单位 ID。
		[ProtoMember(1)]
		public long UnitId { get; set; }

// 命中结果，取值对应 SkillEditorHitResult 枚举。
		[ProtoMember(2)]
		public int HitType { get; set; }

// 伤害或治疗量，非负整数；未命中类结果为 0，最大为 int32.MaxValue。
		[ProtoMember(3)]
		public int HitValue { get; set; }

// 产生本次命中结果的技能 ID，用于关联客户端飘字与技能计时。
		[ProtoMember(4)]
		public int SkillId { get; set; }

	}

// 服务端生成并随技能广播下发的施法实例；原技能身份与实际执行技能分别保存。
	[Message(OuterOpcode.SkillInfo)]
	[ProtoContract]
	public partial class SkillInfo: Object
	{
		[ProtoMember(2)]
		public long TargetID { get; set; }

		[ProtoMember(3)]
		public int TargetAngle { get; set; }

		[ProtoMember(5)]
		public int RealSkillID { get; set; }

		[ProtoMember(6)]
		public float PosX { get; set; }

		[ProtoMember(7)]
		public float PosY { get; set; }

		[ProtoMember(8)]
		public float PosZ { get; set; }

		[ProtoMember(11)]
		public long SkillBeginTime { get; set; }

		[ProtoMember(12)]
		public long SkillEndTime { get; set; }

		[ProtoMember(13)]
		public float SingValue { get; set; }

		[ProtoMember(14)]
		public int SkillID { get; set; }

	}

	[Message(OuterOpcode.C2M_CreateSpiling)]
	[ProtoContract]
	public partial class C2M_CreateSpiling: Object, IActorLocationMessage
	{
		[ProtoMember(2)]
		public float X { get; set; }

		[ProtoMember(3)]
		public float Y { get; set; }

		[ProtoMember(4)]
		public float Z { get; set; }

//所归属的父实体id
		[ProtoMember(5)]
		public long ParentUnitId { get; set; }

		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(94)]
		public long Id { get; set; }

	}

	[Message(OuterOpcode.M2C_UnitNumericUpdate)]
	[ProtoContract]
	public partial class M2C_UnitNumericUpdate: Object, IActorMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(94)]
		public long UnitId { get; set; }

		[ProtoMember(1)]
		public int SkillId { get; set; }

		[ProtoMember(2)]
		public int NumericType { get; set; }

		[ProtoMember(3)]
		public long OldValue { get; set; }

		[ProtoMember(4)]
		public long NewValue { get; set; }

		[ProtoMember(5)]
		public int DamgeType { get; set; }

		[ProtoMember(6)]
		public long AttackId { get; set; }

	}

	[Message(OuterOpcode.M2C_SyncUnitPos)]
	[ProtoContract]
	public partial class M2C_SyncUnitPos: Object, IActorMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(94)]
		public long UnitId { get; set; }

		[ProtoMember(2)]
		public float PosX { get; set; }

		[ProtoMember(3)]
		public float PosY { get; set; }

		[ProtoMember(4)]
		public float PosZ { get; set; }

	}

	[Message(OuterOpcode.M2C_CreateDropItems)]
	[ProtoContract]
	public partial class M2C_CreateDropItems: Object, IActorMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(94)]
		public long UnitId { get; set; }

		[ProtoMember(1)]
		public List<DropInfo> Drops = new List<DropInfo>();

	}

	[Message(OuterOpcode.DropInfo)]
	[ProtoContract]
	public partial class DropInfo: Object
	{
		[ProtoMember(1)]
		public long UnitId { get; set; }

		[ProtoMember(3)]
		public int ItemID { get; set; }

		[ProtoMember(4)]
		public int ItemNum { get; set; }

		[ProtoMember(5)]
		public float X { get; set; }

		[ProtoMember(6)]
		public float Y { get; set; }

		[ProtoMember(7)]
		public float Z { get; set; }

		[ProtoMember(8)]
		public int DropType { get; set; }

		[ProtoMember(9)]
		public int CellIndex { get; set; }

		[ProtoMember(10)]
		public long BeKillId { get; set; }

		[ProtoMember(11)]
		public int ItemType { get; set; }

		[ProtoMember(12)]
		public int ItemFlags { get; set; }

		[ProtoMember(13)]
		public BagInfo EquipInfo { get; set; }

	}

	[Message(OuterOpcode.TeleportInfo)]
	[ProtoContract]
	public partial class TeleportInfo: Object
	{
		[ProtoMember(1)]
		public long UnitId { get; set; }

		[ProtoMember(2)]
		public int Direction { get; set; }

		[ProtoMember(3)]
		public int CellIndex { get; set; }

		[ProtoMember(5)]
		public float X { get; set; }

		[ProtoMember(6)]
		public float Y { get; set; }

		[ProtoMember(7)]
		public float Z { get; set; }

		[ProtoMember(8)]
		public int TransferId { get; set; }

	}

	[Message(OuterOpcode.NpcInfo)]
	[ProtoContract]
	public partial class NpcInfo: Object
	{
		[ProtoMember(1)]
		public long UnitId { get; set; }

		[ProtoMember(2)]
		public int NpcID { get; set; }

		[ProtoMember(5)]
		public float X { get; set; }

		[ProtoMember(6)]
		public float Y { get; set; }

		[ProtoMember(7)]
		public float Z { get; set; }

	}

// 吟唱同步（开箱动作暂仍走此协议）。Buff 加的状态不走这里，客户端/服务器各自 StateTypeAdd/Remove。
	[Message(OuterOpcode.C2M_SingingUpdate)]
	[ProtoContract]
	public partial class C2M_SingingUpdate: Object, IActorLocationMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(2)]
		public long StateType { get; set; }

		[ProtoMember(3)]
		public int StateOperateType { get; set; }

		[ProtoMember(4)]
		public int StateTime { get; set; }

		[ProtoMember(5)]
		public string StateValue { get; set; }

	}

	[Message(OuterOpcode.M2C_SingingUpdate)]
	[ProtoContract]
	public partial class M2C_SingingUpdate: Object, IActorMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long UnitId { get; set; }

		[ProtoMember(2)]
		public long StateType { get; set; }

		[ProtoMember(3)]
		public int StateOperateType { get; set; }

		[ProtoMember(4)]
		public int StateTime { get; set; }

		[ProtoMember(5)]
		public string StateValue { get; set; }

	}

	[Message(OuterOpcode.UnitBuffInfo)]
	[ProtoContract]
	public partial class UnitBuffInfo: Object
	{
		[ProtoMember(1)]
		public int BuffID { get; set; }

		[ProtoMember(2)]
		public long UnitIdBelongTo { get; set; }

		[ProtoMember(4)]
		public int BuffOperateType { get; set; }

		[ProtoMember(5)]
		public List<float> TargetPostion = new List<float>();

		[ProtoMember(6)]
		public long BuffEndTime { get; set; }

		[ProtoMember(7)]
		public string Spellcaster { get; set; }

		[ProtoMember(8)]
		public int UnitType { get; set; }

		[ProtoMember(9)]
		public int UnitConfigId { get; set; }

		[ProtoMember(10)]
		public int SkillId { get; set; }

	}

// 服务端 → 客户端：新增、刷新或叠加 BUFF；客户端更新表现与层数，不执行服务端技能树。
	[Message(OuterOpcode.M2C_UnitBuffUpdate)]
	[ProtoContract]
	public partial class M2C_UnitBuffUpdate: Object, IActorMessage
	{
		[ProtoMember(1)]
		public int BuffID { get; set; }

		[ProtoMember(2)]
		public long UnitIdBelongTo { get; set; }

		[ProtoMember(4)]
		public int BuffOperateType { get; set; }

		[ProtoMember(5)]
		public List<float> TargetPostion = new List<float>();

		[ProtoMember(6)]
		public long BuffEndTime { get; set; }

		[ProtoMember(7)]
		public string Spellcaster { get; set; }

		[ProtoMember(8)]
		public int UnitType { get; set; }

		[ProtoMember(9)]
		public int UnitConfigId { get; set; }

		[ProtoMember(10)]
		public int SkillId { get; set; }

		[ProtoMember(11)]
		public long UnitIdFrom { get; set; }

		[ProtoMember(12)]
		public int InstanceId { get; set; }

		[ProtoMember(13)]
		public int StackCount { get; set; }

	}

	[Message(OuterOpcode.M2C_UnitBuffRemove)]
	[ProtoContract]
	public partial class M2C_UnitBuffRemove: Object, IActorMessage
	{
		[ProtoMember(1)]
		public int BuffID { get; set; }

		[ProtoMember(2)]
		public long UnitIdBelongTo { get; set; }

		[ProtoMember(12)]
		public int InstanceId { get; set; }

	}

	[Message(OuterOpcode.M2C_UnitBuffStatus)]
	[ProtoContract]
	public partial class M2C_UnitBuffStatus: Object, IActorMessage
	{
		[ProtoMember(1)]
		public int BuffID { get; set; }

		[ProtoMember(2)]
		public string FlyText { get; set; }

		[ProtoMember(3)]
		public int FlyType { get; set; }

		[ProtoMember(4)]
		public long UnitID { get; set; }

		[ProtoMember(12)]
		public int InstanceId { get; set; }

	}

//开启宝箱
	[ResponseType(nameof(M2C_OpenBoxResponse))]
	[Message(OuterOpcode.C2M_OpenBoxRequest)]
	[ProtoContract]
	public partial class C2M_OpenBoxRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long UnitId { get; set; }

	}

	[Message(OuterOpcode.M2C_OpenBoxResponse)]
	[ProtoContract]
	public partial class M2C_OpenBoxResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

//技能打断
	[Message(OuterOpcode.C2M_SkillInterruptRequest)]
	[ProtoContract]
	public partial class C2M_SkillInterruptRequest: Object, IActorLocationMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public int SkillID { get; set; }

	}

	[Message(OuterOpcode.M2C_SkillInterruptResult)]
	[ProtoContract]
	public partial class M2C_SkillInterruptResult: Object, IActorMessage
	{
		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long UnitId { get; set; }

		[ProtoMember(2)]
		public int SkillId { get; set; }

	}

//重连成功刷新Unit
	[Message(OuterOpcode.C2M_RefreshUnitRequest)]
	[ProtoContract]
	public partial class C2M_RefreshUnitRequest: Object, IActorLocationMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

	}

//Battle  end####################################################
	[ResponseType(nameof(M2C_SkillXuanZhuanResponse))]
	[Message(OuterOpcode.C2M_SkillXuanZhuanRequest)]
	[ProtoContract]
	public partial class C2M_SkillXuanZhuanRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public int Angle { get; set; }

	}

	[Message(OuterOpcode.M2C_SkillXuanZhuanResponse)]
	[ProtoContract]
	public partial class M2C_SkillXuanZhuanResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

		[ProtoMember(1)]
		public int Angle { get; set; }

		[ProtoMember(2)]
		public long UnitID { get; set; }

	}

	[Message(OuterOpcode.M2C_SkillXuanZhuanMessage)]
	[ProtoContract]
	public partial class M2C_SkillXuanZhuanMessage: Object, IActorMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public int Angle { get; set; }

		[ProtoMember(2)]
		public long UnitID { get; set; }

	}

//SkillSet begin####################################################
	[Message(OuterOpcode.SkillSetInfo)]
	[ProtoContract]
	public partial class SkillSetInfo: Object
	{
		[ProtoMember(1)]
		public List<SkillPro> SkillList = new List<SkillPro>();

		[ProtoMember(2)]
		public List<int> TianFuList = new List<int>();

		[ProtoMember(4)]
		public List<int> TianFuList1 = new List<int>();

		[ProtoMember(5)]
		public int TianFuPlan { get; set; }

		[ProtoMember(6)]
		public List<SkillBarSlot> SkillBarList = new List<SkillBarSlot>();

		[ProtoMember(7)]
		public List<SkillBarSlot> SkillBarList1 = new List<SkillBarSlot>();

		[ProtoMember(8)]
		public int SkillBarPlan { get; set; }

	}

	[ResponseType(nameof(M2C_ChangeOccTwoResponse))]
//转换第二职业
	[Message(OuterOpcode.C2M_ChangeOccTwoRequest)]
	[ProtoContract]
	public partial class C2M_ChangeOccTwoRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public int OccTwoID { get; set; }

	}

	[Message(OuterOpcode.M2C_ChangeOccTwoResponse)]
	[ProtoContract]
	public partial class M2C_ChangeOccTwoResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

	}

	[ResponseType(nameof(M2C_SkillInitResponse))]
//技能升级
	[Message(OuterOpcode.C2M_SkillInitRequest)]
	[ProtoContract]
	public partial class C2M_SkillInitRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

	}

	[Message(OuterOpcode.M2C_SkillInitResponse)]
	[ProtoContract]
	public partial class M2C_SkillInitResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

		[ProtoMember(1)]
		public SkillSetInfo SkillSetInfo { get; set; }

	}

	[ResponseType(nameof(M2C_SkillUp))]
//技能升级
	[Message(OuterOpcode.C2M_SkillUp)]
	[ProtoContract]
	public partial class C2M_SkillUp: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public int SkillID { get; set; }

	}

	[Message(OuterOpcode.M2C_SkillUp)]
	[ProtoContract]
	public partial class M2C_SkillUp: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

		[ProtoMember(1)]
		public int NewSkillID { get; set; }

	}

	[ResponseType(nameof(M2C_SkillSet))]
//技能设置（天下3：装配到 Position+Direction；同一技能可装多个槽；SkillID=0 表示卸下该槽）
	[Message(OuterOpcode.C2M_SkillSet)]
	[ProtoContract]
	public partial class C2M_SkillSet: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public int SkillID { get; set; }

		[ProtoMember(2)]
		public int Position { get; set; }

		[ProtoMember(3)]
		public int SkillType { get; set; }

		[ProtoMember(4)]
		public int Direction { get; set; }

	}

	[Message(OuterOpcode.M2C_SkillSet)]
	[ProtoContract]
	public partial class M2C_SkillSet: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

	}

	[ResponseType(nameof(M2C_SkillOperation))]
//技能操作
	[Message(OuterOpcode.C2M_SkillOperation)]
	[ProtoContract]
	public partial class C2M_SkillOperation: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public int SkillID { get; set; }

		[ProtoMember(3)]
		public int OperationType { get; set; }

		[ProtoMember(4)]
		public string OperationValue { get; set; }

	}

	[Message(OuterOpcode.M2C_SkillOperation)]
	[ProtoContract]
	public partial class M2C_SkillOperation: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

	}

//技能列表（拥有的技能；栏位占用见 SkillBarSlot）
	[Message(OuterOpcode.SkillPro)]
	[ProtoContract]
	public partial class SkillPro: Object
	{
		[ProtoMember(1)]
		public int SkillID { get; set; }

		[ProtoMember(3)]
		public int SkillSetType { get; set; }

		[ProtoMember(4)]
		public int Actived { get; set; }

		[ProtoMember(5)]
		public int SkillSource { get; set; }

		[ProtoMember(6)]
		public int ParamId { get; set; }

		[ProtoMember(7)]
		public int MagicQulity { get; set; }

		[ProtoMember(8)]
		public long BagInfoId { get; set; }

		[ProtoMember(9)]
		public int Level { get; set; }

	}

//技能栏装配槽（天下3：同一技能可占用多个 Position/Direction）
	[Message(OuterOpcode.SkillBarSlot)]
	[ProtoContract]
	public partial class SkillBarSlot: Object
	{
		[ProtoMember(1)]
		public int Position { get; set; }

		[ProtoMember(2)]
		public int Direction { get; set; }

		[ProtoMember(3)]
		public int SkillID { get; set; }

		[ProtoMember(4)]
		public int SkillType { get; set; }

	}

	[ResponseType(nameof(M2C_SkillBarPlanResponse))]
//切换技能栏方案
	[Message(OuterOpcode.C2M_SkillBarPlanRequest)]
	[ProtoContract]
	public partial class C2M_SkillBarPlanRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public int SkillBarPlan { get; set; }

	}

	[Message(OuterOpcode.M2C_SkillBarPlanResponse)]
	[ProtoContract]
	public partial class M2C_SkillBarPlanResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

//技能天赋更新
	[Message(OuterOpcode.M2C_SkillSetMessage)]
	[ProtoContract]
	public partial class M2C_SkillSetMessage: Object, IActorMessage
	{
		[ProtoMember(1)]
		public SkillSetInfo SkillSetInfo { get; set; }

	}

//SkillSet  end####################################################
//PetFuben begin####################################################
//PetFuben  end####################################################
//VIP begin####################################################
	[ResponseType(nameof(M2C_VipDailyClaimResponse))]
//VIP专属福利每日领取
	[Message(OuterOpcode.C2M_VipDailyClaimRequest)]
	[ProtoContract]
	public partial class C2M_VipDailyClaimRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

	}

	[Message(OuterOpcode.M2C_VipDailyClaimResponse)]
	[ProtoContract]
	public partial class M2C_VipDailyClaimResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[ResponseType(nameof(M2C_VipPrivilegeClaimResponse))]
//VIP特权福利领取（一次性，按等级）
	[Message(OuterOpcode.C2M_VipPrivilegeClaimRequest)]
	[ProtoContract]
	public partial class C2M_VipPrivilegeClaimRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public int VipLevel { get; set; }

	}

	[Message(OuterOpcode.M2C_VipPrivilegeClaimResponse)]
	[ProtoContract]
	public partial class M2C_VipPrivilegeClaimResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[ResponseType(nameof(M2C_VipGiftBuyResponse))]
//VIP特权礼包购买（一次性，按等级）
	[Message(OuterOpcode.C2M_VipGiftBuyRequest)]
	[ProtoContract]
	public partial class C2M_VipGiftBuyRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public int VipLevel { get; set; }

	}

	[Message(OuterOpcode.M2C_VipGiftBuyResponse)]
	[ProtoContract]
	public partial class M2C_VipGiftBuyResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

//VIP  end####################################################
//Team begin####################################################
	[Message(OuterOpcode.TeamInfo)]
	[ProtoContract]
	public partial class TeamInfo: Object
	{
		[ProtoMember(1)]
		public int SceneId { get; set; }

		[ProtoMember(2)]
		public List<TeamPlayerInfo> PlayerList = new List<TeamPlayerInfo>();

		[ProtoMember(3)]
		public long TeamId { get; set; }

//当前组队副本实例 Id；未创建或结束为 0，阶段通过 FubenState 判断。
		[ProtoMember(4)]
		public long FubenInstanceId { get; set; }

//组队副本场景 Id。创建副本时和 FubenInstanceId 一起写入，副本结束清 0。
		[ProtoMember(5)]
		public long FubenUUId { get; set; }

		[ProtoMember(6)]
		public int FubenType { get; set; }

		[ProtoMember(7)]
		public int LevelMin { get; set; }

		[ProtoMember(8)]
		public int LevelMax { get; set; }

		[ProtoMember(9)]
		public string RecruitMsg { get; set; }

//组队副本实际创建的 Unix 毫秒时间戳；申请中、取消或结束后为 0。到期时间按本字段 + Scene.Limit_Time（秒）*1000 计算，Limit_Time=0 表示不限时。
		[ProtoMember(10)]
		public long FubenCreateTime { get; set; }

//当前副本阶段，由服务端同步：0=待申请，1=申请中，2=已开启。结束或放弃后恢复 0。
		[ProtoMember(11)]
		public int FubenState { get; set; }

//申请预计完成的 Unix 毫秒时间戳；非申请中为 0，实际可进入以服务端阶段推送为准。
		[ProtoMember(12)]
		public long FubenApplyEndTime { get; set; }

	}

	[Message(OuterOpcode.TeamPlayerInfo)]
	[ProtoContract]
	public partial class TeamPlayerInfo: Object
	{
		[ProtoMember(1)]
		public int RoleHeadId { get; set; }

		[ProtoMember(2)]
		public int PlayerLv { get; set; }

		[ProtoMember(3)]
		public int WeaponId { get; set; }

		[ProtoMember(4)]
		public string PlayerName { get; set; }

		[ProtoMember(5)]
		public long UserID { get; set; }

		[ProtoMember(6)]
		public int Damage { get; set; }

		[ProtoMember(7)]
		public long Combat { get; set; }

		[ProtoMember(8)]
		public int Occ { get; set; }

		[ProtoMember(9)]
		public int InFuben { get; set; }

		[ProtoMember(10)]
		public int RobotId { get; set; }

		[ProtoMember(11)]
		public int OccTwo { get; set; }

//旧的队员准备标记。申请副本不再读写。
		[ProtoMember(12)]
		public int Prepare { get; set; }

		[ProtoMember(13)]
		public int Followe { get; set; }

		[ProtoMember(14)]
		public int RoleHeadFrame { get; set; }

		[ProtoMember(15)]
		public List<int> FashionIds = new List<int>();

		[ProtoMember(16)]
		public int VipLevel { get; set; }

		[ProtoMember(17)]
		public int TitleId { get; set; }

	}

//创建队伍
	[ResponseType(nameof(T2C_TeamCreateResponse))]
	[Message(OuterOpcode.C2T_TeamCreateRequest)]
	[ProtoContract]
	public partial class C2T_TeamCreateRequest: Object, ITeamActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public TeamPlayerInfo TeamPlayerInfo { get; set; }

	}

	[Message(OuterOpcode.T2C_TeamCreateResponse)]
	[ProtoContract]
	public partial class T2C_TeamCreateResponse: Object, ITeamActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

//获取自己的队伍
	[ResponseType(nameof(T2C_TeamInfoResponse))]
	[Message(OuterOpcode.C2T_TeamInfoRequest)]
	[ProtoContract]
	public partial class C2T_TeamInfoRequest: Object, ITeamActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long UserId { get; set; }

	}

	[Message(OuterOpcode.T2C_TeamInfoResponse)]
	[ProtoContract]
	public partial class T2C_TeamInfoResponse: Object, ITeamActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public TeamInfo TeamInfo { get; set; }

	}

//队伍列表。只返回已发布招募的队伍：SceneId > 0 且 LevelMax > 0
	[ResponseType(nameof(T2C_TeamListResponse))]
	[Message(OuterOpcode.C2T_TeamListRequest)]
	[ProtoContract]
	public partial class C2T_TeamListRequest: Object, ITeamActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long UserId { get; set; }

	}

	[Message(OuterOpcode.T2C_TeamListResponse)]
	[ProtoContract]
	public partial class T2C_TeamListResponse: Object, ITeamActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public List<TeamInfo> TeamList = new List<TeamInfo>();

	}

//发布招募：无队伍则创建。Shout=0 只改队伍信息不发世界聊天，=1 发世界频道
	[ResponseType(nameof(T2C_TeamRecruitResponse))]
	[Message(OuterOpcode.C2T_TeamRecruitRequest)]
	[ProtoContract]
	public partial class C2T_TeamRecruitRequest: Object, ITeamActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public int SceneId { get; set; }

		[ProtoMember(2)]
		public int LevelMin { get; set; }

		[ProtoMember(3)]
		public int LevelMax { get; set; }

		[ProtoMember(4)]
		public string RecruitMsg { get; set; }

		[ProtoMember(5)]
		public int Shout { get; set; }

		[ProtoMember(6)]
		public TeamPlayerInfo TeamPlayerInfo { get; set; }

	}

	[Message(OuterOpcode.T2C_TeamRecruitResponse)]
	[ProtoContract]
	public partial class T2C_TeamRecruitResponse: Object, ITeamActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[ResponseType(nameof(M2C_TeamerPositionResponse))]
	[Message(OuterOpcode.C2M_TeamerPositionRequest)]
	[ProtoContract]
	public partial class C2M_TeamerPositionRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

	}

	[Message(OuterOpcode.M2C_TeamerPositionResponse)]
	[ProtoContract]
	public partial class M2C_TeamerPositionResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public List<UnitInfo> UnitList = new List<UnitInfo>();

	}

//邀请组队
	[ResponseType(nameof(T2C_TeamInviteResponse))]
	[Message(OuterOpcode.C2T_TeamInviteRequest)]
	[ProtoContract]
	public partial class C2T_TeamInviteRequest: Object, ITeamActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long UserID { get; set; }

		[ProtoMember(2)]
		public TeamPlayerInfo TeamPlayerInfo { get; set; }

	}

	[Message(OuterOpcode.T2C_TeamInviteResponse)]
	[ProtoContract]
	public partial class T2C_TeamInviteResponse: Object, ITeamActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

//邀请回复
	[ResponseType(nameof(T2C_TeamInviteReplyResponse))]
	[Message(OuterOpcode.C2T_TeamInviteReplyRequest)]
	[ProtoContract]
	public partial class C2T_TeamInviteReplyRequest: Object, ITeamActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public TeamPlayerInfo TeamPlayerInfo_1 { get; set; }

		[ProtoMember(2)]
		public TeamPlayerInfo TeamPlayerInfo_2 { get; set; }

		[ProtoMember(3)]
		public int ReplyCode { get; set; }

	}

	[Message(OuterOpcode.T2C_TeamInviteReplyResponse)]
	[ProtoContract]
	public partial class T2C_TeamInviteReplyResponse: Object, ITeamActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

//离开组队
	[ResponseType(nameof(T2C_TeamLeaveResponse))]
	[Message(OuterOpcode.C2T_TeamLeaveRequest)]
	[ProtoContract]
	public partial class C2T_TeamLeaveRequest: Object, ITeamActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long UserId { get; set; }

	}

	[Message(OuterOpcode.T2C_TeamLeaveResponse)]
	[ProtoContract]
	public partial class T2C_TeamLeaveResponse: Object, ITeamActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

//解散队伍（队长）
	[ResponseType(nameof(T2C_TeamDismissResponse))]
	[Message(OuterOpcode.C2T_TeamDismissRequest)]
	[ProtoContract]
	public partial class C2T_TeamDismissRequest: Object, ITeamActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long UserId { get; set; }

	}

	[Message(OuterOpcode.T2C_TeamDismissResponse)]
	[ProtoContract]
	public partial class T2C_TeamDismissResponse: Object, ITeamActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

//踢出队伍
	[ResponseType(nameof(T2C_TeamKickOutResponse))]
	[Message(OuterOpcode.C2T_TeamKickOutRequest)]
	[ProtoContract]
	public partial class C2T_TeamKickOutRequest: Object, ITeamActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long UserId { get; set; }

	}

	[Message(OuterOpcode.T2C_TeamKickOutResponse)]
	[ProtoContract]
	public partial class T2C_TeamKickOutResponse: Object, ITeamActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[Message(OuterOpcode.M2C_TeamUpdateResult)]
	[ProtoContract]
	public partial class M2C_TeamUpdateResult: Object, IActorMessage
	{
		[ProtoMember(1)]
		public TeamInfo TeamInfo { get; set; }

	}

//组队服 -> 队伍内在线客户端：成员等级变化通知；仅更新当前队伍内该成员的等级，无业务回包。
	[Message(OuterOpcode.M2C_TeamPlayerLevelUpdate)]
	[ProtoContract]
	public partial class M2C_TeamPlayerLevelUpdate: Object, IActorMessage
	{
		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long UnitId { get; set; }

		[ProtoMember(2)]
		public int Level { get; set; }

	}

	[Message(OuterOpcode.M2C_TeamInviteResult)]
	[ProtoContract]
	public partial class M2C_TeamInviteResult: Object, IActorMessage
	{
		[ProtoMember(1)]
		public TeamPlayerInfo TeamPlayerInfo { get; set; }

	}

//申请回复（队长同意/拒绝入队申请）
	[ResponseType(nameof(T2C_TeamApplyReplyResponse))]
	[Message(OuterOpcode.C2T_TeamApplyReplyRequest)]
	[ProtoContract]
	public partial class C2T_TeamApplyReplyRequest: Object, ITeamActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long TeamId { get; set; }

		[ProtoMember(2)]
		public TeamPlayerInfo TeamPlayerInfo { get; set; }

		[ProtoMember(3)]
		public int ReplyCode { get; set; }

	}

	[Message(OuterOpcode.T2C_TeamApplyReplyResponse)]
	[ProtoContract]
	public partial class T2C_TeamApplyReplyResponse: Object, ITeamActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[ResponseType(nameof(T2C_TeamFollowAllResponse))]
	[Message(OuterOpcode.C2T_TeamFollowAllRequest)]
	[ProtoContract]
	public partial class C2T_TeamFollowAllRequest: Object, ITeamActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long UserId { get; set; }

	}

	[Message(OuterOpcode.T2C_TeamFollowAllResponse)]
	[ProtoContract]
	public partial class T2C_TeamFollowAllResponse: Object, ITeamActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

//队长全员跟随：广播给队友，客户端弹窗是否跟随
	[Message(OuterOpcode.M2C_TeamFollowResult)]
	[ProtoContract]
	public partial class M2C_TeamFollowResult: Object, IActorMessage
	{
		[ProtoMember(1)]
		public TeamPlayerInfo TeamPlayerInfo { get; set; }

	}

	[ResponseType(nameof(T2C_TeamFollowResponse))]
	[Message(OuterOpcode.C2T_TeamFollowRequest)]
	[ProtoContract]
	public partial class C2T_TeamFollowRequest: Object, ITeamActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long UserId { get; set; }

		[ProtoMember(2)]
		public int Followe { get; set; }

	}

	[Message(OuterOpcode.T2C_TeamFollowResponse)]
	[ProtoContract]
	public partial class T2C_TeamFollowResponse: Object, ITeamActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

//申请入队
	[ResponseType(nameof(T2C_TeamApplyJoinResponse))]
	[Message(OuterOpcode.C2T_TeamApplyJoinRequest)]
	[ProtoContract]
	public partial class C2T_TeamApplyJoinRequest: Object, ITeamActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long TeamId { get; set; }

		[ProtoMember(2)]
		public TeamPlayerInfo TeamPlayerInfo { get; set; }

	}

	[Message(OuterOpcode.T2C_TeamApplyJoinResponse)]
	[ProtoContract]
	public partial class T2C_TeamApplyJoinResponse: Object, ITeamActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[Message(OuterOpcode.M2C_TeamApplyJoinMessage)]
	[ProtoContract]
	public partial class M2C_TeamApplyJoinMessage: Object, IActorMessage
	{
		[ProtoMember(1)]
		public TeamPlayerInfo TeamPlayerInfo { get; set; }

	}

	[ResponseType(nameof(T2C_TeamApplyListResponse))]
	[Message(OuterOpcode.C2T_TeamApplyListRequest)]
	[ProtoContract]
	public partial class C2T_TeamApplyListRequest: Object, ITeamActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long UserId { get; set; }

	}

	[Message(OuterOpcode.T2C_TeamApplyListResponse)]
	[ProtoContract]
	public partial class T2C_TeamApplyListResponse: Object, ITeamActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public List<TeamPlayerInfo> PlayerList = new List<TeamPlayerInfo>();

	}

//Team  end####################################################
//TeamDungeon  begin####################################################
//客户端 -> 地图服：队长申请或取消副本，地图服校验后转到组队服。
//申请先广播申请中和预计完成时间；服务端等待后创建副本并广播已开启，创建后拒绝再次申请或取消。
	[ResponseType(nameof(M2C_TeamDungeonApplyResponse))]
	[Message(OuterOpcode.C2M_TeamDungeonApplyRequest)]
	[ProtoContract]
	public partial class C2M_TeamDungeonApplyRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

//Apply=1 时必填，只用 SceneId 指定申请的副本；取消时可不传。必须是队长。
		[ProtoMember(1)]
		public TeamInfo TeamInfo { get; set; }

//1=发起申请，0=取消尚未创建的副本申请。其它值拒绝。
		[ProtoMember(2)]
		public int Apply { get; set; }

	}

//地图服 -> 客户端：Error=0 表示申请或取消已受理，非 0 表示拒绝原因；阶段通过结果推送同步。
	[Message(OuterOpcode.M2C_TeamDungeonApplyResponse)]
	[ProtoContract]
	public partial class M2C_TeamDungeonApplyResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

//服务端 -> 队长和全部队员：同步副本阶段和时间。阶段以 TeamInfo.FubenState 为准，IsCanceled 表示本次为取消通知。
	[Message(OuterOpcode.M2C_TeamDungeonApplyResult)]
	[ProtoContract]
	public partial class M2C_TeamDungeonApplyResult: Object, IActorMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

//当前队伍完整快照，包含阶段、实例、申请结束时间和创建时间；待申请状态不代表申请中。
		[ProtoMember(1)]
		public TeamInfo TeamInfo { get; set; }

//申请中为 WordPromptKey.Prompt_Common_Operation_Fail 对应的提示 ID（尚不可进入）；取消成功或副本可进入时为 ERR_Success（0）。
		[ProtoMember(2)]
		public int ErrorCode { get; set; }

//true=本次申请已取消；false=其它阶段通知，由 TeamInfo.FubenState 区分。
		[ProtoMember(3)]
		public bool IsCanceled { get; set; }

	}

//组队副本结算
	[Message(OuterOpcode.M2C_TeamDungeonSettlement)]
	[ProtoContract]
	public partial class M2C_TeamDungeonSettlement: Object, IActorMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long PassTime { get; set; }

		[ProtoMember(2)]
		public List<TeamPlayerInfo> PlayerList = new List<TeamPlayerInfo>();

		[ProtoMember(4)]
		public List<RewardItem> RewardExtraItem = new List<RewardItem>();

		[ProtoMember(5)]
		public List<RewardItem> ReardList = new List<RewardItem>();

		[ProtoMember(6)]
		public List<RewardItem> ReardListExcess = new List<RewardItem>();

		[ProtoMember(7)]
		public int Star { get; set; }

	}

// 客户端 -> 地图服 -> 组队服：仅当前队长可放弃当前副本，副本内外均可发起；全员回主城后销毁实例。
	[ResponseType(nameof(M2C_TeamDungeonAbandonResponse))]
	[Message(OuterOpcode.C2M_TeamDungeonAbandonRequest)]
	[ProtoContract]
	public partial class C2M_TeamDungeonAbandonRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

// 要放弃的当前队伍副本实例，须与组队服记录一致；不要求发起者身处副本。
		[ProtoMember(1)]
		public long FubenInstanceId { get; set; }

	}

	[Message(OuterOpcode.M2C_TeamDungeonAbandonResponse)]
	[ProtoContract]
	public partial class M2C_TeamDungeonAbandonResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

// 地图服 -> 客户端：当前组队副本光墙显隐全量状态；仅状态变化时推送场景内玩家，入场快照由 M2C_CreateMyUnit 携带。
	[Message(OuterOpcode.M2C_TeamDungeonMechanismUpdate)]
	[ProtoContract]
	public partial class M2C_TeamDungeonMechanismUpdate: Object, IActorMessage
	{
// 服务端副本场景实例 ID，用于丢弃其他实例的状态。
		[ProtoMember(1)]
		public long FubenInstanceId { get; set; }

// 当前显示的 Scene_Mechanism.Id 集合；本场景配置中未列出的光墙隐藏，空集合表示全部隐藏。
		[ProtoMember(2)]
		public List<int> VisibleMechanismIds = new List<int>();

	}

//TeamDungeon end####################################################
//Friend begin####################################################
//好友列表
	[ResponseType(nameof(F2C_FriendChatRead))]
	[Message(OuterOpcode.C2F_FriendChatRead)]
	[ProtoContract]
	public partial class C2F_FriendChatRead: Object, IFriendActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long UserID { get; set; }

		[ProtoMember(2)]
		public long FriendID { get; set; }

	}

	[Message(OuterOpcode.F2C_FriendChatRead)]
	[ProtoContract]
	public partial class F2C_FriendChatRead: Object, IFriendActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

//邀请列表：在线好友
	[ResponseType(nameof(F2C_FriendOnlineResponse))]
	[Message(OuterOpcode.C2F_FriendOnlineRequest)]
	[ProtoContract]
	public partial class C2F_FriendOnlineRequest: Object, IFriendActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long UserID { get; set; }

	}

	[Message(OuterOpcode.F2C_FriendOnlineResponse)]
	[ProtoContract]
	public partial class F2C_FriendOnlineResponse: Object, IFriendActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public List<FriendInfo> FriendList = new List<FriendInfo>();

	}

//好友列表
	[ResponseType(nameof(F2C_FriendInfoResponse))]
	[Message(OuterOpcode.C2F_FriendInfoRequest)]
	[ProtoContract]
	public partial class C2F_FriendInfoRequest: Object, IFriendActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long UserID { get; set; }

	}

	[Message(OuterOpcode.F2C_FriendInfoResponse)]
	[ProtoContract]
	public partial class F2C_FriendInfoResponse: Object, IFriendActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(2)]
		public List<FriendInfo> FriendList = new List<FriendInfo>();

		[ProtoMember(3)]
		public List<FriendInfo> ApplyList = new List<FriendInfo>();

		[ProtoMember(4)]
		public List<FriendInfo> Blacklist = new List<FriendInfo>();

		[ProtoMember(5)]
		public List<ChatInfo> FriendChats = new List<ChatInfo>();

		[ProtoMember(6)]
		public List<long> SendApplyList = new List<long>();

	}

//好友申请
	[ResponseType(nameof(F2C_FriendApplyResponse))]
	[Message(OuterOpcode.C2F_FriendApplyRequest)]
	[ProtoContract]
	public partial class C2F_FriendApplyRequest: Object, IFriendActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(2)]
		public long FriendId { get; set; }

		[ProtoMember(1)]
		public FriendInfo RoleInfo { get; set; }

	}

	[Message(OuterOpcode.F2C_FriendApplyResponse)]
	[ProtoContract]
	public partial class F2C_FriendApplyResponse: Object, IFriendActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

//黑名单操作。OperateType：1添加 2移除
	[ResponseType(nameof(F2C_FriendBlackOperateResponse))]
	[Message(OuterOpcode.C2F_FriendBlackOperateRequest)]
	[ProtoContract]
	public partial class C2F_FriendBlackOperateRequest: Object, IFriendActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public int OperateType { get; set; }

		[ProtoMember(2)]
		public long UserID { get; set; }

		[ProtoMember(3)]
		public long FriendId { get; set; }

	}

	[Message(OuterOpcode.F2C_FriendBlackOperateResponse)]
	[ProtoContract]
	public partial class F2C_FriendBlackOperateResponse: Object, IFriendActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[Message(OuterOpcode.M2C_FriendApplyResult)]
	[ProtoContract]
	public partial class M2C_FriendApplyResult: Object, IActorMessage
	{
		[ProtoMember(1)]
		public FriendInfo FriendInfo { get; set; }

	}

//我发起的申请被回复。客户端从 SendApplyList 去掉 UserId。
	[Message(OuterOpcode.M2C_FriendSendApplyChange)]
	[ProtoContract]
	public partial class M2C_FriendSendApplyChange: Object, IActorMessage
	{
		[ProtoMember(1)]
		public long UserId { get; set; }

		[ProtoMember(2)]
		public int ReplyCode { get; set; }

	}

//好友申请回复
	[ResponseType(nameof(F2C_FriendApplyReplyResponse))]
	[Message(OuterOpcode.C2F_FriendApplyReplyRequest)]
	[ProtoContract]
	public partial class C2F_FriendApplyReplyRequest: Object, IFriendActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long UserID { get; set; }

		[ProtoMember(2)]
		public long FriendID { get; set; }

		[ProtoMember(3)]
		public int ReplyCode { get; set; }

	}

	[Message(OuterOpcode.F2C_FriendApplyReplyResponse)]
	[ProtoContract]
	public partial class F2C_FriendApplyReplyResponse: Object, IFriendActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

//好友删除
	[ResponseType(nameof(F2C_FriendDeleteResponse))]
	[Message(OuterOpcode.C2F_FriendDeleteRequest)]
	[ProtoContract]
	public partial class C2F_FriendDeleteRequest: Object, IFriendActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long UserID { get; set; }

		[ProtoMember(2)]
		public long FriendID { get; set; }

	}

	[Message(OuterOpcode.F2C_FriendDeleteResponse)]
	[ProtoContract]
	public partial class F2C_FriendDeleteResponse: Object, IFriendActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

//全服按名字或 RoleNo 搜索。Keyword 填名字或角色编号。名字各区模糊匹配；整段是数字时按 RoleNo 精确查编号里的那个区。
	[ResponseType(nameof(F2C_FriendSearchResponse))]
	[Message(OuterOpcode.C2F_FriendSearchRequest)]
	[ProtoContract]
	public partial class C2F_FriendSearchRequest: Object, IFriendActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long UserID { get; set; }

		[ProtoMember(2)]
		public string Keyword { get; set; }

	}

	[Message(OuterOpcode.F2C_FriendSearchResponse)]
	[ProtoContract]
	public partial class F2C_FriendSearchResponse: Object, IFriendActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public List<FriendInfo> RoleList = new List<FriendInfo>();

	}

	[Message(OuterOpcode.FriendInfo)]
	[ProtoContract]
	public partial class FriendInfo: Object
	{
		[ProtoMember(1)]
		public long UserId { get; set; }

		[ProtoMember(2)]
		public int PlayerLevel { get; set; }

		[ProtoMember(3)]
		public string PlayerName { get; set; }

		[ProtoMember(4)]
		public long OnLineTime { get; set; }

		[ProtoMember(5)]
		public List<string> ChatMsgList = new List<string>();

		[ProtoMember(6)]
		public int Occ { get; set; }

		[ProtoMember(7)]
		public int RoleHeadId { get; set; }

		[ProtoMember(8)]
		public int RoleHeadFrame { get; set; }

		[ProtoMember(9)]
		public int Combat { get; set; }

		[ProtoMember(10)]
		public int Applied { get; set; }

	}

//Friend end####################################################
//Marquee跑马灯 begin####################################################
	[Message(OuterOpcode.M2C_NoticeMessage)]
	[ProtoContract]
	public partial class M2C_NoticeMessage: Object, IActorMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(2)]
		public int NoticeType { get; set; }

	}

	[Message(OuterOpcode.M2C_MarqueeMessage)]
	[ProtoContract]
	public partial class M2C_MarqueeMessage: Object, IActorMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(2)]
		public int NoticeType { get; set; }

		[ProtoMember(3)]
		public MarqueeInfo MarqueeInfo { get; set; }

	}

	[Message(OuterOpcode.MarqueeInfo)]
	[ProtoContract]
	public partial class MarqueeInfo: Object
	{
		[ProtoMember(1)]
		public int MarqueeId { get; set; }

		[ProtoMember(2)]
		public long StartTime { get; set; }

		[ProtoMember(10)]
		public List<string> ParamList = new List<string>();

	}

	[ResponseType(nameof(Chat2C_MarqueeResponse))]
	[Message(OuterOpcode.C2Chat_MarqueeRequest)]
	[ProtoContract]
	public partial class C2Chat_MarqueeRequest: Object, IChatActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

	}

	[Message(OuterOpcode.Chat2C_MarqueeResponse)]
	[ProtoContract]
	public partial class Chat2C_MarqueeResponse: Object, IChatActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public List<MarqueeInfo> MarqueeInfoList = new List<MarqueeInfo>();

	}

//Marquee跑马灯	end####################################################
//Role角色	begin####################################################
	[ResponseType(nameof(M2C_RoleInfoInitResponse))]
	[Message(OuterOpcode.C2M_RoleInfoRequest)]
	[ProtoContract]
	public partial class C2M_RoleInfoRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

	}

	[Message(OuterOpcode.M2C_RoleInfoInitResponse)]
	[ProtoContract]
	public partial class M2C_RoleInfoInitResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public RoleInfo RoleInfo { get; set; }

		[ProtoMember(3)]
		public List<IntStringPair> ReddontList = new List<IntStringPair>();

		[ProtoMember(6)]
		public List<IntLongPair> TitleList = new List<IntLongPair>();

		[ProtoMember(7)]
		public int TitleId { get; set; }

	}

	[ResponseType(nameof(M2C_RoleHeadUseResponse))]
//穿戴头像。RoleHeadId 为 Key=LDRoleHead.Id Value=激活时间，写入 RoleInfo.RoleHeadId
	[Message(OuterOpcode.C2M_RoleHeadUseRequest)]
	[ProtoContract]
	public partial class C2M_RoleHeadUseRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public int RoleHeadId { get; set; }

	}

	[Message(OuterOpcode.M2C_RoleHeadUseResponse)]
	[ProtoContract]
	public partial class M2C_RoleHeadUseResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[ResponseType(nameof(M2C_RoleHeadFrameUseResponse))]
//穿戴头像框。RoleHeadFrame 为 Key=LDRoleHeadFrame.Id Value=激活时间，写入 RoleInfo.RoleHeadFrame
	[Message(OuterOpcode.C2M_RoleHeadFrameUseRequest)]
	[ProtoContract]
	public partial class C2M_RoleHeadFrameUseRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public int RoleHeadFrame { get; set; }

	}

	[Message(OuterOpcode.M2C_RoleHeadFrameUseResponse)]
	[ProtoContract]
	public partial class M2C_RoleHeadFrameUseResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[ResponseType(nameof(M2C_ModifySignResponse))]
//改个性签名
	[Message(OuterOpcode.C2M_ModifySignRequest)]
	[ProtoContract]
	public partial class C2M_ModifySignRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public string Sign { get; set; }

	}

	[Message(OuterOpcode.M2C_ModifySignResponse)]
	[ProtoContract]
	public partial class M2C_ModifySignResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[ResponseType(nameof(M2C_RoleLevelUpResponse))]
//角色升级
	[Message(OuterOpcode.C2M_RoleLevelUpRequest)]
	[ProtoContract]
	public partial class C2M_RoleLevelUpRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

	}

	[Message(OuterOpcode.M2C_RoleLevelUpResponse)]
	[ProtoContract]
	public partial class M2C_RoleLevelUpResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[ResponseType(nameof(M2C_FubenTimesResetResponse))]
	[Message(OuterOpcode.C2M_FubenTimesResetRequest)]
	[ProtoContract]
	public partial class C2M_FubenTimesResetRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public int SceneType { get; set; }

	}

	[Message(OuterOpcode.M2C_FubenTimesResetResponse)]
	[ProtoContract]
	public partial class M2C_FubenTimesResetResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[ResponseType(nameof(M2C_RolePointResetResponse))]
	[Message(OuterOpcode.C2M_RolePointResetRequest)]
	[ProtoContract]
	public partial class C2M_RolePointResetRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

	}

	[Message(OuterOpcode.M2C_RolePointResetResponse)]
	[ProtoContract]
	public partial class M2C_RolePointResetResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

	}

	[ResponseType(nameof(M2C_RoleAddPointResponse))]
	[Message(OuterOpcode.C2M_RoleAddPointRequest)]
	[ProtoContract]
	public partial class C2M_RoleAddPointRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(6)]
		public List<int> PointList = new List<int>();

	}

	[Message(OuterOpcode.M2C_RoleAddPointResponse)]
	[ProtoContract]
	public partial class M2C_RoleAddPointResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

	}

// 地图服向本人推送角色数据变化，客户端按 UpdateType 更新属性或资源余额。
	[Message(OuterOpcode.M2C_RoleDataUpdate)]
	[ProtoContract]
	public partial class M2C_RoleDataUpdate: Object, IActorMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public int UpdateType { get; set; }

		[ProtoMember(2)]
		public string UpdateTypeValue { get; set; }

		[ProtoMember(3)]
		public long UpdateValueLong { get; set; }

		[ProtoMember(4)]
		public int ItemId { get; set; }

	}

	[Message(OuterOpcode.M2C_RoleDataBroadcast)]
	[ProtoContract]
	public partial class M2C_RoleDataBroadcast: Object, IActorMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public int UpdateType { get; set; }

		[ProtoMember(2)]
		public string UpdateTypeValue { get; set; }

		[ProtoMember(3)]
		public long UnitId { get; set; }

	}

	[Message(OuterOpcode.M2C_UpdateRoleInfoMessage)]
	[ProtoContract]
	public partial class M2C_UpdateRoleInfoMessage: Object, IActorMessage
	{
		[ProtoMember(1)]
		public RoleInfo RoleInfo { get; set; }

	}

/// <summary>角色周期数据。本次购买数量不在日清里整表清空，按各商店 Auto_Refresh 刷新。</summary>
	[Message(OuterOpcode.RoleDailyData)]
	[ProtoContract]
	public partial class RoleDailyData: Object
	{
		[ProtoMember(1)]
		public List<IntLongPair> DayFubenTimes = new List<IntLongPair>();

// 本次购买数量 Key=LDShop_Goods.Id。商店刷新时清空：1每天凌晨5点 2每周一凌晨5点 3每月1日凌晨5点，9特殊不处理。上限见 Limit_Num。不是终身购买数量。
		[ProtoMember(7)]
		public List<IntLongPair> BuyStoreItems = new List<IntLongPair>();

// 日活跃点数（Item/UserDataType=11），零点清零
		[ProtoMember(8)]
		public int DailyActivePoint { get; set; }

// 周活跃点数（Item/UserDataType=12），周刷新清零
		[ProtoMember(9)]
		public int WeeklyActivePoint { get; set; }

// 会日清/周清的 Item 货币 Key=Item.Id（日活跃21、周活跃22）
		[ProtoMember(18)]
		public List<IntLongPair> Currencies = new List<IntLongPair>();

// VIP专属福利今日领取 0未领 1已领
		[ProtoMember(19)]
		public int VipDailyClaimed { get; set; }

// 场景每周进入次数 Key=LDScene.Id。每周一凌晨5点清空。上限见 Limit_Times_Week，0不限制。
		[ProtoMember(20)]
		public List<IntLongPair> WeekFubenTimes = new List<IntLongPair>();

// 道具今日使用次数 Key=LDItem.Id。凌晨 5 点清空。上限见 LDItem.DayUseNum，0 不限制。
		[ProtoMember(21)]
		public List<IntLongPair> DayItemUseTimes = new List<IntLongPair>();

	}

	[ResponseType(nameof(M2C_RoleDailyDataInit))]
	[Message(OuterOpcode.C2M_RoleDailyDataRequest)]
	[ProtoContract]
	public partial class C2M_RoleDailyDataRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

	}

/// <summary>登录后客户端主动请求的日清全量初始化</summary>
	[Message(OuterOpcode.M2C_RoleDailyDataInit)]
	[ProtoContract]
	public partial class M2C_RoleDailyDataInit: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public RoleDailyData Data { get; set; }

		[ProtoMember(2)]
		public List<IntLongPair> BuyStoreItemsForever = new List<IntLongPair>();

	}

/// <summary>日清或限购变更后主动推送</summary>
	[Message(OuterOpcode.M2C_RoleDailyDataUpdate)]
	[ProtoContract]
	public partial class M2C_RoleDailyDataUpdate: Object, IActorMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public RoleDailyData Data { get; set; }

		[ProtoMember(2)]
		public List<IntLongPair> BuyStoreItemsForever = new List<IntLongPair>();

// 3=在线跨过日清点，客户端再刷任务和活动。其它值只覆盖本地缓存。
		[ProtoMember(3)]
		public int Reason { get; set; }

	}

//Role角色	end####################################################
//Recharge充值	begin####################################################
//累计充值奖励
	[ResponseType(nameof(M2C_RechargeRewardResponse))]
	[Message(OuterOpcode.C2M_RechargeRewardRequest)]
	[ProtoContract]
	public partial class C2M_RechargeRewardRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public int RechargeNumber { get; set; }

	}

	[Message(OuterOpcode.M2C_RechargeRewardResponse)]
	[ProtoContract]
	public partial class M2C_RechargeRewardResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[ResponseType(nameof(M2C_RechargeResponse))]
	[Message(OuterOpcode.C2M_RechargeRequest)]
	[ProtoContract]
	public partial class C2M_RechargeRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public int PayID { get; set; }

		[ProtoMember(2)]
		public long PayWay { get; set; }

		[ProtoMember(3)]
		public string RiskControlInfo { get; set; }

		[ProtoMember(4)]
		public int RechargeBizType { get; set; }

	}

	[Message(OuterOpcode.M2C_RechargeResponse)]
	[ProtoContract]
	public partial class M2C_RechargeResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public string PayMessage { get; set; }

	}

	[Message(OuterOpcode.M2C_RechargeUpdate)]
	[ProtoContract]
	public partial class M2C_RechargeUpdate: Object, IActorMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public RechargePro RechargePro { get; set; }

// 本次到账奖励。Pay.Reward 在前，Activity 首充/福利在后。不合并（非绑玉、绑玉分开）。登录同步为空。
		[ProtoMember(2)]
		public List<RewardItem> RewardList = new List<RewardItem>();

	}

//Recharge充值 end####################################################
//Fashion时装 begin####################################################
//激活
	[ResponseType(nameof(M2C_FashionActiveResponse))]
	[Message(OuterOpcode.C2M_FashionActiveRequest)]
	[ProtoContract]
	public partial class C2M_FashionActiveRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public int FashionId { get; set; }

	}

	[Message(OuterOpcode.M2C_FashionActiveResponse)]
	[ProtoContract]
	public partial class M2C_FashionActiveResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

	}

//穿戴
	[ResponseType(nameof(M2C_FashionWearResponse))]
	[Message(OuterOpcode.C2M_FashionWearRequest)]
	[ProtoContract]
	public partial class C2M_FashionWearRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public int FashionId { get; set; }

		[ProtoMember(2)]
		public int OperatateType { get; set; }

	}

	[Message(OuterOpcode.M2C_FashionWearResponse)]
	[ProtoContract]
	public partial class M2C_FashionWearResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

	}

//续费
	[ResponseType(nameof(M2C_FashionRenewResponse))]
	[Message(OuterOpcode.C2M_FashionRenewRequest)]
	[ProtoContract]
	public partial class C2M_FashionRenewRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public int FashionId { get; set; }

	}

	[Message(OuterOpcode.M2C_FashionRenewResponse)]
	[ProtoContract]
	public partial class M2C_FashionRenewResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

	}

	[Message(OuterOpcode.FashionInfo)]
	[ProtoContract]
	public partial class FashionInfo: Object
	{
		[ProtoMember(1)]
		public int FashionId { get; set; }

		[ProtoMember(2)]
		public long ActivteTime { get; set; }

	}

	[Message(OuterOpcode.M2C_FashionUpdate)]
	[ProtoContract]
	public partial class M2C_FashionUpdate: Object, IActorMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long UnitID { get; set; }

		[ProtoMember(2)]
		public List<int> FashionEquipList = new List<int>();

		[ProtoMember(3)]
		public int WeaponId { get; set; }

		[ProtoMember(4)]
		public int OffHandId { get; set; }

		[ProtoMember(5)]
		public int TitleId { get; set; }

	}

// 时装持有列表同步：只发给自己的 IActorMessage，不广播、不带外观数据。
// M2C_FashionUpdate 是广播给视野内玩家的外观消息，且不含持有列表，不能用来同步激活数据。
// 任何服务端改动 FashionActiveList 的入口（GM 添加、激活、续费）都全量下发，
// 客户端不再本地预更新，一律以服务端列表为准。
	[Message(OuterOpcode.M2C_FashionActiveSync)]
	[ProtoContract]
	public partial class M2C_FashionActiveSync: Object, IActorMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public List<FashionInfo> FashionActiveList = new List<FashionInfo>();

	}

//Fashion时装 end####################################################
	[ResponseType(nameof(M2C_PetLearnSkill))]
// 宠物技能书 SubType_PetSkillBook_39。只学这一本，直接写入 Skill_Extra_B
	[Message(OuterOpcode.C2M_PetLearnSkill)]
	[ProtoContract]
	public partial class C2M_PetLearnSkill: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public long PetInfoId { get; set; }

		[ProtoMember(2)]
		public long BagInfoID { get; set; }

	}

	[Message(OuterOpcode.M2C_PetLearnSkill)]
	[ProtoContract]
	public partial class M2C_PetLearnSkill: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

		[ProtoMember(1)]
		public PetInfo PetInfo { get; set; }

	}

	[ResponseType(nameof(M2C_PetEatExp))]
// 宠物经验丹 SubType_Pet_Exp_36。ItemTypeParam1 为单颗经验，CostItemNum 为数量，扣道具并加经验
	[Message(OuterOpcode.C2M_PetEatExp)]
	[ProtoContract]
	public partial class C2M_PetEatExp: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public long PetInfoId { get; set; }

		[ProtoMember(2)]
		public long BagInfoID { get; set; }

		[ProtoMember(3)]
		public int CostItemNum { get; set; }

	}

	[Message(OuterOpcode.M2C_PetEatExp)]
	[ProtoContract]
	public partial class M2C_PetEatExp: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

		[ProtoMember(1)]
		public PetInfo PetInfo { get; set; }

	}

// 未保存的宠物洗练结果。保存成功后整段置空
// 技能：槽位、A 重随；B 为裁剪后的打书技能，保存时才覆盖
// 资质：E 在 D~C 间重随，保留 F/G。D 增加概率未配置，当前不增加 D
	[Message(OuterOpcode.PetRefinedResult)]
	[ProtoContract]
	public partial class PetRefinedResult: Object
	{
		[ProtoMember(1)]
		public int Skill_Extra_Position_Num { get; set; }

		[ProtoMember(2)]
		public List<int> Skill_Extra_A = new List<int>();

		[ProtoMember(3)]
		public List<int> Skill_Extra_B = new List<int>();

		[ProtoMember(4)]
		public PetAptitudeInfo Aptitude_1 { get; set; }

		[ProtoMember(5)]
		public PetAptitudeInfo Aptitude_2 { get; set; }

		[ProtoMember(6)]
		public PetAptitudeInfo Aptitude_3 { get; set; }

		[ProtoMember(7)]
		public PetAptitudeInfo Aptitude_4 { get; set; }

		[ProtoMember(8)]
		public PetAptitudeInfo Aptitude_5 { get; set; }

		[ProtoMember(9)]
		public PetAptitudeInfo Aptitude_6 { get; set; }

	}

	[ResponseType(nameof(M2C_PetRefined))]
// 洗练。只收 ItemType 35。只出结果，不改当前技能和资质。保存走 C2M_PetRefinedSave
	[Message(OuterOpcode.C2M_PetRefined)]
	[ProtoContract]
	public partial class C2M_PetRefined: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public long PetInfoId { get; set; }

		[ProtoMember(2)]
		public long BagInfoID { get; set; }

		[ProtoMember(3)]
		public int CostItemNum { get; set; }

	}

	[Message(OuterOpcode.M2C_PetRefined)]
	[ProtoContract]
	public partial class M2C_PetRefined: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

		[ProtoMember(1)]
		public PetInfo PetInfo { get; set; }

	}

	[ResponseType(nameof(M2C_PetRefinedSave))]
// 洗练保存：写入技能和资质并刷新属性，成功后 XiLianResult 置空
	[Message(OuterOpcode.C2M_PetRefinedSave)]
	[ProtoContract]
	public partial class C2M_PetRefinedSave: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public long PetInfoId { get; set; }

	}

	[Message(OuterOpcode.M2C_PetRefinedSave)]
	[ProtoContract]
	public partial class M2C_PetRefinedSave: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

		[ProtoMember(1)]
		public PetInfo PetInfo { get; set; }

	}

////////////////////////////////////////////////
//公会邮件：仅帮主可发送，通过玩家所在地图服校验身份并转发公会服
	[ResponseType(nameof(M2C_UnionSendMailResponse))]
	[Message(OuterOpcode.C2M_UnionSendMailRequest)]
	[ProtoContract]
	public partial class C2M_UnionSendMailRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public string Title { get; set; }

		[ProtoMember(2)]
		public string Content { get; set; }

	}

	[Message(OuterOpcode.M2C_UnionSendMailResponse)]
	[ProtoContract]
	public partial class M2C_UnionSendMailResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

//公会仓库独立验密；成功后服务器保存凭证，取出不再传密码；改密后重新验证
	[ResponseType(nameof(M2C_UnionWarehouseVerifyResponse))]
	[Message(OuterOpcode.C2M_UnionWarehouseVerifyRequest)]
	[ProtoContract]
	public partial class C2M_UnionWarehouseVerifyRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public string Password { get; set; }

	}

	[Message(OuterOpcode.M2C_UnionWarehouseVerifyResponse)]
	[ProtoContract]
	public partial class M2C_UnionWarehouseVerifyResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

//公会改名由地图服扣除配置消耗，再由公会服校验权限与重名
	[ResponseType(nameof(M2C_UnionRenameResponse))]
	[Message(OuterOpcode.C2M_UnionRenameRequest)]
	[ProtoContract]
	public partial class C2M_UnionRenameRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public string NewName { get; set; }

	}

	[Message(OuterOpcode.M2C_UnionRenameResponse)]
	[ProtoContract]
	public partial class M2C_UnionRenameResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public string UnionName { get; set; }

	}

// 公会仓库扩容：客户端 -> 地图服，仅会长可购买常规页的一格，按当前次数扣会长个人配置道具/货币。
	[ResponseType(nameof(M2C_UnionWarehouseBuyCellResponse))]
	[Message(OuterOpcode.C2M_UnionWarehouseBuyCellRequest)]
	[ProtoContract]
	public partial class C2M_UnionWarehouseBuyCellRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

	}

// 地图服 -> 客户端：Error=0表示扣费、扩容及存库成功，失败不增加格子。
	[Message(OuterOpcode.M2C_UnionWarehouseBuyCellResponse)]
	[ProtoContract]
	public partial class M2C_UnionWarehouseBuyCellResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public int AddedCellNum { get; set; }

	}

// 未完成的一组新手引导。追加在协议尾部，保持既有业务消息Opcode不变。
	[Message(OuterOpcode.BeginnerGuideProgress)]
	[ProtoContract]
	public partial class BeginnerGuideProgress: Object
	{
		[ProtoMember(1)]
		public int GuideId { get; set; }

		[ProtoMember(2)]
		public int StepId { get; set; }

		[ProtoMember(3)]
		public long ContextId { get; set; }

	}

//#################一定要放在最后
///////Max OpcodeID    放在最后
	[Message(OuterOpcode.M2C_UpdateVersion)]
	[ProtoContract]
	public partial class M2C_UpdateVersion: Object, IActorMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public int Version { get; set; }

	}

}
