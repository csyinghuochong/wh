namespace ET
{
    public class PlayerDisconnectEvent_Server : AEventAsync<EventType.PlayerDisconnect>
    {

        /// <summary>玩家实体正式移除后执行场景收尾，直接调用所在队伍组件清理机器人；不把断线、切图或离开视野当作正式移除。</summary>
        protected override async ETTask Run(EventType.PlayerDisconnect args)
        {
            Scene scene = args.DomainScene;
            long userId = args.UnitId;
            int sceneTypeEnum = args.DomainScene.GetComponent<MapComponent>().MapTypeEnum;
            TeamSceneComponent team = scene.GetComponent<TeamDungeonComponent>() != null
                ? scene.GetParent<TeamSceneComponent>() : null;

            if (SceneConfigHelper.IsSingleFuben(sceneTypeEnum))
            {
                //动态删除副本
                TransferHelper.NoticeFubenCenter(scene, 2).Coroutine();
                scene.Dispose();
            }

            if (sceneTypeEnum == (int)MapTypeEnum.Home)
            {
                HomeSceneComponent homeSceneComponent = scene.GetParent<HomeSceneComponent>();
                homeSceneComponent.OnUnitLeave(scene);
            }
            if (sceneTypeEnum == (int)MapTypeEnum.OneChallenge)
            {
                OneChallengeDungeonComponent oneChallengeSceneComponent = scene.GetParent<OneChallengeDungeonComponent>();
                oneChallengeSceneComponent.OnUnitLeave(scene);
            }

            if (team != null)
            {
                await team.OnPlayerDisconnect(userId);
                return;
            }

            // 主城待命时没有副本组件，直接从本进程已有的队伍场景定位成员，不增加离线通知。
            foreach (Entity child in Game.Scene.Children.Values)
            {
                Scene teamScene = child as Scene;
                if (teamScene == null || teamScene.SceneType != SceneType.Team)
                {
                    continue;
                }
                team = teamScene.GetComponent<TeamSceneComponent>();
                if (team.GetTeamInfo(userId) == null)
                {
                    continue;
                }
                await team.OnPlayerDisconnect(userId);
                return;
            }
        }

    }
}
