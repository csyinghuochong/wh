using System;

namespace ET
{

    
    /// <summary>
    /// 真正创建副本的服务，  1  直接从玩家当前scene发消息过来创建     2  走fubencenter 统一调度
    /// </summary>
    [ActorMessageHandler]
    public class M2FubenWork_EnterRequestHandler : AMActorRpcHandler<Scene, M2FubenWork_EnterRequest, FubenWork2M_EnterResponse>
    {
        protected override async ETTask Run(Scene scene, M2FubenWork_EnterRequest request, FubenWork2M_EnterResponse response, Action reply)
        {
            switch (request.SceneType)
            {
                case MapTypeEnum.LocalDungeon:
                    long fubenid = IdGenerater.Instance.GenerateId();
                    long fubenInstanceId = IdGenerater.Instance.GenerateInstanceId();
                    Scene fubnescene = SceneFactory.Create(Game.Scene, fubenid, fubenInstanceId, scene.DomainZone(), "LocalDungeon" + fubenid.ToString(), SceneType.Map);
                    fubnescene.AddComponent<YeWaiRefreshComponent>();
                    LocalDungeonComponent localDungeon = fubnescene.AddComponent<LocalDungeonComponent>();
                    localDungeon.FubenDifficulty = request.Difficulty;
                    fubnescene.GetComponent<MapComponent>().SetMapInfo((int)MapTypeEnum.LocalDungeon, request.SceneId, 0);
                    fubnescene.GetComponent<MapComponent>().NavMeshId = LDSceneCategory.Instance.Get(request.SceneId).GetNavMeshId();
                    
                    response.FubenInstanceId = fubenInstanceId;
                    TransferHelper.NoticeFubenCenter(fubnescene, 1).Coroutine();
                    break;
                case MapTypeEnum.Battle:
                    if (request.SceneId != BattleHelper.BattleSceneId || !LDSceneCategory.Instance.Contain(request.SceneId)
                        || !LDInteractionCategory.Instance.Contain(BattleHelper.InteractionQiZiId))
                    {
                        response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
                        break;
                    }
                    LDScene battleSceneConfig = LDSceneCategory.Instance.Get(request.SceneId);
                    long battleFubenId = IdGenerater.Instance.GenerateId();
                    long battleFubenInstanceId = IdGenerater.Instance.GenerateInstanceId();
                    Scene battleScene = SceneFactory.Create(Game.Scene, battleFubenId, battleFubenInstanceId, scene.DomainZone(), "Battle" + battleFubenId.ToString(), SceneType.Map);
                    BattleDungeonComponent battleDungeon = battleScene.AddComponent<BattleDungeonComponent>();
                    battleDungeon.BattleOpenTime = TimeHelper.ServerNow();
                    MapComponent battleMap = battleScene.GetComponent<MapComponent>();
                    battleMap.SetMapInfo(MapTypeEnum.Battle, request.SceneId, 0);
                    battleMap.NavMeshId = battleSceneConfig.GetNavMeshId();
                    Game.Scene.GetComponent<RecastPathComponent>().Update(battleMap.NavMeshId);
                    // 默认中立旗在出生点周围 5 米内随机，Y 固定为 2 米，身份以 InteractionQiZiId 为准。
                    var flagPosition = RandomHelper.GetRandomPointInCircle(battleSceneConfig.GetBornPos(out float bornRotation), 5f);
                    flagPosition.y = 2f;
                    UnitFactory.CreateInteraction(battleScene, 0, BattleHelper.InteractionQiZiId,
                        flagPosition, bornRotation);
                    // 保留场景表中已经配置且启用的交互物。
                    foreach (LDScene_Creature creature in LDScene_CreatureCategory.Instance.GetAll().Values)
                    {
                        if (creature.Scene_Id != request.SceneId || creature.Type != UnitType.Interaction || creature.Type_Create == 2)
                        {
                            continue;
                        }
                        SceneCreatureHelp.CreateSceneRoleById(battleScene, creature.Id);
                    }
                    battleDungeon.StartFlagTimer();
                    response.FubenId = battleFubenId;
                    response.FubenInstanceId = battleFubenInstanceId;
                    TransferHelper.NoticeFubenCenter(battleScene, 1).Coroutine();
                    break;
               default:
                    break;
            }


            reply();
            await ETTask.CompletedTask;
        }
    }
}
