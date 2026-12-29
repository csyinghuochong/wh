using ET;
using ProtoBuf;
using System.Collections.Generic;
namespace ET
{
//Framework  begin####################################################
// 代码目录：Server/Hotfix；Server/Model/Module
// 框架保留的跨 Actor 实体查询请求；当前工程未发现调用入口及 Handler，保留原字段。
	[ResponseType(nameof(ObjectQueryResponse))]
	[Message(InnerOpcode.ObjectQueryRequest)]
	[ProtoContract]
	public partial class ObjectQueryRequest: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public long Key { get; set; }

		[ProtoMember(2)]
		public long InstanceId { get; set; }

	}

	[ResponseType(nameof(G2G_LockResponse))]
	[Message(InnerOpcode.G2G_LockRequest)]
	[ProtoContract]
	public partial class G2G_LockRequest: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long Id { get; set; }

		[ProtoMember(2)]
		public string Address { get; set; }

	}

	[Message(InnerOpcode.G2G_LockResponse)]
	[ProtoContract]
	public partial class G2G_LockResponse: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[ResponseType(nameof(G2G_LockReleaseResponse))]
	[Message(InnerOpcode.G2G_LockReleaseRequest)]
	[ProtoContract]
	public partial class G2G_LockReleaseRequest: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long Id { get; set; }

		[ProtoMember(2)]
		public string Address { get; set; }

	}

	[Message(InnerOpcode.G2G_LockReleaseResponse)]
	[ProtoContract]
	public partial class G2G_LockReleaseResponse: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

//Framework  end####################################################
//Handler  begin####################################################
// 代码目录：Server/Hotfix/Handler；Server/Hotfix/Danger/Handler
	[ResponseType(nameof(A2G_Reload))]
	[Message(InnerOpcode.G2A_Reload)]
	[ProtoContract]
	public partial class G2A_Reload: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(3)]
		public int LoadType { get; set; }

		[ProtoMember(4)]
		public string LoadValue { get; set; }

	}

	[Message(InnerOpcode.A2G_Reload)]
	[ProtoContract]
	public partial class A2G_Reload: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

//广播
	[ResponseType(nameof(A2R_Broadcast))]
	[Message(InnerOpcode.R2A_Broadcast)]
	[ProtoContract]
	public partial class R2A_Broadcast: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(3)]
		public int LoadType { get; set; }

		[ProtoMember(4)]
		public string LoadValue { get; set; }

		[ProtoMember(5)]
		public List<int> V1ActivityList = new List<int>();

		[ProtoMember(6)]
		public ServerInfo ServerInfo { get; set; }

	}

	[Message(InnerOpcode.A2R_Broadcast)]
	[ProtoContract]
	public partial class A2R_Broadcast: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

//Handler  end####################################################
//RealmCenter  begin####################################################
// 代码目录：Server/Hotfix/Danger/RealmCenter
	[ResponseType(nameof(R2Other_CheckAccount))]
	[Message(InnerOpcode.Other2R_CheckAccount)]
	[ProtoContract]
	public partial class Other2R_CheckAccount: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public string AccountName { get; set; }

		[ProtoMember(2)]
		public string Password { get; set; }

		[ProtoMember(4)]
		public int LoginType { get; set; }

		[ProtoMember(5)]
		public string DeviceID { get; set; }

		[ProtoMember(6)]
		public string OAID { get; set; }

	}

	[Message(InnerOpcode.R2Other_CheckAccount)]
	[ProtoContract]
	public partial class R2Other_CheckAccount: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public PlayerInfo PlayerInfo { get; set; }

		[ProtoMember(2)]
		public long AccountId { get; set; }

		[ProtoMember(3)]
		public bool IsHoliday { get; set; }

		[ProtoMember(4)]
		public bool StopServer { get; set; }

		[ProtoMember(5)]
		public string TaprepRequest { get; set; }

		[ProtoMember(6)]
		public long CreateTime { get; set; }

		[ProtoMember(13)]
		public int TodayCreateRole { get; set; }

	}

	[ResponseType(nameof(R2Other_RegisterAccount))]
	[Message(InnerOpcode.Other2R_RegisterAccount)]
	[ProtoContract]
	public partial class Other2R_RegisterAccount: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public string AccountName { get; set; }

		[ProtoMember(2)]
		public string Password { get; set; }

		[ProtoMember(3)]
		public int LoginType { get; set; }

		[ProtoMember(4)]
		public int age_type { get; set; }

	}

	[Message(InnerOpcode.R2Other_RegisterAccount)]
	[ProtoContract]
	public partial class R2Other_RegisterAccount: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public long AccountId { get; set; }

	}

	[ResponseType(nameof(R2M_ShareSucessResponse))]
	[Message(InnerOpcode.M2R_ShareSucessRequest)]
	[ProtoContract]
	public partial class M2R_ShareSucessRequest: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public int ShareType { get; set; }

		[ProtoMember(2)]
		public long UnitId { get; set; }

		[ProtoMember(3)]
		public long AccountId { get; set; }

	}

	[Message(InnerOpcode.R2M_ShareSucessResponse)]
	[ProtoContract]
	public partial class R2M_ShareSucessResponse: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[ResponseType(nameof(R2M_SerialReardResponse))]
//序列号奖励
	[Message(InnerOpcode.M2R_SerialReardRequest)]
	[ProtoContract]
	public partial class M2R_SerialReardRequest: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public string SerialNumber { get; set; }

	}

	[Message(InnerOpcode.R2M_SerialReardResponse)]
	[ProtoContract]
	public partial class R2M_SerialReardResponse: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[ResponseType(nameof(R2M_SerialQueryResponse))]
//序列号查询
	[Message(InnerOpcode.M2R_SerialQueryRequest)]
	[ProtoContract]
	public partial class M2R_SerialQueryRequest: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public string SerialNumber { get; set; }

	}

	[Message(InnerOpcode.R2M_SerialQueryResponse)]
	[ProtoContract]
	public partial class R2M_SerialQueryResponse: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public int SerialIndex { get; set; }

		[ProtoMember(2)]
		public int IsRewarded { get; set; }

	}

//抖音渠道账号绑定官服账号
	[ResponseType(nameof(R2Other_TiktokBinging))]
	[Message(InnerOpcode.Other2R_TiktokBinging)]
	[ProtoContract]
	public partial class Other2R_TiktokBinging: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public string TikTokGuanFuAccount { get; set; }

		[ProtoMember(2)]
		public long AccountId { get; set; }

		[ProtoMember(3)]
		public string Account { get; set; }

		[ProtoMember(4)]
		public string Password { get; set; }

	}

	[Message(InnerOpcode.R2Other_TiktokBinging)]
	[ProtoContract]
	public partial class R2Other_TiktokBinging: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public long AccountId { get; set; }

	}

	[ResponseType(nameof(R2Other_RechargeResponse))]
	[Message(InnerOpcode.Other2R_RechargeRequest)]
	[ProtoContract]
	public partial class Other2R_RechargeRequest: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long AccountId { get; set; }

		[ProtoMember(2)]
		public RechargeInfo RechargeInfo { get; set; }

	}

	[Message(InnerOpcode.R2Other_RechargeResponse)]
	[ProtoContract]
	public partial class R2Other_RechargeResponse: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

//RealmCenter  end####################################################
//ActorLocation  begin####################################################
// 代码目录：Server/Hotfix/Module/ActorLocation
	[ResponseType(nameof(ObjectAddResponse))]
	[Message(InnerOpcode.ObjectAddRequest)]
	[ProtoContract]
	public partial class ObjectAddRequest: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long Key { get; set; }

		[ProtoMember(2)]
		public long InstanceId { get; set; }

	}

	[Message(InnerOpcode.ObjectAddResponse)]
	[ProtoContract]
	public partial class ObjectAddResponse: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[ResponseType(nameof(ObjectLockResponse))]
	[Message(InnerOpcode.ObjectLockRequest)]
	[ProtoContract]
	public partial class ObjectLockRequest: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long Key { get; set; }

		[ProtoMember(2)]
		public long InstanceId { get; set; }

		[ProtoMember(3)]
		public int Time { get; set; }

	}

	[Message(InnerOpcode.ObjectLockResponse)]
	[ProtoContract]
	public partial class ObjectLockResponse: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[ResponseType(nameof(ObjectUnLockResponse))]
	[Message(InnerOpcode.ObjectUnLockRequest)]
	[ProtoContract]
	public partial class ObjectUnLockRequest: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long Key { get; set; }

		[ProtoMember(2)]
		public long OldInstanceId { get; set; }

		[ProtoMember(3)]
		public long InstanceId { get; set; }

	}

	[Message(InnerOpcode.ObjectUnLockResponse)]
	[ProtoContract]
	public partial class ObjectUnLockResponse: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[ResponseType(nameof(ObjectRemoveResponse))]
	[Message(InnerOpcode.ObjectRemoveRequest)]
	[ProtoContract]
	public partial class ObjectRemoveRequest: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long Key { get; set; }

	}

	[Message(InnerOpcode.ObjectRemoveResponse)]
	[ProtoContract]
	public partial class ObjectRemoveResponse: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[ResponseType(nameof(ObjectGetResponse))]
	[Message(InnerOpcode.ObjectGetRequest)]
	[ProtoContract]
	public partial class ObjectGetRequest: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long Key { get; set; }

	}

	[Message(InnerOpcode.ObjectGetResponse)]
	[ProtoContract]
	public partial class ObjectGetResponse: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public long InstanceId { get; set; }

	}

