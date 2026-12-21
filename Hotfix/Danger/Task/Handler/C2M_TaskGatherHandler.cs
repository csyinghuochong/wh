using System;

namespace ET
{
    [ActorMessageHandler]
    public class C2M_TaskGatherHandler : AMActorLocationRpcHandler<Unit, C2M_TaskGatherRequest, M2C_TaskGatherResponse>
    {
        protected override async ETTask Run(Unit unit, C2M_TaskGatherRequest request, M2C_TaskGatherResponse response, Action reply)
        {
            response.Error = unit.GetComponent<TaskComponentServer>().HandleTaskGather(request, response);
            reply();
            await ETTask.CompletedTask;
        }
    }
}
