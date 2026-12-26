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
            // 使用/休息影响参战坐骑战力；上下马仅刷新实际移动速度。
            mountComponentServer.RefreshPlayerMountAttrs();
            reply();
            await ETTask.CompletedTask;
        }
    }
}
