using System;

namespace ET
{
    [ActorMessageHandler]
    public class M2FubenCenter_BattleEnterHandler : AMActorRpcHandler<Scene, M2FubenCenter_BattleEnterRequest, FubenCenter2M_BattleEnterResponse>
    {
        protected override async ETTask Run(Scene scene, M2FubenCenter_BattleEnterRequest request, FubenCenter2M_BattleEnterResponse response, Action reply)
        {
            if (request.UserID <= 0 || request.SceneId != BattleHelper.BattleSceneId
                || !LDSceneCategory.Instance.Contain(request.SceneId))
            {
                response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Invalid_Data);
                reply();
                return;
            }

            using (await CoroutineLockComponent.Instance.Wait(CoroutineLockType.Battle, scene.DomainZone()))
            {
                FubenCenterComponent fubenCenter = scene.GetComponent<FubenCenterComponent>();
                IntLongPair keyValuePairInt = fubenCenter.GetBattleInstanceId(request.UserID, request.SceneId);
                if (keyValuePairInt == null)
                {
                    keyValuePairInt = await fubenCenter.GenerateBattleInstanceId(request.UserID, request.SceneId);
                }
                if (keyValuePairInt != null)
                {
                    response.FubenInstanceId = keyValuePairInt.Value;
                    response.Camp = keyValuePairInt.KeyId;
                }
                if (response.FubenInstanceId == 0 || !BattleHelper.IsPlayerCamp(response.Camp))
                {
                    response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
                }
            }

            reply();
            await ETTask.CompletedTask;
        }
    }
}