//ActorLocation  end####################################################
//Queue  begin####################################################
// 代码目录：Server/Hotfix/Danger/Queue
	[ResponseType(nameof(Q2G_ExitGame))]
	[Message(InnerOpcode.G2Q_ExitGame)]
	[ProtoContract]
	public partial class G2Q_ExitGame: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public long AccountId { get; set; }

	}

	[Message(InnerOpcode.Q2G_ExitGame)]
	[ProtoContract]
	public partial class Q2G_ExitGame: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

//Queue  end####################################################
//Account  begin####################################################
// 代码目录：Server/Hotfix/Demo/Account/Handler；Unity/Assets/Hotfix/Demo/Account
	[ResponseType(nameof(Realm2G_ExitGame))]
	[Message(InnerOpcode.G2Realm_ExitGame)]
	[ProtoContract]
	public partial class G2Realm_ExitGame: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public long AccountId { get; set; }

	}

	[Message(InnerOpcode.Realm2G_ExitGame)]
	[ProtoContract]
	public partial class Realm2G_ExitGame: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[ResponseType(nameof(L2G_AddLoginRecord))]
	[Message(InnerOpcode.G2L_AddLoginRecord)]
	[ProtoContract]
	public partial class G2L_AddLoginRecord: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public long AccountId { get; set; }

		[ProtoMember(2)]
		public int ServerId { get; set; }

	}

	[Message(InnerOpcode.L2G_AddLoginRecord)]
	[ProtoContract]
	public partial class L2G_AddLoginRecord: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[ResponseType(nameof(M2G_RequestEnterGameState))]
	[Message(InnerOpcode.G2M_RequestEnterGameState)]
	[ProtoContract]
	public partial class G2M_RequestEnterGameState: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public long GateSessionActorId { get; set; }

	}

	[Message(InnerOpcode.M2G_RequestEnterGameState)]
	[ProtoContract]
	public partial class M2G_RequestEnterGameState: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[ResponseType(nameof(G2L_DisconnectGateUnit))]
	[Message(InnerOpcode.L2G_DisconnectGateUnit)]
	[ProtoContract]
	public partial class L2G_DisconnectGateUnit: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public long AccountId { get; set; }

		[ProtoMember(4)]
		public bool Relink { get; set; }

	}

	[Message(InnerOpcode.G2L_DisconnectGateUnit)]
	[ProtoContract]
	public partial class G2L_DisconnectGateUnit: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[ResponseType(nameof(L2A_LoginAccountResponse))]
	[Message(InnerOpcode.A2L_LoginAccountRequest)]
	[ProtoContract]
	public partial class A2L_LoginAccountRequest: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public long AccountId { get; set; }

		[ProtoMember(5)]
		public bool Relink { get; set; }

	}

	[Message(InnerOpcode.L2A_LoginAccountResponse)]
	[ProtoContract]
	public partial class L2A_LoginAccountResponse: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[ResponseType(nameof(M2G_RequestExitGame))]
	[Message(InnerOpcode.G2M_RequestExitGame)]
	[ProtoContract]
	public partial class G2M_RequestExitGame: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

	}

	[Message(InnerOpcode.M2G_RequestExitGame)]
	[ProtoContract]
	public partial class M2G_RequestExitGame: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[ResponseType(nameof(L2G_RemoveLoginRecord))]
	[Message(InnerOpcode.G2L_RemoveLoginRecord)]
	[ProtoContract]
	public partial class G2L_RemoveLoginRecord: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public long AccountId { get; set; }

		[ProtoMember(2)]
		public int ServerId { get; set; }

	}

	[Message(InnerOpcode.L2G_RemoveLoginRecord)]
	[ProtoContract]
	public partial class L2G_RemoveLoginRecord: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[ResponseType(nameof(R2A_GetRealmKey))]
	[Message(InnerOpcode.A2R_GetRealmKey)]
	[ProtoContract]
	public partial class A2R_GetRealmKey: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public long AccountId { get; set; }

	}

	[Message(InnerOpcode.R2A_GetRealmKey)]
	[ProtoContract]
	public partial class R2A_GetRealmKey: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public string RealmKey { get; set; }

	}

	[ResponseType(nameof(G2R_GetLoginGateKey))]
	[Message(InnerOpcode.R2G_GetLoginGateKey)]
	[ProtoContract]
	public partial class R2G_GetLoginGateKey: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public long AccountId { get; set; }

	}

	[Message(InnerOpcode.G2R_GetLoginGateKey)]
	[ProtoContract]
	public partial class G2R_GetLoginGateKey: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public string GateSessionKey { get; set; }

	}

	[ResponseType(nameof(L2M_GetWeChatOACode))]
	[Message(InnerOpcode.M2L_GetWeChatOACode)]
	[ProtoContract]
	public partial class M2L_GetWeChatOACode: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public long UnitID { get; set; }

	}

	[Message(InnerOpcode.L2M_GetWeChatOACode)]
	[ProtoContract]
	public partial class L2M_GetWeChatOACode: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public int Code { get; set; }

	}

//Account  end####################################################
//Demo  begin####################################################
// 代码目录：Server/Hotfix/Demo
	[Message(InnerOpcode.G2M_SessionDisconnect)]
	[ProtoContract]
	public partial class G2M_SessionDisconnect: Object, IActorLocationMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

	}

//Demo  end####################################################
//Other  begin####################################################
// 代码目录：Server/Hotfix/Danger/Other
	[ResponseType(nameof(Other2A_ActivityUpdateResponse))]
	[Message(InnerOpcode.A2Other_ActivityUpdateRequest)]
	[ProtoContract]
	public partial class A2Other_ActivityUpdateRequest: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public int Hour { get; set; }

		[ProtoMember(2)]
		public int OpenDay { get; set; }

		[ProtoMember(3)]
		public int FunctionId { get; set; }

		[ProtoMember(4)]
		public int FunctionType { get; set; }

	}

	[Message(InnerOpcode.Other2A_ActivityUpdateResponse)]
	[ProtoContract]
	public partial class Other2A_ActivityUpdateResponse: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

// 服务器间通用业务指令。停服指令由账号服统一编排，再通知网关与业务服。
// StopSever 的 MessageValue：账号服接收 0_分钟（非负整数），1 恢复登录，2 生成序列号；网关接收 notify_下线UTC毫秒时间戳；
// 网关及业务服接收 save 启动存档、status 查询完成状态。其他指令沿用各自的 MessageValue 约定。
	[ResponseType(nameof(Other2A_ServerMessageRResponse))]
	[Message(InnerOpcode.A2Other_ServerMessageRequest)]
	[ProtoContract]
	public partial class A2Other_ServerMessageRequest: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(2)]
		public int MessageType { get; set; }

		[ProtoMember(5)]
		public string MessageValue { get; set; }

		[ProtoMember(6)]
		public string MessageValueEn { get; set; }

		[ProtoMember(7)]
		public int MarqueeId { get; set; }

		[ProtoMember(8)]
		public long ExpireTime { get; set; }

	}

// 指令回包：Error 非0表示失败；停服存档的 Message 为 saving/saved/failed/missing，分别表示执行中/已完成/失败/任务不存在。
	[Message(InnerOpcode.Other2A_ServerMessageRResponse)]
	[ProtoContract]
	public partial class Other2A_ServerMessageRResponse: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

// 日清：ActivityScene 跨 Global_Reset_Time 后通知各服，与活动开关 A2Other_ActivityUpdateRequest 分离
	[ResponseType(nameof(Other2A_DailyResetResponse))]
	[Message(InnerOpcode.A2Other_DailyResetRequest)]
	[ProtoContract]
	public partial class A2Other_DailyResetRequest: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public int OpenDay { get; set; }

	}

	[Message(InnerOpcode.Other2A_DailyResetResponse)]
	[ProtoContract]
	public partial class Other2A_DailyResetResponse: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

