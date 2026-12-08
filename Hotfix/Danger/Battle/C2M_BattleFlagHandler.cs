using System;

namespace ET
{
    [ActorMessageHandler]
    public class C2M_BattleFlagHandler : AMActorLocationRpcHandler<Unit, C2M_BattleFlagRequest, M2C_BattleFlagResponse>
    {
        protected override async ETTask Run(Unit unit, C2M_BattleFlagRequest request, M2C_BattleFlagResponse response, Action reply)
        {
            Scene scene = unit.DomainScene();
            if (unit.Type != UnitType.Player || !BattleHelper.IsBattleScene(scene.GetComponent<MapComponent>()))
            {
                response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
                reply();
                return;
            }

            response.Error = scene.GetComponent<BattleDungeonComponent>().CaptureFlag(unit, request.FlagId, request.ExpectedCamp);
            if (response.Error == ErrorCode.ERR_Success)
            {
                response.FlagId = request.FlagId;
                response.Camp = unit.GetBattleCamp();
            }
            reply();
            await ETTask.CompletedTask;
        }
    }
}
