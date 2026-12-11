using System;

namespace ET
{
    [ActorMessageHandler]
    public class C2M_MountRideHandler : AMActorLocationRpcHandler<Unit, C2M_MountRide, M2C_MountRide>
    {
        protected override async ETTask Run(Unit unit, C2M_MountRide request, M2C_MountRide response, Action reply)
        {
            MountComponentServer mountComponentServer = unit.GetComponent<MountComponentServer>();
            if (mountComponentServer.GetRideMount() != null)
            {
                mountComponentServer.WantRide = false;
                mountComponentServer.Dismount();
                response.RideConfigId = 0;
                response.RideLv = 0;
                reply();
                await ETTask.CompletedTask;
                return;
            }

            MountInfo useMount = mountComponentServer.GetUseMount();
            if (useMount == null)
            {
                response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
                reply();
                return;
            }

            if (!MountHelper.CanRide(unit))
            {
                response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Battle_Use_Mount_Fail);
                reply();
                return;
            }

            mountComponentServer.WantRide = true;
            mountComponentServer.SetRide(true);
            response.RideConfigId = mountComponentServer.GetRideConfigId();
            response.RideLv = mountComponentServer.GetRideLv();
            reply();
            await ETTask.CompletedTask;
        }
    }
}