//Other  end####################################################
//RankServer  begin####################################################
// 代码目录：Server/Hotfix/Danger/RankServer
	[ResponseType(nameof(R2M_PetRankUpdateResponse))]
	[Message(InnerOpcode.M2R_PetRankUpdateRequest)]
	[ProtoContract]
	public partial class M2R_PetRankUpdateRequest: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long EnemyId { get; set; }

		[ProtoMember(2)]
		public RankPetInfo RankPetInfo { get; set; }

		[ProtoMember(3)]
		public int Win { get; set; }

	}

	[Message(InnerOpcode.R2M_PetRankUpdateResponse)]
	[ProtoContract]
	public partial class R2M_PetRankUpdateResponse: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public int SelfRank { get; set; }

	}

	[ResponseType(nameof(R2M_RankUpdateResponse))]
	[Message(InnerOpcode.M2R_RankUpdateRequest)]
	[ProtoContract]
	public partial class M2R_RankUpdateRequest: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public int CampId { get; set; }

		[ProtoMember(2)]
		public RankingInfo RankingInfo { get; set; }

	}

	[Message(InnerOpcode.R2M_RankUpdateResponse)]
	[ProtoContract]
	public partial class R2M_RankUpdateResponse: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public int RankId { get; set; }

		[ProtoMember(2)]
		public int PetRankId { get; set; }

		[ProtoMember(3)]
		public int SoloRankId { get; set; }

		[ProtoMember(4)]
		public int OccRankId { get; set; }

	}

	[ResponseType(nameof(Rank2R_DeleteRoleData))]
	[Message(InnerOpcode.R2Rank_DeleteRoleData)]
	[ProtoContract]
	public partial class R2Rank_DeleteRoleData: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(2)]
		public int DeleXuhaoID { get; set; }

		[ProtoMember(3)]
		public long DeleUserID { get; set; }

		[ProtoMember(4)]
		public long AccountId { get; set; }

	}

	[Message(InnerOpcode.Rank2R_DeleteRoleData)]
	[ProtoContract]
	public partial class Rank2R_DeleteRoleData: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[ResponseType(nameof(R2M_DBServerInfoResponse))]
	[Message(InnerOpcode.M2R_DBServerInfoRequest)]
	[ProtoContract]
	public partial class M2R_DBServerInfoRequest: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

	}

	[Message(InnerOpcode.R2M_DBServerInfoResponse)]
	[ProtoContract]
	public partial class R2M_DBServerInfoResponse: Object, IActorResponse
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

//排行榜刷新
	[Message(InnerOpcode.R2M_RankUpdateMessage)]
	[ProtoContract]
	public partial class R2M_RankUpdateMessage: Object, IActorLocationMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public int RankType { get; set; }

		[ProtoMember(2)]
		public int RankId { get; set; }

		[ProtoMember(3)]
		public int OccRankId { get; set; }

	}

	[ResponseType(nameof(Rank2G_EnterRank))]
	[Message(InnerOpcode.G2Rank_EnterRank)]
	[ProtoContract]
	public partial class G2Rank_EnterRank: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public string Name { get; set; }

		[ProtoMember(2)]
		public long UnitId { get; set; }

		[ProtoMember(3)]
		public int Occ { get; set; }

	}

	[Message(InnerOpcode.Rank2G_EnterRank)]
	[ProtoContract]
	public partial class Rank2G_EnterRank: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public int RankId { get; set; }

		[ProtoMember(3)]
		public int SoloRankId { get; set; }

		[ProtoMember(5)]
		public int OccRankId { get; set; }

	}

	[ResponseType(nameof(R2S_SoloResultResponse))]
	[Message(InnerOpcode.S2R_SoloResultRequest)]
	[ProtoContract]
	public partial class S2R_SoloResultRequest: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public int CampId { get; set; }

		[ProtoMember(2)]
		public RankingInfo RankingInfo { get; set; }

	}

	[Message(InnerOpcode.R2S_SoloResultResponse)]
	[ProtoContract]
	public partial class R2S_SoloResultResponse: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public int RankId { get; set; }

		[ProtoMember(2)]
		public int PetRankId { get; set; }

	}

//试炼副本伤害
	[ResponseType(nameof(R2M_RankTrialResponse))]
	[Message(InnerOpcode.M2R_RankTrialRequest)]
	[ProtoContract]
	public partial class M2R_RankTrialRequest: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public int CampId { get; set; }

		[ProtoMember(2)]
		public LongLongPair RankingInfo { get; set; }

	}

	[Message(InnerOpcode.R2M_RankTrialResponse)]
	[ProtoContract]
	public partial class R2M_RankTrialResponse: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public int RankId { get; set; }

	}

//RankServer  end####################################################
//GM  begin####################################################
// 代码目录：Server/Hotfix/Danger/GM
	[ResponseType(nameof(G2G_UnitListResponse))]
	[Message(InnerOpcode.G2G_UnitListRequest)]
	[ProtoContract]
	public partial class G2G_UnitListRequest: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

	}

	[Message(InnerOpcode.G2G_UnitListResponse)]
	[ProtoContract]
	public partial class G2G_UnitListResponse: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public int OnLinePlayer { get; set; }

		[ProtoMember(2)]
		public int OnLineRobot { get; set; }

		[ProtoMember(3)]
		public int YaCeRobot { get; set; }

		[ProtoMember(4)]
		public List<long> UnitList = new List<long>();

	}

//后台/GM 命令所在进程 -> 邮件服：向指定角色或全服发送奖励邮件。
	[ResponseType(nameof(E2M_GMEMailSendResponse))]
	[Message(InnerOpcode.M2E_GMEMailSendRequest)]
	[ProtoContract]
	public partial class M2E_GMEMailSendRequest: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(2)]
		public string Itemlist { get; set; }

//itemflags 为奖励交易状态码（不是位掩码）：0可交易、1装备后绑定、2副本内可交易、8限、9禁交易、20继承；缺省/空按0，无材料时20按0
		[ProtoMember(3)]
		public string Title { get; set; }

		[ProtoMember(4)]
		public string UserName { get; set; }

		[ProtoMember(5)]
		public int MailType { get; set; }

	}

//邮件服 -> 后台/GM 命令所在进程：返回受理/发送结果；全服邮件成功表示已受理，后续逐玩家投递。
	[Message(InnerOpcode.E2M_GMEMailSendResponse)]
	[ProtoContract]
	public partial class E2M_GMEMailSendResponse: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

//GM  end####################################################
//Gate  begin####################################################
// 代码目录：Server/Hotfix/Danger/Gate
	[ResponseType(nameof(G2T_GateUnitInfoResponse))]
	[Message(InnerOpcode.T2G_GateUnitInfoRequest)]
	[ProtoContract]
	public partial class T2G_GateUnitInfoRequest: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long UserID { get; set; }

	}

	[Message(InnerOpcode.G2T_GateUnitInfoResponse)]
	[ProtoContract]
	public partial class G2T_GateUnitInfoResponse: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public long SessionInstanceId { get; set; }

		[ProtoMember(2)]
		public int PlayerState { get; set; }

		[ProtoMember(3)]
		public long UnitId { get; set; }

	}

// 跨服组队：把玩家后续的离队、跟随、查队伍指到队伍所在的组队服。TeamServerId 为 0 时改回归属服。
	[ResponseType(nameof(G2T_SetTeamServerResponse))]
	[Message(InnerOpcode.T2G_SetTeamServerRequest)]
	[ProtoContract]
	public partial class T2G_SetTeamServerRequest: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long UserID { get; set; }

		[ProtoMember(2)]
		public long TeamServerId { get; set; }

	}

	[Message(InnerOpcode.G2T_SetTeamServerResponse)]
	[ProtoContract]
	public partial class G2T_SetTeamServerResponse: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

//Gate  end####################################################
//Robot  begin####################################################
// 代码目录：Robot/Hotfix/Robot
//通知机器人进程
	[Message(InnerOpcode.G2Robot_MessageRequest)]
	[ProtoContract]
	public partial class G2Robot_MessageRequest: Object, IActorMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public int Zone { get; set; }

		[ProtoMember(2)]
		public int MessageType { get; set; }

		[ProtoMember(3)]
		public string Message { get; set; }

	}

//Robot  end####################################################
//DBCache  begin####################################################
// 代码目录：Server/Hotfix/Danger/DBCache
	[ResponseType(nameof(D2M_DeleteUnit))]
	[Message(InnerOpcode.M2D_DeleteUnit)]
	[ProtoContract]
	public partial class M2D_DeleteUnit: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public long UnitId { get; set; }

	}

	[Message(InnerOpcode.D2M_DeleteUnit)]
	[ProtoContract]
	public partial class D2M_DeleteUnit: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

//DBCache  end####################################################
//FubenCenter  begin####################################################
// 代码目录：Server/Hotfix/Danger/FubenCenter
//公共地图Id
	[ResponseType(nameof(F2M_YeWaiSceneIdResponse))]
	[Message(InnerOpcode.M2F_YeWaiSceneIdRequest)]
	[ProtoContract]
	public partial class M2F_YeWaiSceneIdRequest: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(2)]
		public int SceneId { get; set; }

		[ProtoMember(3)]
		public long UnitId { get; set; }

	}

	[Message(InnerOpcode.F2M_YeWaiSceneIdResponse)]
	[ProtoContract]
	public partial class F2M_YeWaiSceneIdResponse: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(2)]
		public long FubenInstanceId { get; set; }

	}

	[ResponseType(nameof(F2M_FubenCenterListResponse))]
	[Message(InnerOpcode.M2F_FubenCenterListRequest)]
	[ProtoContract]
	public partial class M2F_FubenCenterListRequest: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

	}

	[Message(InnerOpcode.F2M_FubenCenterListResponse)]
	[ProtoContract]
	public partial class F2M_FubenCenterListResponse: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public List<long> FubenInstanceList = new List<long>();

	}

