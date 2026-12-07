using System;

namespace ET
{
    public class C2R_CheckProtocolVersionHandler : AMRpcHandler<C2R_CheckProtocolVersion, R2C_CheckProtocolVersion>
    {
        /// <summary>无登录态的固定握手：只比较当前进程编译的指纹，通过后客户端才能继续业务请求。</summary>
        protected override async ETTask Run(Session session, C2R_CheckProtocolVersion request, R2C_CheckProtocolVersion response, Action reply)
        {
            SceneType sceneType = session.DomainScene().SceneType;
            if (sceneType != SceneType.LoginCenter && sceneType != SceneType.Realm && sceneType != SceneType.Gate)
            {
                response.Error = ErrorCode.ERR_ProtocolVersionCheckFailed;
                response.Message = "当前服务不支持登录版本检查。";
                reply();
                return;
            }

            if (!string.Equals(request.ProtocolHash, ProtocolVersion.Hash, StringComparison.Ordinal))
            {
                response.Error = ErrorCode.ERR_ProtocolVersionMismatch;
                response.Message = "游戏版本已更新，请退出并重新启动游戏完成更新。";
            }

            reply();
            await ETTask.CompletedTask;
        }
    }
}
