using System;

namespace ET
{
    /// <summary>Server/Robot 进程的启动环境判断；客户端继续使用自身初始化的版本模式。</summary>
    public static class ServerEnvironmentHelper
    {
        /// <summary>启动环境统一映射版本模式；只有 Beta 启动公众号 HTTP、支付和 WebSocket。</summary>
        public static VersionMode GetVersionMode()
        {
            switch (Game.Options.StartConfig.Replace('\\', '/').TrimEnd('/').ToLowerInvariant())
            {
                case "startconfig/localhost":
                    return VersionMode.Alpha;
                case "startconfig/beta":
                    return VersionMode.Beta;
                case "startconfig/banhao":
                    return VersionMode.BanHao;
                case "startconfig/testboss":
                    return VersionMode.TestBoss;
                default:
                    throw new InvalidOperationException($"未配置服务器启动环境: {Game.Options.StartConfig}");
            }
        }

        /// <summary>沿用机器表 Id=1 的 OuterIP 判断内网：地址包含 127.0.0.1 或 192.168；其余按外网处理。</summary>
        public static bool IsInnerNet()
        {
            string outerIP = StartMachineConfigCategory.Instance.Get(1).OuterIP;
            return outerIP.Contains("127.0.0.1") || outerIP.Contains("192.168");
        }

        /// <summary>当前服务进程是否使用版号环境；统一读取启动版本，不按玩家或会话区号判断。</summary>
        public static bool IsBanHao()
        {
            return GetVersionMode() == VersionMode.BanHao;
        }
    }
}