//进入战场 [fubencenter-fubenwork]
	[ResponseType(nameof(FubenCenter2M_BattleEnterResponse))]
	[Message(InnerOpcode.M2FubenCenter_BattleEnterRequest)]
	[ProtoContract]
	public partial class M2FubenCenter_BattleEnterRequest: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long UserID { get; set; }

		[ProtoMember(2)]
		public int SceneId { get; set; }

	}

	[Message(InnerOpcode.FubenCenter2M_BattleEnterResponse)]
	[ProtoContract]
	public partial class FubenCenter2M_BattleEnterResponse: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(2)]
		public long FubenInstanceId { get; set; }

		[ProtoMember(3)]
		public int Camp { get; set; }

	}

//副本分配中心服
	[ResponseType(nameof(F2M_FubenCenterOpenResponse))]
	[Message(InnerOpcode.M2F_FubenCenterOperateRequest)]
	[ProtoContract]
	public partial class M2F_FubenCenterOperateRequest: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public int OperateType { get; set; }

		[ProtoMember(2)]
		public long FubenInstanceId { get; set; }

		[ProtoMember(3)]
		public int SceneType { get; set; }

	}

	[Message(InnerOpcode.F2M_FubenCenterOpenResponse)]
	[ProtoContract]
	public partial class F2M_FubenCenterOpenResponse: Object, IActorResponse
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

//FubenCenter  end####################################################
//Main  begin####################################################
// 代码目录：Server/Hotfix/Danger/Main
//踢出掉线玩家
	[Message(InnerOpcode.G2M_KickPlayerRequest)]
	[ProtoContract]
	public partial class G2M_KickPlayerRequest: Object, IActorLocationMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(2)]
		public long UnitId { get; set; }

		[ProtoMember(3)]
		public long SceneId { get; set; }

	}

	[ResponseType(nameof(M2A_KickOutPlayerResponse))]
	[Message(InnerOpcode.A2M_KickOutPlayerRequest)]
	[ProtoContract]
	public partial class A2M_KickOutPlayerRequest: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(2)]
		public long UnitID { get; set; }

	}

	[Message(InnerOpcode.M2A_KickOutPlayerResponse)]
	[ProtoContract]
	public partial class M2A_KickOutPlayerResponse: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[ResponseType(nameof(M2Popularize_RewardResponse))]
	[Message(InnerOpcode.Popularize2M_RewardRequest)]
	[ProtoContract]
	public partial class Popularize2M_RewardRequest: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(5)]
		public List<RewardItem> ReardList = new List<RewardItem>();

	}

	[Message(InnerOpcode.M2Popularize_RewardResponse)]
	[ProtoContract]
	public partial class M2Popularize_RewardResponse: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public string Message { get; set; }

		[ProtoMember(92)]
		public int Error { get; set; }

	}

	[ResponseType(nameof(M2M_AllPlayerListResponse))]
	[Message(InnerOpcode.M2M_AllPlayerListRequest)]
	[ProtoContract]
	public partial class M2M_AllPlayerListRequest: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

	}

	[Message(InnerOpcode.M2M_AllPlayerListResponse)]
	[ProtoContract]
	public partial class M2M_AllPlayerListResponse: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public List<long> AllPlayers = new List<long>();

	}

	[ResponseType(nameof(M2G_RechargeResultResponse))]
	[Message(InnerOpcode.G2M_RechargeResultRequest)]
	[ProtoContract]
	public partial class G2M_RechargeResultRequest: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long Id { get; set; }

		[ProtoMember(2)]
		public int RechargeNumber { get; set; }

		[ProtoMember(4)]
		public string OrderInfo { get; set; }

		[ProtoMember(7)]
		public int RechargeType { get; set; }

	}

	[Message(InnerOpcode.M2G_RechargeResultResponse)]
	[ProtoContract]
	public partial class M2G_RechargeResultResponse: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

//Main  end####################################################
//SoloServer  begin####################################################
// 代码目录：Server/Hotfix/Danger/SoloServer
	[ResponseType(nameof(S2M_SoloMatchResponse))]
	[Message(InnerOpcode.M2S_SoloMatchRequest)]
	[ProtoContract]
	public partial class M2S_SoloMatchRequest: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public SoloPlayerInfo SoloPlayerInfo { get; set; }

	}

	[Message(InnerOpcode.S2M_SoloMatchResponse)]
	[ProtoContract]
	public partial class S2M_SoloMatchResponse: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[ResponseType(nameof(S2M_SoloEnterResponse))]
	[Message(InnerOpcode.M2S_SoloEnterRequest)]
	[ProtoContract]
	public partial class M2S_SoloEnterRequest: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long FubenId { get; set; }

	}

	[Message(InnerOpcode.S2M_SoloEnterResponse)]
	[ProtoContract]
	public partial class S2M_SoloEnterResponse: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public long FubenInstanceId { get; set; }

	}

//SoloServer  end####################################################
//Happy  begin####################################################
// 代码目录：Server/Hotfix/Danger/Happy
//进入喜从天降
	[ResponseType(nameof(H2M_HapplyEnterResponse))]
	[Message(InnerOpcode.M2H_HapplyEnterRequest)]
	[ProtoContract]
	public partial class M2H_HapplyEnterRequest: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long UnitId { get; set; }

		[ProtoMember(2)]
		public int SceneId { get; set; }

	}

	[Message(InnerOpcode.H2M_HapplyEnterResponse)]
	[ProtoContract]
	public partial class H2M_HapplyEnterResponse: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(2)]
		public long FubenInstanceId { get; set; }

		[ProtoMember(3)]
		public int Position { get; set; }

	}

//Happy  end####################################################
//Activity  begin####################################################
// 代码目录：Server/Hotfix/Danger/Activity
	[ResponseType(nameof(M2L_WeChatOABindResult))]
	[Message(InnerOpcode.L2M_WeChatOABindResult)]
	[ProtoContract]
	public partial class L2M_WeChatOABindResult: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public long UnitID { get; set; }

		[ProtoMember(2)]
		public int BindResult { get; set; }

	}

	[Message(InnerOpcode.M2L_WeChatOABindResult)]
	[ProtoContract]
	public partial class M2L_WeChatOABindResult: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[Message(InnerOpcode.G2M_DailyReset)]
	[ProtoContract]
	public partial class G2M_DailyReset: Object, IActorLocationMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

	}

//Activity  end####################################################
//FubenWork  begin####################################################
// 代码目录：Server/Hotfix/Danger/FubenWork
//进入副本 不走副本中心服
	[ResponseType(nameof(FubenWork2M_EnterResponse))]
	[Message(InnerOpcode.M2FubenWork_EnterRequest)]
	[ProtoContract]
	public partial class M2FubenWork_EnterRequest: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long UserID { get; set; }

		[ProtoMember(2)]
		public int SceneId { get; set; }

		[ProtoMember(3)]
		public int TransferId { get; set; }

		[ProtoMember(4)]
		public int Difficulty { get; set; }

		[ProtoMember(5)]
		public int SceneType { get; set; }

	}

	[Message(InnerOpcode.FubenWork2M_EnterResponse)]
	[ProtoContract]
	public partial class FubenWork2M_EnterResponse: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(2)]
		public long FubenInstanceId { get; set; }

		[ProtoMember(3)]
		public long FubenId { get; set; }

	}

//退出副本
	[ResponseType(nameof(FubenWork2M_ExitResponse))]
	[Message(InnerOpcode.M2FubenWork_ExitRequest)]
	[ProtoContract]
	public partial class M2FubenWork_ExitRequest: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public int SceneType { get; set; }

		[ProtoMember(2)]
		public long FubenInstanceId { get; set; }

		[ProtoMember(3)]
		public long FubenId { get; set; }

		[ProtoMember(4)]
		public List<long> Camp1Player = new List<long>();

		[ProtoMember(5)]
		public List<long> Camp2Player = new List<long>();

	}

	[Message(InnerOpcode.FubenWork2M_ExitResponse)]
	[ProtoContract]
	public partial class FubenWork2M_ExitResponse: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

//FubenWork  end####################################################
//ConsignServer  begin####################################################
// 代码目录：Server/Hotfix/Danger/ConsignServer；Server/Hotfix/Danger/ConsignServer/Handler
	[ResponseType(nameof(Consign2M_ShangJiaResponse))]
	[Message(InnerOpcode.M2Consign_ShangJiaRequest)]
	[ProtoContract]
	public partial class M2Consign_ShangJiaRequest: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(2)]
		public ConsignItemInfo ConsignItemInfo { get; set; }

		[ProtoMember(3)]
		public long UnitID { get; set; }

		[ProtoMember(4)]
		public long PaiMaiTodayGold { get; set; }

	}

	[Message(InnerOpcode.Consign2M_ShangJiaResponse)]
	[ProtoContract]
	public partial class Consign2M_ShangJiaResponse: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

