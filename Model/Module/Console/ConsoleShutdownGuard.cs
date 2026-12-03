#if SERVER
using System;
using System.Runtime.InteropServices;

namespace ET
{
    namespace EventType
    {
        /// <summary>控制台 Ctrl+C/Ctrl+Break 请求停服，由主线程转入现有停服存档流程。</summary>
        public struct ConsoleStopRequested
        {
        }
    }

    /// <summary>Windows 非内网服务端控制台：存档成功前禁用关闭菜单，Ctrl+C 转入正常停服。</summary>
    public static class ConsoleShutdownGuard
    {
        private const uint SC_CLOSE = 0xF060;
        private const uint MF_GRAYED = 0x0001;
        private static bool enabled;
        private static volatile bool canClose;

        [DllImport("kernel32.dll")]
        private static extern IntPtr GetConsoleWindow();

        [DllImport("user32.dll", SetLastError = true)]
        private static extern IntPtr GetSystemMenu(IntPtr window, bool revert);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern uint EnableMenuItem(IntPtr menu, uint item, uint flags);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool DrawMenuBar(IntPtr window);

        /// <summary>配置和业务场景加载完成后启用；内网及非 Windows 不注册关闭拦截。</summary>
        public static void Initialize(bool protectClose)
        {
            if (!protectClose || enabled || !RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                return;
            }

            enabled = true;
            SetCloseEnabled(false);
            // 处理器保留在 Model 中，热重载 Hotfix 时不会重复订阅或持有旧热更程序集。
            Console.CancelKeyPress += OnCancelKeyPress;
            Log.Console("已启用控制台关闭保护：请执行 stopserver 0，全部停服存档完成后恢复关闭按钮。Ctrl+C 同样执行停服存档。");
        }

        /// <summary>开始停服或恢复运营时锁定；仅全部停服存档成功后允许手动关闭。</summary>
        public static void SetCloseEnabled(bool allowClose)
        {
            if (!enabled)
            {
                return;
            }

            canClose = allowClose;
            IntPtr window = GetConsoleWindow();
            IntPtr menu = window == IntPtr.Zero ? IntPtr.Zero : GetSystemMenu(window, false);
            if (menu == IntPtr.Zero || EnableMenuItem(menu, SC_CLOSE, allowClose ? 0u : MF_GRAYED) == uint.MaxValue)
            {
                Log.Warning("无法设置当前控制台关闭按钮，请使用传统 Windows 控制台；终端标签页关闭不受此保护。Ctrl+C 仍按停服状态处理。");
                return;
            }

            DrawMenuBar(window);
        }

        private static void OnCancelKeyPress(object sender, ConsoleCancelEventArgs args)
        {
            if (canClose)
            {
                return;
            }

            args.Cancel = true;
            // CancelKeyPress 在系统线程触发，只投递到主线程；不在回调线程中操作 ET 场景或存档。
            ThreadSynchronizationContext.Instance.Post(_ =>
            {
                Game.EventSystem.Publish(new EventType.ConsoleStopRequested());
            }, null);
        }
    }
}
#endif
