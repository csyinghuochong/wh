using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace ET
{

    [ActorMessageHandler]
	public class M2M_UnitTransferRequestHandler : AMActorRpcHandler<Scene, M2M_UnitTransferRequest, M2M_UnitTransferResponse>
	{
		protected override async ETTask Run(Scene scene, M2M_UnitTransferRequest request, M2M_UnitTransferResponse response, Action reply)
		{
			bool replied = false;
            long unitId = request.UnitId;
            Unit unit = null;
            bool added = false;
            bool taken = false;
            bool committed = false;
			try
			{
				UnitComponent unitComponent = scene.GetComponent<UnitComponent>();
				if (unitComponent.Get(unitId) != null)
				{
					response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
					reply();
					replied = true;
					return;
				}
				if (Log.IsDebugEnabled)
				{
					Log.Debug($"LoginTest M2M_UnitTransfer:  {scene.DomainZone()}  {unitId} request.SceneType： {request.SceneType} request.Difficulty： {request.Difficulty}  request.ParamInfo：{request.ParamInfo}");
				}
                
                if (!UnitTransferHelper.TryTake(unitComponent, unitId, request.TransferId, out unit, out List<Entity> entities))
                {
                    response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
                    reply();
                    replied = true;
                    return;
                }
                taken = true;


                unitComponent.AddChild(unit);
                added = true;
				unitComponent.Add(unit);
                
                foreach (Entity entity in entities)
				{
                    unit.AddComponent(entity);
				}
				unit.AddComponent<MoveComponent>();
				unit.AddComponent<ObjectWait>();
				unit.AddComponent<SkillManagerComponent>();
				unit.AddComponent<BuffManagerComponent>();
				unit.AddComponent<AttackRecordComponent>();
				unit.AddComponent<UnitLifeComponent>();
				NumericComponent numericComponent = unit.GetComponent<NumericComponent>();
				numericComponent.Set(NumericType.BattleCamp, CampEnum.CampPlayer_1, false);

                unit.Type = UnitType.Player;
                unit.SceneType = request.SceneType;
				unit.ConfigId = unit.GetComponent<RoleInfoComponentServer>().RoleInfo.Occ;
                unit.CheckNumeric();
                unit.GetComponent<MountComponentServer>()?.RestoreWantRide();
                Function_Fight.UnitUpdateProperty_Base(unit, false, false, RoleAttributeChangeSource.Recalculate);

                long hpmax = numericComponent.GetAsLong(NumericType.HP_Max_10);
                numericComponent.Set(NumericType.HP_Current_8, hpmax, false);

                //添加消息类型, GateSession邮箱在收到消息的时候会立即转发给客户端，MessageDispatcher类型会再次对Actor消息进行分发到具体的Handler处理，默认的MailboxComponent类型是MessageDispatcher。
                //await unit.AddLocation();                     
                //注册消息机制的ID,可以通过消息ID让其他玩家对自己进行消息发送
                //客户端收到创建Unit之后会请求数据。 不用通知

                int aoiValue = 0;
                float bornRotation;
                switch (request.SceneType)
				{
					case (int)MapTypeEnum.PetDungeon:
					case (int)MapTypeEnum.PetTianTi:
						LDScene ldScene = LDSceneCategory.Instance.Get(request.ChapterId);

						scene.GetComponent<MapComponent>().NavMeshId = ldScene.GetNavMeshId();
						unit.AddComponent<PathfindingComponent, string>(ldScene.GetNavMeshId());
						Game.Scene.GetComponent<RecastPathComponent>().Update(ldScene.GetNavMeshId());
						//更新unit坐标
						unit.Position = ldScene.GetBornPos(out bornRotation);
						unit.Rotation = Quaternion.Euler(0, bornRotation, 0);

						aoiValue = 40 * 1000;

						break;
					case (int)MapTypeEnum.LocalDungeon:
						LDScene dungeonConfig = LDSceneCategory.Instance.Get(request.ChapterId);
						MapComponent localMapComponent = scene.GetComponent<MapComponent>();
						RecastPathComponent recastPathComponent = Game.Scene.GetComponent<RecastPathComponent>();
						unit.AddComponent<PathfindingComponent, string>(localMapComponent.NavMeshId);
						recastPathComponent.Update(localMapComponent.NavMeshId);

                        //更新unit坐标
                        int transferId = int.Parse(request.ParamInfo);
						if (transferId != 0)
						{
							LDScene_Teleport transferConfig = LDScene_TeleportCategory.Instance.Get(transferId);
							unit.Position = new Vector3(transferConfig.Target_Pos[0] , transferConfig.Target_Pos[1] , transferConfig.Target_Pos[2]);
                            unit.Rotation = Quaternion.Euler(0, (int)transferConfig.Target_Rotation, 0);
                        }
						else
						{
							unit.Position = dungeonConfig.GetBornPos(out bornRotation);
                            unit.Rotation = Quaternion.Euler(0, bornRotation, 0);
                        }

						aoiValue = (CommonHelper.IsInnerNet() ? 100 : 10) * 1000;

						break;
                    case MapTypeEnum.Happy:
                        unit.AddComponent<PathfindingComponent, string>(scene.GetComponent<MapComponent>().NavMeshId);
                        ldScene = LDSceneCategory.Instance.Get(request.ChapterId);
						int happcellIndex = unit.GetComponent<UnitInfoComponent>().UnitCellIndex;
                        unit.Rotation = Quaternion.identity;

                        aoiValue = 2 * 1000;

                        break;
                    case MapTypeEnum.Battle:
						//int todayCamp = numericComponent.GetAsInt(NumericType.Numeric_Error);
						//todayCamp = todayCamp > 0 ? todayCamp : int.Parse(request.ParamInfo);
						int todayCamp = int.Parse(request.ParamInfo);
						numericComponent.Set(NumericType.BattleCamp, todayCamp, false); //1 2
						//numericComponent.Set(NumericType.Numeric_Error, todayCamp); //1 2
						unit.AddComponent<PathfindingComponent, string>(scene.GetComponent<MapComponent>().NavMeshId);
						ldScene = LDSceneCategory.Instance.Get(request.ChapterId);
						int startIndex = todayCamp == 1 ? 0 : 3;
						unit.Position = ldScene.GetBornPos(out bornRotation);
						unit.Rotation = Quaternion.Euler(0, bornRotation, 0);

						aoiValue = 4 * 1000;

                        break;
					case MapTypeEnum.UnionRace:
						unit.AddComponent<PathfindingComponent, string>(scene.GetComponent<MapComponent>().NavMeshId);
						ldScene = LDSceneCategory.Instance.Get(request.ChapterId);
						unit.Position = ldScene.GetBornPos(out bornRotation);
						unit.Rotation = Quaternion.Euler(0, bornRotation, 0);

						aoiValue = 4 * 1000;

						break;
					case MapTypeEnum.Solo:
                        unit.AddComponent<PathfindingComponent, string>(scene.GetComponent<MapComponent>().NavMeshId);
                        ldScene = LDSceneCategory.Instance.Get(request.ChapterId);

					    List<Unit> units =  UnitHelper.GetUnitList(unit.DomainScene(), UnitType.Player );
						unit.Rotation = Quaternion.identity;
						if (units.Count == 1)
						{
							//第1个人
							unit.Position = ldScene.GetBornPos(out bornRotation);
                            unit.Rotation = Quaternion.Euler(0, bornRotation, 0);
						}

						if (units.Count == 2)
						{
							//第2个人
							unit.Position = new Vector3(10.07f, 0f, 0.27f);
						}

                        aoiValue = 6 * 1000;

                        break;
                    case MapTypeEnum.OneChallenge:
                        unit.AddComponent<PathfindingComponent, string>(scene.GetComponent<MapComponent>().NavMeshId);
                        ldScene = LDSceneCategory.Instance.Get(request.ChapterId);
                        unit.Position = ldScene.GetBornPos(out bornRotation);
                        unit.Rotation = Quaternion.Euler(0, bornRotation, 0);
						if (unit.GetParent<UnitComponent>().GetAll().Count != 1)
                        {
                            //第二个玩家坐标
                            unit.Position = RandomHelper.GetRandomPointInCircle(unit.Position, 2f);
                        }

                        aoiValue = 9 * 1000;

                        break;
                    case MapTypeEnum.Home:
					case MapTypeEnum.Union:
					case MapTypeEnum.TowerDungeon:
                    case MapTypeEnum.TeamDungeon:
                    case MapTypeEnum.TrialDungeon:
                        unit.AddComponent<PathfindingComponent, string>(scene.GetComponent<MapComponent>().NavMeshId);
						ldScene = LDSceneCategory.Instance.Get(request.ChapterId);
						unit.Position = ldScene.GetBornPos(out bornRotation);
                        unit.Rotation = Quaternion.Euler(0, bornRotation, 0);

						aoiValue = 9 * 1000;

                        break;

					case (int)MapTypeEnum.MainCityScene:
						ldScene = LDSceneCategory.Instance.Get(SceneConfigHelper.MainCityID());
						numericComponent = unit.GetComponent<NumericComponent>();

                        aoiValue = (CommonHelper.IsInnerNet() ? 400 : 10) * 1000;

                        // 登录入口参数为 1 时恢复主城下线位置；副本返回等普通回城使用 Scene 出生点。
                        if (request.ParamInfo == "1")
                        {
                            unit.Position = unit.GetComponent<RoleInfoComponentServer>().MainCityLogoutPosition.Value;
                        }
                        else
                        {
                            unit.Position = ldScene.GetBornPos(out bornRotation);
                            unit.Rotation = Quaternion.Euler(0, bornRotation, 0);
                        }

                        // 真人新角色首次进城使用新手点；机器人使用主城普通出生点，避免停在远处的新手区。
                        if (unit.GetComponent<RoleInfoComponentServer>().PendingBeginnerPoint && !unit.IsRobot())
                        {
                            string value = LDGlobalValueCategory.Instance.GetByKey(GlobalValueKey.Global_Beginner_Point).Value;
                            string[] parts = value.Split('~');
                            if (parts.Length != 4)
                            {
                                throw new Exception($"GlobalValue {GlobalValueKey.Global_Beginner_Point} 应配置 X~Y~Z~朝向，当前值：{value}");
                            }

                            float[] point = new float[4];
                            for (int i = 0; i < point.Length; i++)
                            {
                                if (!float.TryParse(parts[i], NumberStyles.Float, CultureInfo.InvariantCulture, out point[i])
                                    || float.IsNaN(point[i]) || float.IsInfinity(point[i]))
                                {
                                    throw new Exception($"GlobalValue {GlobalValueKey.Global_Beginner_Point} 参数无效，当前值：{value}");
                                }
                            }

                            unit.Position = new Vector3(point[0], point[1], point[2]);
                            unit.Rotation = Quaternion.Euler(0, point[3], 0);
                        }

						unit.AddComponent<PathfindingComponent, string>(scene.GetComponent<MapComponent>().NavMeshId);
						unit.OnReturn();

                        break;

                    default:
                        unitComponent.Remove(unitId);
                        added = false;
                        response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Invalid_Data);
                        reply();
                        replied = true;
                        return;
				}

                if (request.SceneType == MapTypeEnum.TeamDungeon)
                {
                    TeamDungeonComponent dungeon = scene.GetComponent<TeamDungeonComponent>();
                    int enterError = dungeon.CheckEnter(unitId);
                    if (enterError != ErrorCode.ERR_Success)
                    {
                        unitComponent.Remove(unitId);
                        added = false;
                        response.Error = enterError;
                        reply();
                        replied = true;
                        return;
                    }
                    dungeon.RegisterPlayer(unitId);
                }
                // 先构建客户端角色数据，初始化失败时仍可完整回退。
                M2C_CreateMyUnit createMyUnit = new M2C_CreateMyUnit
                {
                    Unit = UnitHelper.CreateUnitInfo(unit), SceneType = request.SceneType,
                };
                // 以传送批次作为锁凭证。过期请求提交失败，不得覆盖后续传送。
                committed = await UnitTransferHelper.Commit(unitId, request.TransferId, unit.InstanceId);
                if (!committed)
                {
                    unitComponent.Remove(unitId);
                    added = false;
                    response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
                    reply();
                    replied = true;
                    return;
                }

                response.NewInstanceId = unit.InstanceId;
                // 提交成功才执行切图清除的消失技能，避免失败目标提前结算、源角色回滚后再次结算。
                unit.GetComponent<BuffManagerComponent>().RestoreBuffs();
                createMyUnit.Unit = UnitHelper.CreateUnitInfo(unit);
                // 传送提交成功才消费新手标记和下线位置；失败回退、重试继续沿用。
                if (request.SceneType == MapTypeEnum.MainCityScene)
                {
                    RoleInfoComponentServer roleInfo = unit.GetComponent<RoleInfoComponentServer>();
                    if (roleInfo.PendingBeginnerPoint || roleInfo.MainCityLogoutPosition.HasValue)
                    {
                        roleInfo.PendingBeginnerPoint = false;
                        roleInfo.MainCityLogoutPosition = null;
                        unit.GetComponent<DBSaveComponent>().UpdateCacheDB();
                    }
                }
                unit.AddComponent<MailBoxComponent>();
                // 提交期间光墙可能变化，在真正发送角色数据前生成当前实例快照。
                if (request.SceneType == MapTypeEnum.TeamDungeon)
                {
                    createMyUnit.TeamDungeonMechanisms = scene.GetComponent<TeamDungeonComponent>().CreateMechanismSnapshot();
                }
                MessageHelper.SendToClient(unit, createMyUnit);
                unit.AddComponent<AOIEntity, int, Vector3>(aoiValue, unit.Position);
                if (unit.IsRobot() && Log.IsDebugEnabled)
                {
                    Log.Debug($"机器人入场：Zone={scene.DomainZone()} UnitId={unit.Id} Name={unit.GetComponent<RoleInfoComponentServer>().RoleInfo.Name} Scene={scene.Name} SceneType={request.SceneType} Position={unit.Position}");
                }
                AfterEnter(scene, unit, request);
                //unit.GetComponent<DBSaveComponent>().Check_2();
                unit.GetComponent<DBSaveComponent>().Activeted();

                unit.GetComponent<SkillPassiveComponent>().Reset();
                unit.GetComponent<SkillPassiveComponent>().Activeted();
                //Function_Fight.UnitUpdateProperty_Base(unit, false, true);
                if (request.SceneType == MapTypeEnum.TeamDungeon)
                {
                    TeamDungeonComponent teamDungeon = scene.GetComponent<TeamDungeonComponent>();

                    RoleDailyDataComponentServer dailyData = unit.GetComponent<RoleDailyDataComponentServer>();
                    if (!teamDungeon.EnterPlayers.Contains(unit.Id))
                    {
                        // 实际到达后才扣次数；目标实例保留进入记录，跨天重进也不重复扣次。
                        dailyData.AddSceneEnterTimes(request.ChapterId);
                        teamDungeon.EnterPlayers.Add(unit.Id);
                    }
                    unit.GetComponent<RoleContextComponent>().SetLastTeamDungeonInstanceId(scene.InstanceId);
                }

				reply();
				replied = true;
                await ETTask.CompletedTask;
            }
			catch (Exception ex)
			{
				Log.Error($"M2M_UnitTransfer Exception unitId={unitId} {ex}");
                if (added && !committed)
                {
                    scene.GetComponent<UnitComponent>().Remove(unitId);
                }
				if (!replied)
				{
					response.Error = committed ? ErrorCode.ERR_Success : LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
					reply();
				}
			}
            finally
            {
                UnitComponent unitComponent = scene.GetComponent<UnitComponent>();
                if (taken && unitComponent.UnitComponents.TryGetValue(unitId, out UnitTransferBuffer buffer)
                    && buffer.TransferId == request.TransferId)
                {
                    unitComponent.UnitComponents.Remove(unitId);
                }
            }
		}

        private static void AfterEnter(Scene scene, Unit unit, M2M_UnitTransferRequest request)
        {
            switch (request.SceneType)
            {
                case MapTypeEnum.Battle:
                    BattleDungeonComponent battle = scene.GetComponent<BattleDungeonComponent>();
                    battle.RegisterPlayer(unit);
                    // 角色和 AOI 已发送，再向本人补齐不受 AOI 限制的全部旗点状态。
                    battle.SendBattleInfo(unit);
                    break;
                case MapTypeEnum.PetDungeon:
                    return;
                case MapTypeEnum.PetTianTi:
                    scene.GetComponent<PetTianTiComponent>().MainUnit = unit;
                    scene.GetComponent<PetTianTiComponent>().GeneratePetFuben().Coroutine();
                    return;
                case MapTypeEnum.Happy:
                    scene.GetComponent<HappyDungeonComponent>().NoticeRefreshTime(unit);
                    return;
                case MapTypeEnum.LocalDungeon:
                    scene.GetComponent<LocalDungeonComponent>().MainUnit = unit;
                    SceneCreatureHelp.CreateSceneRole(scene, request.ChapterId);
                    SceneCreatureHelp.CreateSceneTeleport(scene, request.ChapterId);
                    break;
                case MapTypeEnum.TowerDungeon:
                    Game.Scene.GetComponent<RecastPathComponent>().Update(scene.GetComponent<MapComponent>().NavMeshId);
                    scene.GetComponent<TowerComponent>().MainUnit = unit;
                    break;
                case MapTypeEnum.TrialDungeon:
                    Game.Scene.GetComponent<RecastPathComponent>().Update(scene.GetComponent<MapComponent>().NavMeshId);
                    scene.GetComponent<TrialDungeonComponent>().GenerateFuben(int.Parse(request.ParamInfo));
                    break;
                case MapTypeEnum.MainCityScene:
                    scene.GetComponent<UnitComponent>().AddPlayer(unit);
                    TransferHelper.RemoveStall(unit);
                    break;
            }
            TransferHelper.AfterTransfer(unit);
        }
	}
}
