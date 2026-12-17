using System;
using System.IO;
using System.Windows;

namespace AntDesign.Wpf.Gallery
{
    public partial class App : Application
    {
        // 截图模式下出现未处理异常时把堆栈落到临时目录，避免窗口直接消失无从排查
        internal static string? CrashLogPath { get; set; }

        public App()
        {
            DispatcherUnhandledException += (_, e) => Log(e.Exception);
            AppDomain.CurrentDomain.UnhandledException += (_, e) => Log(e.ExceptionObject as Exception);
        }

        private static void Log(Exception? ex)
        {
            if (ex == null) return;
            var path = CrashLogPath ?? Path.Combine(Path.GetTempPath(), "gallery-crash.txt");
            try
            {
                File.AppendAllText(path, $"[{DateTime.Now:HH:mm:ss}] {ex}\n\n");
            }
            catch
            {
                // 日志失败不应影响退出流程
            }
        }
    }
}
