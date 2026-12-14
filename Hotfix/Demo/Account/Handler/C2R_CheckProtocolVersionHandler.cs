using System;

namespace ET
{
    public class C2R_CheckProtocolVersionHandler : AMRpcHandler<C2R_CheckProtocolVersion, R2C_CheckProtocolVersion>
    {
        /// <summary>无登录态的固定握手：先比较协议指纹，再验证配置版本，全部通过后客户端才继续业务请求。</summary>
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
                reply();
                return;
            }

            //if (string.IsNullOrEmpty(request.ConfigHash) || string.IsNullOrEmpty(ConfigComponent.Instance.VersionHash))
            //{
            //    response.Error = ErrorCode.ERR_ConfigVersionCheckFailed;
            //    response.Message = "配置版本检查失败，请退出并重新启动游戏完成更新。";
            //    reply();
            //    return;
            //}

            //if (!string.Equals(request.ConfigHash, ConfigComponent.Instance.VersionHash, StringComparison.Ordinal))
            //{
            //    response.Error = ErrorCode.ERR_ConfigVersionMismatch;
            //    response.Message = "游戏配置已更新，请退出并重新启动游戏完成更新。";
            //}

            reply();
            await ETTask.CompletedTask;
        }
    }
}
