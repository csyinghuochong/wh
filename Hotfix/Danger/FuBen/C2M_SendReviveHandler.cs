using System;

namespace ET
{

    [ActorMessageHandler]
    public class C2M_SendReviveHandler : AMActorLocationRpcHandler<Unit, C2M_SendReviveRequest, M2C_SendReviveResponse>
    {
        protected override async ETTask Run(Unit unit, C2M_SendReviveRequest request, M2C_SendReviveResponse response, Action reply)
        {
            if (unit.Type != UnitType.Player || unit.GetComponent<NumericComponent>().GetAsInt(NumericType.Now_Dead) != 1)
            {
                response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
                reply();
                return;
            }

            MapComponent mapComponent = unit.DomainScene().GetComponent<MapComponent>();
            // 无消耗在当前场景出生点复活，先同步出生坐标，再通知复活状态。
            LDScene ldScene = LDSceneCategory.Instance.Get(mapComponent.SceneId);
            unit.SetBornPosition(ldScene.GetBornPos(), true);
            unit.GetComponent<UnitLifeComponent>()?.OnRevive();

            reply();
            await ETTask.CompletedTask;
        }
    }
}
