using System;
using System.IO;
using System.Text;
using CadPlugin.Framework.Core.Diagnostics;

namespace CadPlugin.Framework.Core.Diagnostics
{
    /// <summary>
    /// 滚动文件日志：每天一个文件，超期自动清理，线程安全写入。
    /// </summary>
    public sealed class FileLogger : IPluginLogger, IDisposable
    {
        private readonly string _logDirectory;
        private readonly int _retentionDays;
        private readonly string _minLevel;
        private readonly object _lock = new object();
        private bool _disposed;

        private static readonly int[] LevelOrder = { 0, 1, 2, 3 };  // Debug=0 Info=1 Warn=2 Error=3

        public FileLogger(string logDirectory, int retentionDays = 30, string minLevel = "Info")
        {
            _logDirectory = logDirectory ?? throw new ArgumentNullException(nameof(logDirectory));
            _retentionDays = retentionDays > 0 ? retentionDays : 30;
            _minLevel = minLevel ?? "Info";

            if (!Directory.Exists(_logDirectory))
            {
                Directory.CreateDirectory(_logDirectory);
            }

            CleanOldLogs();
        }

        public void Info(string message) => Write("INFO ", message);
        public void Warn(string message) => Write("WARN ", message);
        public void Error(string message) => Write("ERROR", message);
        public void Debug(string message) => Write("DEBUG", message);

        private void Write(string level, string message)
        {
            if (!ShouldWrite(level))
            {
                return;
            }

            string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
            string line = $"[{timestamp}] [{level}] {message}";
            string filePath = Path.Combine(_logDirectory, $"{DateTime.Today:yyyy-MM-dd}.log");

            lock (_lock)
            {
                try
                {
                    File.AppendAllText(filePath, line + Environment.NewLine, Encoding.UTF8);
                }
                catch
                {
                    // 日志写入失败时静默处理，不能因为日志异常影响主流程
                }
            }
        }

        private bool ShouldWrite(string level)
        {
            int minOrder = LevelToOrder(_minLevel);
            int thisOrder = LevelToOrder(level.Trim());
            return thisOrder >= minOrder;
        }

        private static int LevelToOrder(string level)
        {
            switch (level.ToUpperInvariant().Trim())
            {
                case "DEBUG": return 0;
                case "INFO":  return 1;
                case "WARN":  return 2;
                case "ERROR": return 3;
                default:      return 1;
            }
        }

        private void CleanOldLogs()
        {
            try
            {
                DateTime cutoff = DateTime.Today.AddDays(-_retentionDays);
                foreach (string file in Directory.GetFiles(_logDirectory, "*.log"))
                {
                    if (File.GetLastWriteTime(file) < cutoff)
                    {
                        File.Delete(file);
                    }
                }
            }
            catch
            {
                // 清理失败时不影响主流程
            }
        }

        public void Dispose()
        {
            _disposed = true;
        }
    }
}
