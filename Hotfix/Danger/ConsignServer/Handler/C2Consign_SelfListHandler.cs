using System;

namespace ET
{
    [ActorMessageHandler]
    public class C2Consign_SelfListHandler: AMActorRpcHandler<Scene, C2Consign_SelfListRequest, Consign2C_SelfListResponse>
    {
        protected override async ETTask Run(Scene scene, C2Consign_SelfListRequest request, Consign2C_SelfListResponse response, Action reply)
        {
            ConsignSceneComponent paiMaiComponent = scene.GetComponent<ConsignSceneComponent>();
            if (request.UserId <= 0)
            {
                response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Invalid_Data);
                reply();
                return;
            }

            using (await CoroutineLockComponent.Instance.Wait(CoroutineLockType.Consign, paiMaiComponent.InstanceId))
            {
                paiMaiComponent.FillSelfShelf(request.UserId, response);
            }
            reply();
        }
    }
}
