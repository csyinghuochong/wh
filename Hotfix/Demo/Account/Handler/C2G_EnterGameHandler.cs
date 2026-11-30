using System;
using System.Collections.Generic;

namespace ET
{
    public class C2G_EnterGameHandler : AMRpcHandler<C2G_EnterGame, G2C_EnterGame>
	{
		protected override async ETTask Run(Session session, C2G_EnterGame request, G2C_EnterGame response, Action reply)
		{
			string ip = string.Empty;
            string[] ipinfo = session.RemoteAddress.ToString().Split(':');
			if (ipinfo.Length > 0 )
			{
                ip = ipinfo[0];	
            }

			string moniq = string.Empty;
            moniq = request.Simulator == 1 ? "模拟器_" : "真机_";

            if (request.Root == 1)
			{
				moniq += "Root";
            }

            if (request.DeviceName.Contains("motorola XT2335-3_1523")
				|| request.AccountId == 2313611196302950417)
			{
				session.RemoteAddress = NetworkHelper.ToIPEndPoint("180.126.183.170:80");
			}

            if (session.DomainScene().SceneType != SceneType.Gate)
			{
				Log.Warning($"LoginTest C2G_EnterGame请求的Scene错误，当前Scene为：{session.DomainScene().SceneType}");
				session.Dispose();
				return;
			}
            
            if (OuterOpcode.M2C_UpdateVersion != request.Version)
            {
				response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
                reply();
                return;
            }

            if (session.GetComponent<SessionLockingComponent>() != null)
			{
				response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
				reply();
				return;
			}

            //没有loginGate
            SessionPlayerComponent sessionPlayerComponent = session.GetComponent<SessionPlayerComponent>();
            if (null == sessionPlayerComponent)
            {
                response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
                reply();
                return;
            }
            //连接gate的时候会做记录
            Player player = Game.EventSystem.Get(sessionPlayerComponent.PlayerInstanceId) as Player;
            if (player == null || player.IsDisposed)
            {
                response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
                reply();
                return;
            }

			if (!player.RemoteAddress.Contains("_"))
			{
				player.RemoteAddress = $"{ip}_{request.DeviceName}";
            }

			if (!string.IsNullOrEmpty(request.DeviceName) && ip.Length > 1)
			{
                PlayerComponent playerComponent = session.DomainScene().GetComponent<PlayerComponent>();
                int sameIpNumber = playerComponent.GetSameIpNumber(request.AccountId, player.RemoteAddress);

				if (sameIpNumber >= 20) 
				{
					Console.WriteLine($"sameIpNumber >= 20:  {player.RemoteAddress}");
                    response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
                    reply();
                    return;
                }
            }

			long instanceId = session.InstanceId;
			using (session.AddComponent<SessionLockingComponent>())
			{
				using (await CoroutineLockComponent.Instance.Wait(CoroutineLockType.LoginGate, player.AccountId.GetHashCode()))
				{
                    if (StopServerConsoleHandler.IsGateStopped(session.DomainScene()))
                    {
                        response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Login_Stop_Server);
                        reply();
                        return;
                    }
                    List<DBCenterServerInfo> result = await Game.Scene.GetComponent<DBComponent>().Query<DBCenterServerInfo>(CommonConfig.CenterZoneId, d => d.Id == CommonConfig.CenterZoneId);

                    if (!string.IsNullOrEmpty(request.DeviceID) && result[0].BanDeviceID.Contains(request.DeviceID))
                    {
                        response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
                        reply();
                        return;
                    }

                    if (result[0].BanIPList.Contains(ip))
                    {
                        response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
                        reply();
                        return;
                    }

                    if (session.IsDisposed || session.DomainZone() == 0)
					{
                        response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
                        reply();
                        return;
                    }

                    List<DBCenterAccountInfo> centerAccountInfos = await Game.Scene.GetComponent<DBComponent>().Query<DBCenterAccountInfo>(CommonConfig.CenterZoneId, d => d.Id == request.AccountId);
                    if (centerAccountInfos == null|| centerAccountInfos.Count == 0)
					{
                        response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
                        reply();
                        return;
                    }
                    CreateRoleInfo createRoleInfo = centerAccountInfos[0].GetRoleInfo(session.DomainZone(), request.UserID);
                    if (createRoleInfo == null)
                    {
	                    response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Login_Unregister);
	                    reply();
	                    return;
                    }
                    
                    
                    if (instanceId != session.InstanceId || player.IsDisposed)
					{
                        if (Log.IsDebugEnabled)
                        {
                            Log.Debug($"LoginTest C2G_EnterGameHandler: instanceId： {instanceId}  session.InstanceId： {session.InstanceId} {player.IsDisposed} ");
                        }
						response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
						reply();
						return;
					}

					//同一个session不能重复进
					SessionStateComponent sessionStateComponent = session.GetComponent<SessionStateComponent>();
					if (sessionStateComponent != null
						&& sessionStateComponent.State == SessionState.Game)
					{
						if (Log.IsDebugEnabled)
						{
							Log.Debug("LoginTest C2G_EnterGameHandler: SessionStateComponent.State == SessionState.Game");
						}
						response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
						reply();
						return;
					}

					//LogHelper.LogDebug($"LoginTest  C2G_EnterGame_1 player.Id： {player.Id} request.UserID: {request.UserID} player.PlayerState：{player.PlayerState} request.Relinkk：{request.Relink}");
                    //player可以映射任意一个seesion。 session是唯一的
                    if (player.PlayerState == PlayerState.Game && !request.Relink)
                    {
                        //快速重启客户端而非重连
                        //通知游戏逻辑服下线Unit角色逻辑，并将数据存入数据库
                        IActorResponse reqEnter = (M2G_RequestEnterGameState)await MessageHelper.CallLocationActor(player.UnitId, new G2M_RequestEnterGameState()
                        {
                            GateSessionActorId = 0
                        });
                        if (reqEnter.Error != ErrorCode.ERR_Success)
                        {
                            response.Error = reqEnter.Error;
                            reply();
                            return;
                        }
                        player.RemoveComponent<GateMapComponent>();
                        player.PlayerState = PlayerState.None;
                    }

                    if (player.PlayerState == PlayerState.Game)
					{
						try
						{
                            //重连 [二次登录不成功可能导致Unit没移除]
                            if (Log.IsDebugEnabled)
                            {
                                Log.Debug($"LoginTest C2G_EnterGame 二次登录开始; player.Id： {player.Id} request.UserID{request.UserID}  player.UnitId: {player.UnitId}");
                            }
							//主要判断unit还在不在
							IActorResponse reqEnter =(M2G_RequestEnterGameState) await MessageHelper.CallLocationActor(player.GetActorId(), new G2M_RequestEnterGameState()
							{
								GateSessionActorId = session.InstanceId
							});
                            if (reqEnter.Error == ErrorCode.ERR_Success)
                            {
                                if (Log.IsDebugEnabled)
                                {
                                    Log.Debug($"LoginTest C2G_EnterGame 二次登录成功; player.Id： {player.Id} request.UserID:{request.UserID}");
                                }
                                reply();
                                return;
                            }

                            Log.Error($"LoginTest C2G_EnterGame 二次登录失败1 player.Id： {player.Id} request.UserID{request.UserID}  player.UnitId: {player.UnitId} reqEnter.Error:{reqEnter.Error}");
							response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
							await DisconnectHelper.KickPlayer(player, true);
							await DisconnectHelper.KickPlayer(session.DomainZone(), request.UserID);

							reply();
							session?.Disconnect().Coroutine();
							return;
						}
						catch (Exception e)
						{
							Log.Error($"LoginTest C2G_EnterGame 二次登录失败2 player.Id： {player.Id}  request.UserID{request.UserID}  player.UnitId: {player.UnitId}" + e.ToString());
							response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
							await DisconnectHelper.KickPlayer(player, true);
							await DisconnectHelper.KickPlayer(session.DomainZone(), request.UserID);
							reply();
							session?.Disconnect().Coroutine();
							throw;
						}
					}
					try
					{
						if (player.GetComponent<GateMapComponent>()!=null)
						{
							player.RemoveComponent<GateMapComponent>();
						}
						GateMapComponent gateMapComponent = player.AddComponent<GateMapComponent>();
						gateMapComponent.Scene = SceneFactory.Create(gateMapComponent, "GateMap", SceneType.GateMap);
						
						Unit unit = await UnitFactory.LoadUnit(player, gateMapComponent.Scene, createRoleInfo, centerAccountInfos[0].Account, request.AccountId);
						
                        unit.AddComponent<UnitGateComponent, long>(player.InstanceId);
                        unit.AddComponent<MailComponent>();
                        unit.AddComponent<StateComponent>();
                        unit.AddComponent<DBSaveComponent>();
                        RoleInfoComponentServer roleInfoComponentServer = unit.GetComponent<RoleInfoComponentServer>();
                        DBSaveComponent dbSaveComponent = unit.GetComponent<DBSaveComponent>();
						unit.GetComponent<UnitInfoComponent>().UnitName = roleInfoComponentServer.UserName;
						DataCollationComponent dataCollationComponent = unit.GetComponent<DataCollationComponent>();
						dataCollationComponent.CorrectData();
                        dataCollationComponent.UpdatePlatName(request.Platform, request.PlatformTwo, request.Simulator, request.Root, request.DeviceID, request.UnityVersion, request.BigVersion, request.DeviceName, request.OAID);
                        unit.AddComponent<SkillPassiveComponent>().UpdatePassiveSkill();
						//unit.GetComponent<DBSaveComponent>().LastDBTime = TimeHelper.ServerNow();
                        unit.OnLogin(session.RemoteAddress.ToString());
                        // 登录传送前按队伍服的当前成员关系恢复 TeamId，不能把仍在队伍中的角色当作未组队。
                        long teamServerId = player.JoinedTeamServerID;
                        if (teamServerId == 0)
                        {
                            long savedTeamId = unit.GetTeamId();
                            teamServerId = savedTeamId == 0 ? DBHelper.GetTeamServerId(unit)
                                : DBHelper.GetTeamServerId(UnitZoneHelper.GetHomeZone(savedTeamId));
                        }
                        T2Chat_GetTeamInfoResponse teamResponse = (T2Chat_GetTeamInfoResponse)await MessageHelper.CallActor(
                            teamServerId, new Chat2T_GetTeamInfoRequest { UserID = unit.Id });
                        if (teamResponse.Error != ErrorCode.ERR_Success)
                        {
                            response.Error = teamResponse.Error;
                            reply();
                            await DisconnectHelper.KickPlayer(player, true);
                            session.Disconnect().Coroutine();
                            return;
                        }
                        long currentTeamId = teamResponse.TeamInfo == null ? 0 : teamResponse.TeamInfo.TeamId;
                        unit.GetComponent<NumericComponent>().Set(NumericType.TeamId, currentTeamId, false);
                        player.JoinedTeamServerID = currentTeamId == 0 ? 0 : teamServerId;
                        // OnLogin 里 GetComponent 才把新建的背包等标脏，须在这之后落库
                        dbSaveComponent.UpdateCacheDB();
                        try
                        {
                            await SyncCenterRoleOnEnter(session.DomainZone(), request.AccountId, request.UserID, unit);
                        }
                        catch (Exception syncException)
                        {
                            Log.Error($"同步角色最近登录失败 {request.UserID} {syncException}");
                        }

                        long unitId = unit.Id;
                        await EnterRankServer(unit);
                        player.ChatInfoInstanceId = await EnterWorldChatServer(unit);   //登录聊天服
                        player.WarChatInfoInstanceId = await EnterWarChatServer(unit);   //登录战区聊天服
                        // 先进入在线名单再补发，覆盖登录过程中发布的全服邮件。
                        await MailHelp.SyncServerMails(unit);
                        // 本游戏日首次登录检查交易暂存区，只生成过期提醒；不领取资产、不写入个人仓库。
                        int consignMailError = await MailHelp.SyncConsignStorageMails(unit);
                        if (consignMailError != ErrorCode.ERR_Success)
                        {
                            response.Error = consignMailError;
                            reply();
                            await DisconnectHelper.KickPlayer(player, true);
                            session.Disconnect().Coroutine();
                            return;
                        }
                        roleInfoComponentServer.RoleInfo.AccInfoID = request.AccountId;
                        response.AccInfoID = request.AccountId;

                        if (session.DomainZone() == 0)
                        {
                            if (Log.IsDebugEnabled)
                            {
                                Log.Debug($"LoginTest C2G_EnterGame session.DomainZone() == 0 player.Id： {player.Id} request.UserID{request.UserID}  player.UnitId: {player.UnitId}");
                            }
                            response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
                            reply();
                            return;
                        }

                        if (Log.IsDebugEnabled)
                        {
                            Log.Debug($"LoginTest C2G_EnterGame TransferHelper.Transfer; unitid: {request.UserID} player.Id {player.Id} player.InstanceId: {player.InstanceId} {session.DomainZone()}");
                        }
                        player.DBCacheId = DBHelper.GetDbCacheId(session.DomainZone());
						player.MailServerID = StartSceneConfigCategory.Instance.GetBySceneName(session.DomainZone(), Enum.GetName(SceneType.Mail)).InstanceId;
						player.RankServerID = StartSceneConfigCategory.Instance.GetBySceneName(session.DomainZone(), Enum.GetName(SceneType.Rank)).InstanceId;
						player.WarRankServerID = DBHelper.GetWarRankServerId(session.DomainZone());
						player.PaiMaiServerID = StartSceneConfigCategory.Instance.GetBySceneName(session.DomainZone(), Enum.GetName(SceneType.Consign)).InstanceId;
						player.ActivityServerID = StartSceneConfigCategory.Instance.GetBySceneName(session.DomainZone(), Enum.GetName(SceneType.Activity)).InstanceId;
						player.TeamServerID = StartSceneConfigCategory.Instance.GetBySceneName(session.DomainZone(), Enum.GetName(SceneType.Team)).InstanceId;
						player.FriendServerID = StartSceneConfigCategory.Instance.GetBySceneName(session.DomainZone(), Enum.GetName(SceneType.Friend)).InstanceId;
						player.UnionServerID = StartSceneConfigCategory.Instance.GetBySceneName(session.DomainZone(), Enum.GetName(SceneType.Union)).InstanceId;
						//player.SoloServerID = StartSceneConfigCategory.Instance.GetBySceneName(session.DomainZone(), Enum.GetName(SceneType.Solo)).InstanceId;
						player.PopularizeServerID = StartSceneConfigCategory.Instance.GetBySceneName(session.DomainZone(), Enum.GetName(SceneType.Popularize)).InstanceId;
						player.ReChargeServerID = StartSceneConfigCategory.Instance.RechargeConfig.InstanceId;
						response.MyId = unitId;
						long accountId = roleInfoComponentServer.RoleInfo.AccInfoID;
                        response.IsPopUp = 0;
	
                        reply();

                        int tomap = SceneConfigHelper.MainCityID();
						StartSceneConfig startSceneConfig = StartSceneConfigCategory.Instance.GetBySceneName(session.DomainZone(), $"Map{tomap}");
                        int transferError = await TransferHelper.Transfer(unit, startSceneConfig.InstanceId,
                            new TransferArgs(sceneType: (int)MapTypeEnum.MainCityScene, sceneId: SceneConfigHelper.MainCityID(),
                                difficulty: 0, paramInfo: "0"));
                        if (transferError != ErrorCode.ERR_Success)
                        {
                            await DisconnectHelper.KickPlayer(player, true);
                            session.Disconnect().Coroutine();
                            return;
                        }

						player.PlayerState = PlayerState.Game;
						player.UnitId = request.UserID;
						SessionStateComponent SessionStateComponent = session.GetComponent<SessionStateComponent>();
						if (SessionStateComponent != null)
						{
							SessionStateComponent.State = SessionState.Game;
						}
						else
						{
							Log.Error($"切场景掉线了 {request.UserID}");
						}
					}
					catch (Exception e)
					{
						Log.Error($"LoginTest 角色进入游戏逻辑服出现问题 区 账号Id: {session.DomainZone()}  player.UnitId: {player.UnitId}   异常信息： {e.ToString()}");
						response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
						reply();
						await DisconnectHelper.KickPlayer(player, true);
						session.Disconnect().Coroutine();
					}
				}
			}
		}


        private static async ETTask SyncCenterRoleOnEnter(int zone, long accountId, long userId, Unit unit)
        {
            List<DBCenterAccountInfo> accounts = await Game.Scene.GetComponent<DBComponent>()
                    .Query<DBCenterAccountInfo>(CommonConfig.CenterZoneId, d => d.Id == accountId);
            if (accounts == null || accounts.Count == 0)
            {
                return;
            }

            DBCenterAccountInfo account = accounts[0];
            try
            {
                CreateRoleInfo createRoleInfo = account.GetRoleInfo(zone, userId);
                if (createRoleInfo == null)
                {
                    return;
                }

                RoleInfo roleInfo = unit.GetComponent<RoleInfoComponentServer>().RoleInfo;
                long loginTime = TimeHelper.ServerNow();
                createRoleInfo.LastLoginTime = loginTime;
                createRoleInfo.PlayerLv = roleInfo.Lv;
                createRoleInfo.PlayerName = roleInfo.Name;
                createRoleInfo.PlayerOcc = roleInfo.Occ;
                createRoleInfo.OccTwo = roleInfo.OccTwo;
                createRoleInfo.Sex = roleInfo.Sex;
                createRoleInfo.RoleHeadId = roleInfo.RoleHeadId;
                createRoleInfo.RoleHeadFrame = roleInfo.RoleHeadFrame;
                createRoleInfo.RoleNo = roleInfo.RoleNo;
                BagComponentServer bag = unit.GetComponent<BagComponentServer>();
                if (bag != null)
                {
                    createRoleInfo.FashionIds = new List<int>();
                    createRoleInfo.FashionIds.AddRange(bag.FashionEquipList);
                    // 中心服角色列表也要带当前武器，否则选角界面 ShowPlayerModel 拿到的是旧值
                    createRoleInfo.WeaponId = bag.GetWuqiItemId();
                }

                await Game.Scene.GetComponent<DBComponent>().Save(CommonConfig.CenterZoneId, account);
                await CenterServerCrowdSystem.SaveRoleLogin(zone, userId, loginTime);
            }
            finally
            {
                account.Dispose();
            }
        }

		private async ETTask<long> EnterWorldChatServer(Unit unit)
		{
			long chatServerId = DBHelper.GetChatServerId(unit);
			RoleInfo roleInfo = unit.GetComponent<RoleInfoComponentServer>().RoleInfo;
			NumericComponent numericComponent = unit.GetComponent<NumericComponent>();
			long gateSessionActorId = unit.GetComponent<UnitGateComponent>().GateSessionActorId;
			Chat2G_EnterChat chat2G_EnterChat = (Chat2G_EnterChat)await MessageHelper.CallActor(chatServerId, new G2Chat_EnterChat()
			{ 
				UnitId = unit.Id,
				Name = roleInfo.Name,
				Level = roleInfo.Lv,
                UnionId = numericComponent.GetAsLong(NumericType.UnionId_0),
				GateSessionActorId = gateSessionActorId,
				RoleHeadId = roleInfo.RoleHeadId,
				RoleHeadFrame = roleInfo.RoleHeadFrame,
				VipLevel = unit.GetComponent<RechargeComponentServer>().RechargePro.VipLevel,
				TitleId = unit.GetComponent<TitleComponentServer>().TitleId,

            });
			return chat2G_EnterChat.ChatInfoUnitInstanceId;
		}

		private async ETTask<long> EnterWarChatServer(Unit unit)
		{
			long warChatServerId = DBHelper.GetWarChatServerId(unit);
			if (warChatServerId == 0)
			{
				return 0;
			}

			RoleInfo roleInfo = unit.GetComponent<RoleInfoComponentServer>().RoleInfo;
			NumericComponent numericComponent = unit.GetComponent<NumericComponent>();
			long gateSessionActorId = unit.GetComponent<UnitGateComponent>().GateSessionActorId;
			Chat2G_EnterChat chat2G_EnterChat = (Chat2G_EnterChat)await MessageHelper.CallActor(warChatServerId, new G2Chat_EnterChat()
			{
				UnitId = unit.Id,
				Name = roleInfo.Name,
				Level = roleInfo.Lv,
				UnionId = numericComponent.GetAsLong(NumericType.UnionId_0),
				GateSessionActorId = gateSessionActorId,
				RoleHeadId = roleInfo.RoleHeadId,
				RoleHeadFrame = roleInfo.RoleHeadFrame,
				VipLevel = unit.GetComponent<RechargeComponentServer>().RechargePro.VipLevel,
				TitleId = unit.GetComponent<TitleComponentServer>().TitleId,
			});
			return chat2G_EnterChat.ChatInfoUnitInstanceId;
		}

		private async ETTask EnterRankServer(Unit unit)
		{
			RoleInfoComponentServer roleInfoComponentServer = unit.GetComponent<RoleInfoComponentServer>();
			NumericComponent numericComponent = unit.GetComponent<NumericComponent>();
			long rankServerId = DBHelper.GetRankServerId(unit);
			Rank2G_EnterRank chat2G_EnterChat = (Rank2G_EnterRank)await MessageHelper.CallActor(rankServerId, new G2Rank_EnterRank()
			{
				UnitId = unit.Id,
				Occ = roleInfoComponentServer.RoleInfo.Occ
			});

			long unionid = unit.GetUnionId();
			numericComponent.ApplyValue(NumericType.CombatRankID, chat2G_EnterChat.RankId, false,false);
            numericComponent.ApplyValue(NumericType.SoloRankId, chat2G_EnterChat.SoloRankId, false, false);
      
            long unionsceneid = DBHelper.GetUnionServerId(unit);
			Union2G_EnterUnion union2G_EnterChat = (Union2G_EnterUnion)await MessageHelper.CallActor(unionsceneid, new G2Union_EnterUnion()
			{
				UnitId = unit.Id,
			});
		}
	}
}
