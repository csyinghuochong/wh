using System;
using System.Net;

namespace ET
{
    public static class SceneFactory
    {
        public static Scene Create(Entity parent, string name, SceneType sceneType)
        {
            long instanceId = IdGenerater.Instance.GenerateInstanceId();
            return Create(parent, instanceId, instanceId, parent.DomainZone(), name, sceneType);
        }

        public static Scene Create(Entity parent, long id, long instanceId, int zone, string name, SceneType sceneType, StartSceneConfig startSceneConfig = null)
        {
            var startZoneConfig = StartZoneConfigCategory.Instance.Get(zone);
            Game.Scene.GetComponent<DBComponent>().InitDatabase(startZoneConfig);

            Scene scene = EntitySceneFactory.CreateScene(id, instanceId, zone, sceneType, name, parent);
            scene.AddComponent<MailBoxComponent, MailboxType>(MailboxType.UnOrderMessageDispatcher);
            switch (scene.SceneType)
            {
                case SceneType.LoginCenter:
                    scene.AddComponent<LoginInfoRecordComponent>();
                    // 登录记录用于内部通信；非 Beta 不启动旧公众号 HTTP 及该场景的外网监听。
                    if (ServerEnvironmentHelper.GetVersionMode() != VersionMode.Beta)
                    {
                        break;
                    }

                    scene.AddComponent<WeChatOACodeComponent>();
                    int tapport = ServerEnvironmentHelper.IsInnerNet() ? CommonConfig.TapHttpIneer : CommonConfig.TapHttpOuter;
                    scene.AddComponent<HttpComponent, string>($"http://*:{tapport}/");
                    AddOuterNet(scene, startSceneConfig);
                    break;
                case SceneType.Realm:
                    AddOuterNet(scene, startSceneConfig);
                    scene.AddComponent<PlayerInfoListComponent>();
                    scene.AddComponent<CenterServerComponent>();
                    scene.AddComponent<AccountSessionsComponent>();
                    scene.AddComponent<TokenComponent>();
                    scene.AddComponent<ObjectWait>();
                    break;
                case SceneType.Queue:
                    AddOuterNet(scene, startSceneConfig);
                    scene.AddComponent<QueueSessionsComponent>();
                    break;
                case SceneType.Gate:
                    AddOuterNet(scene, startSceneConfig);
                    scene.AddComponent<PlayerComponent>();
                    scene.AddComponent<GateSessionKeyComponent>();
                    break;
                case SceneType.GateMap:
                    scene.AddComponent<UnitComponent>();
                    break;
                case SceneType.Location:
                    scene.AddComponent<LocationComponent>();
                    break;
                case SceneType.DBCache:
                    scene.AddComponent<DBCacheComponent>();
                    break;
                case SceneType.Chat:
                    scene.AddComponent<ChatSceneComponent>();
                    break;
                case SceneType.WZChat:
                    scene.AddComponent<WZChatSceneComponent>();
                    break;
                case SceneType.Mail:
                    scene.AddComponent<MailSceneComponent>();
                    break;
                case SceneType.Activity:
                    scene.AddComponent<ActivitySceneComponent>();
                    break;
                case SceneType.Rank:
                    scene.AddComponent<RankSceneComponent>();
                    break;
                case SceneType.WZRank:
                    scene.AddComponent<WZRankSceneComponent>();
                    break;
                case SceneType.Consign:
                    scene.AddComponent<ConsignSceneComponent>();
                    break;
                case SceneType.Team:
                    scene.AddComponent<TeamSceneComponent>();
                    break;
                case SceneType.Friend:
                    scene.AddComponent<FriendSceneComponent>();
                    break;
                case SceneType.FubenCenter:
                    scene.AddComponent<FubenCenterComponent>();
                    break;
                case SceneType.Union:
                    scene.AddComponent<UnionSceneComponent>();
                    break;
                case SceneType.ReCharge:
                    // 非 Beta 环境不初始化支付组件，避免占用支付回调端口。
                    if (ServerEnvironmentHelper.GetVersionMode() != VersionMode.Beta)
                    {
                        break;
                    }

                    scene.AddComponent<RechargeSceneComponent>();
                    scene.AddComponent<ReChargeWXComponent>();
                    scene.AddComponent<ReChargeQDComponent>();
                    scene.AddComponent<ReChargeAliComponent>();
                    scene.AddComponent<ReChargeIOSComponent>();
                    scene.AddComponent<ReChargeTikTokComponent>();
                    scene.AddComponent<ReChargeGoogleComponent>();
                    break;
                case SceneType.Home:
                    scene.AddComponent<HomeSceneComponent>();
                    break;
                case SceneType.Map:             //野外地图
                    scene.AddComponent<MapComponent>();
                    scene.AddComponent<UnitComponent>();
                    scene.AddComponent<AOIManagerComponent>();
                    scene.AddComponent<NpcComponent>();
                    //scene.AddComponent<RecastPathComponent>();
                    break;
                case SceneType.FubenWork:
                    scene.AddComponent<HappySceneComponent>();
                    scene.AddComponent<SoloSceneComponent>();
                    break;
                case SceneType.Popularize:

                    break;
                default:
                    break;  
            }
            return scene;
        }

        /// <summary>
        /// 先启动 KCP(OuterPort)，仅 Beta 且 OuterPort&gt;0 时再启动 WebSocket(OuterPort+10000)。
        /// 两种连接共用 Outer Dispatcher，非 Beta 环境只使用 KCP。
        /// </summary>
        private static void AddOuterNet(Scene scene, StartSceneConfig startSceneConfig)
        {
            scene.AddComponent<NetKcpComponent, IPEndPoint, int>(startSceneConfig.InnerIPOutPort,
                SessionStreamDispatcherType.SessionStreamDispatcherServerOuter);
            if (ServerEnvironmentHelper.GetVersionMode() != VersionMode.Beta || startSceneConfig.OuterPort <= 0)
            {
                return;
            }

            scene.AddComponent<NetWsComponent, string, int>(startSceneConfig.OuterWsPrefix,
                SessionStreamDispatcherType.SessionStreamDispatcherServerOuter);
        }
    }
}