//角色逻辑服→交易服：按上架记录校验购买数量和购买资格，扣减货架库存并返回成交商品。
	[ResponseType(nameof(Consign2M_BuyResponse))]
	[Message(InnerOpcode.M2Consign_BuyRequest)]
	[ProtoContract]
	public partial class M2Consign_BuyRequest: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public ConsignItemInfo ConsignItemInfo { get; set; }

		[ProtoMember(2)]
		public long Gold { get; set; }

		[ProtoMember(3)]
		public int BuyNum { get; set; }

		[ProtoMember(4)]
		public long UnitId { get; set; }

	}

	[Message(InnerOpcode.Consign2M_BuyResponse)]
	[ProtoContract]
	public partial class Consign2M_BuyResponse: Object, IActorResponse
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

	[ResponseType(nameof(Consign2M_XiaJiaResponse))]
	[Message(InnerOpcode.M2Consign_XiaJiaRequest)]
	[ProtoContract]
	public partial class M2Consign_XiaJiaRequest: Object, IActorRequest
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
		public long UnitID { get; set; }

	}

	[Message(InnerOpcode.Consign2M_XiaJiaResponse)]
	[ProtoContract]
	public partial class Consign2M_XiaJiaResponse: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(2)]
		public ConsignItemInfo ConsignItemInfo { get; set; }

	}

	[ResponseType(nameof(Consign2R_DeleteRoleData))]
	[Message(InnerOpcode.R2Consign_DeleteRoleData)]
	[ProtoContract]
	public partial class R2Consign_DeleteRoleData: Object, IActorRequest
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
		public int DeleteType { get; set; }

	}

	[Message(InnerOpcode.Consign2R_DeleteRoleData)]
	[ProtoContract]
	public partial class Consign2R_DeleteRoleData: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[ResponseType(nameof(Consign2M_WantBuyAddResponse))]
	[Message(InnerOpcode.M2Consign_WantBuyAddRequest)]
	[ProtoContract]
	public partial class M2Consign_WantBuyAddRequest: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public ConsignWantBuyInfo WantBuyInfo { get; set; }

	}

	[Message(InnerOpcode.Consign2M_WantBuyAddResponse)]
	[ProtoContract]
	public partial class Consign2M_WantBuyAddResponse: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[ResponseType(nameof(Consign2M_WantBuyCancelResponse))]
	[Message(InnerOpcode.M2Consign_WantBuyCancelRequest)]
	[ProtoContract]
	public partial class M2Consign_WantBuyCancelRequest: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long WantBuyId { get; set; }

		[ProtoMember(2)]
		public long UserId { get; set; }

	}

// 交易服 → 角色逻辑服：取消求购的剩余数量与单价，角色逻辑服按二者乘积退还预扣款。
	[Message(InnerOpcode.Consign2M_WantBuyCancelResponse)]
	[ProtoContract]
	public partial class Consign2M_WantBuyCancelResponse: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public int RefundNum { get; set; }

		[ProtoMember(2)]
		public long Price { get; set; }

	}

	[ResponseType(nameof(Consign2M_WantBuyDealResponse))]
	[Message(InnerOpcode.M2Consign_WantBuyDealRequest)]
	[ProtoContract]
	public partial class M2Consign_WantBuyDealRequest: Object, IActorRequest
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
		public int SellNum { get; set; }

		[ProtoMember(5)]
		public long SellerUserId { get; set; }

	}

// 交易服 → 角色逻辑服：求购成交的买方、实际数量及单价，角色逻辑服据此发放资产和保存历史。
	[Message(InnerOpcode.Consign2M_WantBuyDealResponse)]
	[ProtoContract]
	public partial class Consign2M_WantBuyDealResponse: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public long BuyerUserId { get; set; }

		[ProtoMember(2)]
		public int DealNum { get; set; }

		[ProtoMember(3)]
		public long Price { get; set; }

		[ProtoMember(4)]
		public string BuyerPlayerName { get; set; }

	}

// 角色逻辑服 → 归属交易服：在扣款、交付完成后保存成交快照，普通寄售和求购共用。
	[ResponseType(nameof(Consign2M_RecordAddResponse))]
	[Message(InnerOpcode.M2Consign_RecordAddRequest)]
	[ProtoContract]
	public partial class M2Consign_RecordAddRequest: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long UserId { get; set; }

		[ProtoMember(2)]
		public ConsignRecordInfo Record { get; set; }

	}

// 交易服 → 角色逻辑服：记录保存及两侧上限裁剪结果；不重复扣款或发放物品。
	[Message(InnerOpcode.Consign2M_RecordAddResponse)]
	[ProtoContract]
	public partial class Consign2M_RecordAddResponse: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

// 角色逻辑服 → 归属交易服：按已登录角色身份查询本人买卖记录。
	[ResponseType(nameof(Consign2M_RecordListResponse))]
	[Message(InnerOpcode.M2Consign_RecordListRequest)]
	[ProtoContract]
	public partial class M2Consign_RecordListRequest: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long UserId { get; set; }

	}

// 交易服 → 角色逻辑服：购买、出售记录分别按成交时间倒序返回，相同时间按记录 ID 倒序。
	[Message(InnerOpcode.Consign2M_RecordListResponse)]
	[ProtoContract]
	public partial class Consign2M_RecordListResponse: Object, IActorResponse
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

//ConsignServer  end####################################################
//UnionServer  begin####################################################
// 代码目录：Server/Hotfix/Danger/UnionServer
//公会 start####################################################
	[ResponseType(nameof(U2M_UnionCreateResponse))]
	[Message(InnerOpcode.M2U_UnionCreateRequest)]
	[ProtoContract]
	public partial class M2U_UnionCreateRequest: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public string UnionName { get; set; }

		[ProtoMember(7)]
		public string UnionNotice { get; set; }

		[ProtoMember(2)]
		public string UnionPurpose { get; set; }

		[ProtoMember(4)]
		public long UserID { get; set; }

		[ProtoMember(5)]
		public int UnionBanner { get; set; }

		[ProtoMember(6)]
		public int UnionPattern { get; set; }

	}

	[Message(InnerOpcode.U2M_UnionCreateResponse)]
	[ProtoContract]
	public partial class U2M_UnionCreateResponse: Object, IActorResponse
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

//离开公会
	[ResponseType(nameof(U2M_UnionLeaveResponse))]
	[Message(InnerOpcode.M2U_UnionLeaveRequest)]
	[ProtoContract]
	public partial class M2U_UnionLeaveRequest: Object, IActorRequest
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

	[Message(InnerOpcode.U2M_UnionLeaveResponse)]
	[ProtoContract]
	public partial class U2M_UnionLeaveResponse: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

//转让族长
	[ResponseType(nameof(U2M_UnionTransferResponse))]
	[Message(InnerOpcode.M2U_UnionTransferRequest)]
	[ProtoContract]
	public partial class M2U_UnionTransferRequest: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long NewLeader { get; set; }

		[ProtoMember(2)]
		public long UnitID { get; set; }

		[ProtoMember(3)]
		public long UnionId { get; set; }

	}

	[Message(InnerOpcode.U2M_UnionTransferResponse)]
	[ProtoContract]
	public partial class U2M_UnionTransferResponse: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

//家族操作  1增加经验  2获取等级  6增加工会资源(Items)；3/4/5(捐献/工会金币)已废弃
	[ResponseType(nameof(U2M_UnionOperationResponse))]
	[Message(InnerOpcode.M2U_UnionOperationRequest)]
	[ProtoContract]
	public partial class M2U_UnionOperationRequest: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long UnionId { get; set; }

		[ProtoMember(2)]
		public int OperateType { get; set; }

		[ProtoMember(3)]
		public string Par { get; set; }

		[ProtoMember(4)]
		public long UnitId { get; set; }

		[ProtoMember(5)]
		public List<RewardItem> Items = new List<RewardItem>();

	}

	[Message(InnerOpcode.U2M_UnionOperationResponse)]
	[ProtoContract]
	public partial class U2M_UnionOperationResponse: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public string Par { get; set; }

	}

