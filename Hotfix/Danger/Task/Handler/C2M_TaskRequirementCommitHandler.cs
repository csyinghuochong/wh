using System;

namespace ET
{
    [ActorMessageHandler]
    public class C2M_TaskRequirementCommitHandler : AMActorLocationRpcHandler<Unit, C2M_TaskRequirementCommitRequest, M2C_TaskRequirementCommitResponse>
    {
        protected override async ETTask Run(Unit unit, C2M_TaskRequirementCommitRequest request, M2C_TaskRequirementCommitResponse response, Action reply)
        {
            response.Error = unit.GetComponent<TaskComponentServer>().CommitRequirement(request);
            reply();
            await ETTask.CompletedTask;
        }
    }
}
