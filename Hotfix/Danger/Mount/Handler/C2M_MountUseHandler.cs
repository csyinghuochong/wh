using System;

namespace ET
{
    [ActorMessageHandler]
    public class C2M_MountUseHandler : AMActorLocationRpcHandler<Unit, C2M_MountUse, M2C_MountUse>
    {
        protected override async ETTask Run(Unit unit, C2M_MountUse request, M2C_MountUse response, Action reply)
        {
            MountComponentServer mountComponentServer = unit.GetComponent<MountComponentServer>();
            MountInfo mountInfo = mountComponentServer.GetMountInfo(request.MountInfoId);
            if (mountInfo == null)
            {
                response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
                reply();
                return;
            }

            int status = request.Status == MountHelper.StatusUse ? MountHelper.StatusUse : MountHelper.StatusRest;
            mountComponentServer.SetUse(mountInfo, status);
            // 六维折算点激活后常驻；切换使用/休息时刷新可能变化的骑乘速度
            mountComponentServer.RefreshPlayerMountAttrs();
            reply();
            await ETTask.CompletedTask;
        }
    }
}