//同步公会成员展示。贡献、职位、入会时间由公会服维护，不在这里改。
	[ResponseType(nameof(U2M_UnionMemberSyncResponse))]
	[Message(InnerOpcode.M2U_UnionMemberSyncRequest)]
	[ProtoContract]
	public partial class M2U_UnionMemberSyncRequest: Object, IActorRequest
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
		public string PlayerName { get; set; }

		[ProtoMember(4)]
		public int PlayerLevel { get; set; }

		[ProtoMember(5)]
		public int Combat { get; set; }

		[ProtoMember(6)]
		public int Occ { get; set; }

		[ProtoMember(7)]
		public int OccTwo { get; set; }

		[ProtoMember(8)]
		public int RoleHeadId { get; set; }

		[ProtoMember(9)]
		public int RoleHeadFrame { get; set; }

	}

	[Message(InnerOpcode.U2M_UnionMemberSyncResponse)]
	[ProtoContract]
	public partial class U2M_UnionMemberSyncResponse: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[ResponseType(nameof(U2M_UnionKeJiLearnResponse))]
	[Message(InnerOpcode.M2U_UnionKeJiLearnRequest)]
	[ProtoContract]
	public partial class M2U_UnionKeJiLearnRequest: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long UnionId { get; set; }

		[ProtoMember(2)]
		public int KeJiId { get; set; }

		[ProtoMember(3)]
		public int Position { get; set; }

	}

	[Message(InnerOpcode.U2M_UnionKeJiLearnResponse)]
	[ProtoContract]
	public partial class U2M_UnionKeJiLearnResponse: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[Message(InnerOpcode.M2U_UnionInviteReplyMessage)]
	[ProtoContract]
	public partial class M2U_UnionInviteReplyMessage: Object, IActorMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public long UnionId { get; set; }

		[ProtoMember(2)]
		public int ReplyCode { get; set; }

		[ProtoMember(3)]
		public long UnitID { get; set; }

	}

//公会仓库 Map→Union
	[ResponseType(nameof(U2M_UnionWarehousePasswordResponse))]
	[Message(InnerOpcode.M2U_UnionWarehousePasswordRequest)]
	[ProtoContract]
	public partial class M2U_UnionWarehousePasswordRequest: Object, IActorRequest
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
		public string OldPassword { get; set; }

		[ProtoMember(4)]
		public string NewPassword { get; set; }

	}

	[Message(InnerOpcode.U2M_UnionWarehousePasswordResponse)]
	[ProtoContract]
	public partial class U2M_UnionWarehousePasswordResponse: Object, IActorResponse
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
	[ResponseType(nameof(U2M_UnionWarehousePutResponse))]
	[Message(InnerOpcode.M2U_UnionWarehousePutRequest)]
	[ProtoContract]
	public partial class M2U_UnionWarehousePutRequest: Object, IActorRequest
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
		public BagInfo BagInfo { get; set; }

		[ProtoMember(4)]
		public int ItemID { get; set; }

		[ProtoMember(5)]
		public int ItemNum { get; set; }

	}

	[Message(InnerOpcode.U2M_UnionWarehousePutResponse)]
	[ProtoContract]
	public partial class U2M_UnionWarehousePutResponse: Object, IActorResponse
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
	[ResponseType(nameof(U2M_UnionWarehouseTakeResponse))]
	[Message(InnerOpcode.M2U_UnionWarehouseTakeRequest)]
	[ProtoContract]
	public partial class M2U_UnionWarehouseTakeRequest: Object, IActorRequest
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
		public long BagInfoID { get; set; }

		[ProtoMember(4)]
		public int ItemID { get; set; }

		[ProtoMember(5)]
		public int ItemNum { get; set; }

// 字段 6 原密码字段停用。
		[ProtoMember(8)]
		public bool Preview { get; set; }

		[ProtoMember(9)]
		public string AccessToken { get; set; }

	}

	[Message(InnerOpcode.U2M_UnionWarehouseTakeResponse)]
	[ProtoContract]
	public partial class U2M_UnionWarehouseTakeResponse: Object, IActorResponse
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

		[ProtoMember(3)]
		public BagInfo BagInfo { get; set; }

	}

	[ResponseType(nameof(Union2G_EnterUnion))]
	[Message(InnerOpcode.G2Union_EnterUnion)]
	[ProtoContract]
	public partial class G2Union_EnterUnion: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public string Name { get; set; }

		[ProtoMember(2)]
		public long UnitId { get; set; }

	}

	[Message(InnerOpcode.Union2G_EnterUnion)]
	[ProtoContract]
	public partial class Union2G_EnterUnion: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(2)]
		public long WinUnionId { get; set; }

		[ProtoMember(3)]
		public int DonationRankId { get; set; }

		[ProtoMember(4)]
		public long LeaderId { get; set; }

	}

//进入家族地图
	[ResponseType(nameof(U2M_UnionEnterResponse))]
	[Message(InnerOpcode.M2U_UnionEnterRequest)]
	[ProtoContract]
	public partial class M2U_UnionEnterRequest: Object, IActorRequest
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
		public int SceneId { get; set; }

		[ProtoMember(4)]
		public int OperateType { get; set; }

	}

	[Message(InnerOpcode.U2M_UnionEnterResponse)]
	[ProtoContract]
	public partial class U2M_UnionEnterResponse: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public int FubenId { get; set; }

		[ProtoMember(2)]
		public long FubenInstanceId { get; set; }

	}

// 角色正式删除时，Realm -> 公会服：移除角色的公会成员和申请记录；删除会长时按成员列表顺序接任，无人则解散。
	[ResponseType(nameof(Union2R_DeleteRoleData))]
	[Message(InnerOpcode.R2Union_DeleteRoleData)]
	[ProtoContract]
	public partial class R2Union_DeleteRoleData: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long UnitId { get; set; }

	}

// 公会服 -> Realm：Error=0 表示成员清理、会长交接及公会存库完成；非 0 时停止本次删角。
	[Message(InnerOpcode.Union2R_DeleteRoleData)]
	[ProtoContract]
	public partial class Union2R_DeleteRoleData: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

//公会邮件：UnitId、UnionId 由地图服填写，公会服校验帮主身份
	[ResponseType(nameof(U2M_UnionSendMailResponse))]
	[Message(InnerOpcode.M2U_UnionSendMailRequest)]
	[ProtoContract]
	public partial class M2U_UnionSendMailRequest: Object, IActorRequest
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
		public string Title { get; set; }

		[ProtoMember(4)]
		public string Content { get; set; }

	}

	[Message(InnerOpcode.U2M_UnionSendMailResponse)]
	[ProtoContract]
	public partial class U2M_UnionSendMailResponse: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

//公会仓库独立验密
	[ResponseType(nameof(U2M_UnionWarehouseVerifyResponse))]
	[Message(InnerOpcode.M2U_UnionWarehouseVerifyRequest)]
	[ProtoContract]
	public partial class M2U_UnionWarehouseVerifyRequest: Object, IActorRequest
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
		public string Password { get; set; }

	}

	[Message(InnerOpcode.U2M_UnionWarehouseVerifyResponse)]
	[ProtoContract]
	public partial class U2M_UnionWarehouseVerifyResponse: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public string AccessToken { get; set; }

	}

// 公会仓库扩容：地图服 -> 公会服；先预检，再扣会长个人费用后提交，身份和扩容次数均由公会服校验。
	[ResponseType(nameof(U2M_UnionWarehouseBuyCellResponse))]
	[Message(InnerOpcode.M2U_UnionWarehouseBuyCellRequest)]
	[ProtoContract]
	public partial class M2U_UnionWarehouseBuyCellRequest: Object, IActorRequest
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
		public bool Preview { get; set; }

		[ProtoMember(4)]
		public int AddedCellNum { get; set; }

	}

// 公会服 -> 地图服：预检返回扣费依据；提交成功后返回最新累计格数。
	[Message(InnerOpcode.U2M_UnionWarehouseBuyCellResponse)]
	[ProtoContract]
	public partial class U2M_UnionWarehouseBuyCellResponse: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public int AddedCellNum { get; set; }

		[ProtoMember(2)]
		public RewardItem Cost { get; set; }

	}

//公会改名：UnitId、UnionId 由地图服填写
	[ResponseType(nameof(U2M_UnionRenameResponse))]
	[Message(InnerOpcode.M2U_UnionRenameRequest)]
	[ProtoContract]
	public partial class M2U_UnionRenameRequest: Object, IActorRequest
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
		public string NewName { get; set; }

		[ProtoMember(4)]
		public bool Preview { get; set; }

	}

	[Message(InnerOpcode.U2M_UnionRenameResponse)]
	[ProtoContract]
	public partial class U2M_UnionRenameResponse: Object, IActorResponse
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

//UnionServer  end####################################################
//Union  begin####################################################
// 代码目录：Server/Hotfix/Danger/Union
///转让族长
	[Message(InnerOpcode.M2M_UnionTransferMessage)]
	[ProtoContract]
	public partial class M2M_UnionTransferMessage: Object, IActorLocationMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public int UnionLeader { get; set; }

	}

//公会踢人
	[ResponseType(nameof(M2U_UnionKickOutResponse))]
	[Message(InnerOpcode.U2M_UnionKickOutRequest)]
	[ProtoContract]
	public partial class U2M_UnionKickOutRequest: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long UserId { get; set; }

	}

	[Message(InnerOpcode.M2U_UnionKickOutResponse)]
	[ProtoContract]
	public partial class M2U_UnionKickOutResponse: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

