using System;
using System.Linq;

namespace ET
{
    [MessageHandler]
    public class C2G_ReloadHandler : AMRpcHandler<C2G_Reload, G2C_Reload>
    {
        /// <summary>管理员控制入口：校验账号后发布控制命令事件，再回包确认提交。</summary>
        protected override async ETTask Run(Session session, C2G_Reload request, G2C_Reload response, Action reply)
        {
            Log.Warning("C2M_ReloadHandler");
            Log.Console("C2M_ReloadHandler");
            if (!AdminHelper.AdminAccount.Contains(request.Account))
            {
                Log.Error($"error reload account and password: {MongoHelper.ToJson(request)}");
                return;
            }

            Game.EventSystem.Publish(new EventType.GMCommonRequest() { Context = request.LoadValue });
            reply();
            await ETTask.CompletedTask;
        }
    }
}
