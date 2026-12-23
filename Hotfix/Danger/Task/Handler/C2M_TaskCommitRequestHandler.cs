using System;

namespace ET
{

    [ActorMessageHandler]
    public class C2M_TaskCommitRequestHandler : AMActorLocationRpcHandler<Unit, C2M_TaskCommitRequest, M2C_TaskCommitResponse>
    {

        protected override async ETTask Run(Unit unit, C2M_TaskCommitRequest request, M2C_TaskCommitResponse response, Action reply)
        {
            int taskTable = ResolveTaskTable(request.TaskTable, request.TaskId);
            TaskComponentServer taskComponentServer = unit.GetComponent<TaskComponentServer>();

            if (taskTable == TaskTableType.Task_1)
            {
                response.Error = taskComponentServer.OnCommitTask_1(request, response.RewardList);
                response.RoleComoleteTaskList_2 = taskComponentServer.RoleComoleteTaskList_2;
                response.RoleComoleteTaskList_1 = taskComponentServer.RoleComoleteTaskList_1;
                response.TaskBranches = new System.Collections.Generic.List<TaskBranchPro>(taskComponentServer.TaskBranches);
                response.NextUnionWorkTaskId = taskComponentServer.NextUnionWorkTaskId;
                reply();
                await ETTask.CompletedTask;
                return;
            }

            if (taskTable != TaskTableType.Task_2)
            {
                response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Invalid_Data);
                reply();
                await ETTask.CompletedTask;
                return;
            }

            if (!LDTask_2Category.Instance.Contain(request.TaskId))
            {
                reply();
                return;
            }
            
            response.Error = taskComponentServer.OnCommitTask_2(request, response.RewardList);
            response.RoleComoleteTaskList_2 = taskComponentServer.RoleComoleteTaskList_2;
            response.RoleComoleteTaskList_1 = taskComponentServer.RoleComoleteTaskList_1;
            response.TaskBranches = new System.Collections.Generic.List<TaskBranchPro>(taskComponentServer.TaskBranches);
            response.NextUnionWorkTaskId = taskComponentServer.NextUnionWorkTaskId;
            reply();
            await ETTask.CompletedTask;
        }

        private static int ResolveTaskTable(int taskTable, int taskId)
        {
            if (taskTable == TaskTableType.Task_1 || taskTable == TaskTableType.Task_2)
            {
                return taskTable;
            }

            if (LDTask_1Category.Instance != null && LDTask_1Category.Instance.Contain(taskId))
            {
                return TaskTableType.Task_1;
            }

            if (LDTask_2Category.Instance != null && LDTask_2Category.Instance.Contain(taskId))
            {
                return TaskTableType.Task_2;
            }

            return TaskTableType.None;
        }
    }
}