//加速完成
	[ResponseType(nameof(M2U_UnionKeJiQuickResponse))]
	[Message(InnerOpcode.U2M_UnionKeJiQuickRequest)]
	[ProtoContract]
	public partial class U2M_UnionKeJiQuickRequest: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public int Cost { get; set; }

	}

	[Message(InnerOpcode.M2U_UnionKeJiQuickResponse)]
	[ProtoContract]
	public partial class M2U_UnionKeJiQuickResponse: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

//入会通知
	[ResponseType(nameof(M2U_UnionApplyResponse))]
	[Message(InnerOpcode.U2M_UnionApplyRequest)]
	[ProtoContract]
	public partial class U2M_UnionApplyRequest: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long UnionId { get; set; }

		[ProtoMember(2)]
		public string UnionName { get; set; }

	}

	[Message(InnerOpcode.M2U_UnionApplyResponse)]
	[ProtoContract]
	public partial class M2U_UnionApplyResponse: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

//公会改名同步到玩家显示缓存
	[ResponseType(nameof(M2U_UnionSetNameResponse))]
	[Message(InnerOpcode.U2M_UnionSetNameRequest)]
	[ProtoContract]
	public partial class U2M_UnionSetNameRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public string UnionName { get; set; }

	}

	[Message(InnerOpcode.M2U_UnionSetNameResponse)]
	[ProtoContract]
	public partial class M2U_UnionSetNameResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

//Union  end####################################################
//HomeServer  begin####################################################
// 代码目录：Server/Hotfix/Danger/HomeServer
//进入家园
	[ResponseType(nameof(Home2M_EnterResponse))]
	[Message(InnerOpcode.M2Home_EnterRequest)]
	[ProtoContract]
	public partial class M2Home_EnterRequest: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long MasterId { get; set; }

		[ProtoMember(2)]
		public long UnitId { get; set; }

		[ProtoMember(3)]
		public int SceneId { get; set; }

	}

	[Message(InnerOpcode.Home2M_EnterResponse)]
	[ProtoContract]
	public partial class Home2M_EnterResponse: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public int FubenId { get; set; }

		[ProtoMember(2)]
		public long FubenInstanceId { get; set; }

	}

//HomeServer  end####################################################
//Home  begin####################################################
// 代码目录：Server/Hotfix/Danger/Home；Server/Hotfix/Danger/Home/Handler
	[ResponseType(nameof(M2M_HomeOperateResponse))]
	[Message(InnerOpcode.M2M_HomeOperateRequest)]
	[ProtoContract]
	public partial class M2M_HomeOperateRequest: Object, IActorLocationRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public HomeOperate OperateType { get; set; }

	}

	[Message(InnerOpcode.M2M_HomeOperateResponse)]
	[ProtoContract]
	public partial class M2M_HomeOperateResponse: Object, IActorLocationResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

//Home  end####################################################
//Chat  begin####################################################
// 代码目录：Server/Hotfix/Danger/Chat
	[ResponseType(nameof(Chat2G_EnterChat))]
	[Message(InnerOpcode.G2Chat_EnterChat)]
	[ProtoContract]
	public partial class G2Chat_EnterChat: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public string Name { get; set; }

		[ProtoMember(2)]
		public long UnitId { get; set; }

		[ProtoMember(3)]
		public long GateSessionActorId { get; set; }

		[ProtoMember(4)]
		public long UnionId { get; set; }

		[ProtoMember(5)]
		public int Level { get; set; }

		[ProtoMember(6)]
		public long LastOfflineTime { get; set; }

		[ProtoMember(7)]
		public long CreateTime { get; set; }

		[ProtoMember(8)]
		public int RoleHeadId { get; set; }

		[ProtoMember(9)]
		public int RoleHeadFrame { get; set; }

		[ProtoMember(10)]
		public int VipLevel { get; set; }

		[ProtoMember(11)]
		public int TitleId { get; set; }

	}

	[Message(InnerOpcode.Chat2G_EnterChat)]
	[ProtoContract]
	public partial class Chat2G_EnterChat: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public long ChatInfoUnitInstanceId { get; set; }

	}

	[ResponseType(nameof(Chat2M_UpdateRole))]
// 等级、头像、头像框变化后，刷新本服和战区聊天服上的展示数据。
	[Message(InnerOpcode.M2Chat_UpdateRole)]
	[ProtoContract]
	public partial class M2Chat_UpdateRole: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(2)]
		public long UnitId { get; set; }

		[ProtoMember(5)]
		public int Level { get; set; }

		[ProtoMember(6)]
		public int RoleHeadId { get; set; }

		[ProtoMember(7)]
		public int RoleHeadFrame { get; set; }

	}

	[Message(InnerOpcode.Chat2M_UpdateRole)]
	[ProtoContract]
	public partial class Chat2M_UpdateRole: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

// 聊天发言成功后通知地图记任务。910 任意频道，911 指定频道。
	[Message(InnerOpcode.Chat2M_SendChat)]
	[ProtoContract]
	public partial class Chat2M_SendChat: Object, IActorLocationMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public int ChannelId { get; set; }

	}

	[ResponseType(nameof(Chat2G_RequestExitChat))]
	[Message(InnerOpcode.G2Chat_RequestExitChat)]
	[ProtoContract]
	public partial class G2Chat_RequestExitChat: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

	}

	[Message(InnerOpcode.Chat2G_RequestExitChat)]
	[ProtoContract]
	public partial class Chat2G_RequestExitChat: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[ResponseType(nameof(Chat2M_UpdateChatShow))]
// VIP 或当前称号变化后，刷新聊天服上的展示数据。
	[Message(InnerOpcode.M2Chat_UpdateChatShow)]
	[ProtoContract]
	public partial class M2Chat_UpdateChatShow: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(2)]
		public long UnitId { get; set; }

		[ProtoMember(1)]
		public int VipLevel { get; set; }

		[ProtoMember(3)]
		public int TitleId { get; set; }

	}

	[Message(InnerOpcode.Chat2M_UpdateChatShow)]
	[ProtoContract]
	public partial class Chat2M_UpdateChatShow: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[ResponseType(nameof(Chat2Mail_GetUnitList))]
	[Message(InnerOpcode.Mail2Chat_GetUnitList)]
	[ProtoContract]
	public partial class Mail2Chat_GetUnitList: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

	}

	[Message(InnerOpcode.Chat2Mail_GetUnitList)]
	[ProtoContract]
	public partial class Chat2Mail_GetUnitList: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public List<long> OnlineUnitIdList = new List<long>();

	}

	[ResponseType(nameof(Chat2M_UpdateUnion))]
	[Message(InnerOpcode.M2Chat_UpdateUnion)]
	[ProtoContract]
	public partial class M2Chat_UpdateUnion: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(2)]
		public long UnitId { get; set; }

		[ProtoMember(4)]
		public long UnionId { get; set; }

	}

	[Message(InnerOpcode.Chat2M_UpdateUnion)]
	[ProtoContract]
	public partial class Chat2M_UpdateUnion: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[Message(InnerOpcode.T2Chat_WorldChatMessage)]
	[ProtoContract]
	public partial class T2Chat_WorldChatMessage: Object, IActorMessage
	{
		[ProtoMember(1)]
		public ChatInfo ChatInfo { get; set; }

	}

	[ResponseType(nameof(Chat2M_SendMarqueeResponse))]
	[Message(InnerOpcode.M2Chat_SendMarquee)]
	[ProtoContract]
	public partial class M2Chat_SendMarquee: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public int MarqueeId { get; set; }

		[ProtoMember(2)]
		public long ExpireTime { get; set; }

		[ProtoMember(3)]
		public List<string> ParamList = new List<string>();

	}

	[Message(InnerOpcode.Chat2M_SendMarqueeResponse)]
	[ProtoContract]
	public partial class Chat2M_SendMarqueeResponse: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

//Chat  end####################################################
//Mail  begin####################################################
// 代码目录：Server/Hotfix/Danger/Mail
	[Message(InnerOpcode.ServerMailItem)]
	[ProtoContract]
	public partial class ServerMailItem: Object
	{
		[ProtoMember(1)]
		public int MailType { get; set; }

		[ProtoMember(2)]
		public string ParasmNew { get; set; }

		[ProtoMember(3)]
		public List<BagInfo> ItemList = new List<BagInfo>();

		[ProtoMember(4)]
		public long EndTime { get; set; }

		[ProtoMember(5)]
		public int ServerMailIId { get; set; }

		[ProtoMember(6)]
		public int Parasm { get; set; }

		[ProtoMember(7)]
		public List<IntLongPair> ResourceList = new List<IntLongPair>();

	}

//邮件服 -> 在线角色服：通知存在新的全服邮件；角色服拉取未处理快照，写入邮箱后再推进进度。
	[Message(InnerOpcode.Mail2M_SendServerMailItem)]
	[ProtoContract]
	public partial class Mail2M_SendServerMailItem: Object, IActorLocationMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public int ServerMailIdMax { get; set; }

	}

//角色服 -> 邮件服：登录或在线通知时，获取未处理的全服邮件快照，不在邮件服直接写玩家邮箱。
	[ResponseType(nameof(Mail2G_EnterMail))]
	[Message(InnerOpcode.G2Mail_EnterMail)]
	[ProtoContract]
	public partial class G2Mail_EnterMail: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(1)]
		public long UnitId { get; set; }

		[ProtoMember(3)]
		public int ServerMailIdCur { get; set; }

	}

//邮件服 -> 角色服：同一时刻的有序快照；角色服完成筛选、入邮箱及保存后，才同步角色进度。
	[Message(InnerOpcode.Mail2G_EnterMail)]
	[ProtoContract]
	public partial class Mail2G_EnterMail: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(3)]
		public int ServerMailIdMax { get; set; }

		[ProtoMember(4)]
		public List<ServerMailItem> ServerMailItems = new List<ServerMailItem>();

	}

//Mail  end####################################################
//TeamDungeon  begin####################################################
// 代码目录：Server/Hotfix/Danger/TeamDungeon
//地图服 -> 组队服：转发队长申请或取消。等待时长由服务端决定，副本已创建时拒绝申请或取消。
	[ResponseType(nameof(T2M_TeamDungeonApplyResponse))]
	[Message(InnerOpcode.M2T_TeamDungeonApplyRequest)]
	[ProtoContract]
	public partial class M2T_TeamDungeonApplyRequest: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

//地图服确认的当前队伍 Id，必须与组队服记录一致。
		[ProtoMember(1)]
		public long TeamId { get; set; }

//申请人。组队服再校验必须是队长。
		[ProtoMember(2)]
		public long UnitID { get; set; }

//1=发起申请，0=取消尚未创建的副本申请，其它值拒绝。
		[ProtoMember(3)]
		public int Apply { get; set; }

//地图服预检结果，正常转发时为 ERR_Success。
		[ProtoMember(4)]
		public int ErrorCode { get; set; }

//Apply=1 时指定副本场景 Id；取消时为 0，不校验此字段。
		[ProtoMember(5)]
		public int SceneId { get; set; }

	}

//组队服 -> 地图服：Error=0 表示申请或取消已受理，非 0 为拒绝原因。
	[Message(InnerOpcode.T2M_TeamDungeonApplyResponse)]
	[ProtoContract]
	public partial class T2M_TeamDungeonApplyResponse: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

//受理后的当前队伍，失败时不返回。
		[ProtoMember(1)]
		public TeamInfo TeamInfo { get; set; }

	}

//进本。副本在申请等待结束后已经创建，这里只返回实例，FubenInstanceId==0 则失败。
	[ResponseType(nameof(T2M_TeamDungeonEnterResponse))]
	[Message(InnerOpcode.M2T_TeamDungeonEnterRequest)]
	[ProtoContract]
	public partial class M2T_TeamDungeonEnterRequest: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long TeamId { get; set; }

		[ProtoMember(2)]
		public long UserID { get; set; }

	}

	[Message(InnerOpcode.T2M_TeamDungeonEnterResponse)]
	[ProtoContract]
	public partial class T2M_TeamDungeonEnterResponse: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

		[ProtoMember(1)]
		public int FubenId { get; set; }

		[ProtoMember(2)]
		public long FubenInstanceId { get; set; }

		[ProtoMember(3)]
		public int FubenType { get; set; }

		[ProtoMember(4)]
		public bool HasEntered { get; set; }

	}

//地图服 -> 组队服：转发放弃当前组队副本，组队服校验当前队长和目标实例，允许副本内外发起。
	[ResponseType(nameof(T2M_TeamDungeonAbandonResponse))]
	[Message(InnerOpcode.M2T_TeamDungeonAbandonRequest)]
	[ProtoContract]
	public partial class M2T_TeamDungeonAbandonRequest: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

//地图服确认的发起玩家 Id，组队服据此查队伍并校验队长权限。
		[ProtoMember(1)]
		public long UserId { get; set; }

//要放弃的当前副本实例 Id，必须大于 0 且与队伍当前实例一致。
		[ProtoMember(2)]
		public long FubenInstanceId { get; set; }

	}

//组队服 -> 地图服：Error=0 表示全员回城且实例已销毁，否则为权限、状态或传送失败错误。
	[Message(InnerOpcode.T2M_TeamDungeonAbandonResponse)]
	[ProtoContract]
	public partial class T2M_TeamDungeonAbandonResponse: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

//TeamDungeon  end####################################################
//TeamServer  begin####################################################
// 代码目录：Server/Hotfix/Danger/TeamServer
	[ResponseType(nameof(T2Chat_GetTeamInfoResponse))]
	[Message(InnerOpcode.Chat2T_GetTeamInfoRequest)]
	[ProtoContract]
	public partial class Chat2T_GetTeamInfoRequest: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long UserID { get; set; }

	}

	[Message(InnerOpcode.T2Chat_GetTeamInfoResponse)]
	[ProtoContract]
	public partial class T2Chat_GetTeamInfoResponse: Object, IActorResponse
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

//地图服 -> 归属网关 -> 当前队伍服：角色等级变更后刷新队伍成员快照并推送全队，无业务回包。
	[Message(InnerOpcode.M2T_RoleLevelUpdate)]
	[ProtoContract]
	public partial class M2T_RoleLevelUpdate: Object, IActorMessage
	{
		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public long UnitId { get; set; }

		[ProtoMember(2)]
		public int Level { get; set; }

	}

//TeamServer  end####################################################
//Team  begin####################################################
// 代码目录：Server/Hotfix/Danger/Team
	[Message(InnerOpcode.T2M_TeamUpdateRequest)]
	[ProtoContract]
	public partial class T2M_TeamUpdateRequest: Object, IActorLocationMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(2)]
		public long UnitId { get; set; }

		[ProtoMember(3)]
		public long TeamId { get; set; }

	}

//Team  end####################################################
//Friend  begin####################################################
// 代码目录：Server/Hotfix/Danger/Friend
// 发送好友申请成功后通知地图记任务 901。
	[Message(InnerOpcode.Friend2M_SendApply)]
	[ProtoContract]
	public partial class Friend2M_SendApply: Object, IActorLocationMessage
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

	}

//Friend  end####################################################
//Custom  begin####################################################
// 代码目录：Server/Hotfix/Custom
	[ResponseType(nameof(R2M_RechargeResponse))]
	[Message(InnerOpcode.M2R_RechargeRequest)]
	[ProtoContract]
	public partial class M2R_RechargeRequest: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long UnitId { get; set; }

		[ProtoMember(1)]
		public int RechargeNumber { get; set; }

		[ProtoMember(2)]
		public long PayType { get; set; }

		[ProtoMember(3)]
		public int Zone { get; set; }

		[ProtoMember(4)]
		public string payMessage { get; set; }

		[ProtoMember(5)]
		public string UnitName { get; set; }

		[ProtoMember(6)]
		public string Account { get; set; }

		[ProtoMember(7)]
		public string ClientIp { get; set; }

		[ProtoMember(8)]
		public int RechargeType { get; set; }

	}

	[Message(InnerOpcode.R2M_RechargeResponse)]
	[ProtoContract]
	public partial class R2M_RechargeResponse: Object, IActorResponse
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

//Custom  end####################################################
//ActivityServer  begin####################################################
// 代码目录：Server/Hotfix/Danger/ActivityServer；Server/Hotfix/Danger/ActivityServer/Handler
	[ResponseType(nameof(A2M_GlobalShopBuyResponse))]
	[Message(InnerOpcode.M2A_GlobalShopBuyRequest)]
	[ProtoContract]
	public partial class M2A_GlobalShopBuyRequest: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public int ShopId { get; set; }

		[ProtoMember(2)]
		public ShopGoodsItem ShopGoodsItem { get; set; }

	}

	[Message(InnerOpcode.A2M_GlobalShopBuyResponse)]
	[ProtoContract]
	public partial class A2M_GlobalShopBuyResponse: Object, IActorResponse
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(91)]
		public int Error { get; set; }

		[ProtoMember(92)]
		public string Message { get; set; }

	}

	[ResponseType(nameof(A2M_GoldShopListResponse))]
// Map 拉全服随机商店货架
	[Message(InnerOpcode.M2A_GoldShopListRequest)]
	[ProtoContract]
	public partial class M2A_GoldShopListRequest: Object, IActorRequest
	{
		[ProtoMember(90)]
		public int RpcId { get; set; }

		[ProtoMember(93)]
		public long ActorId { get; set; }

		[ProtoMember(1)]
		public int ShopId { get; set; }

	}

	[Message(InnerOpcode.A2M_GoldShopListResponse)]
	[ProtoContract]
	public partial class A2M_GoldShopListResponse: Object, IActorResponse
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

//ActivityServer  end####################################################
}
