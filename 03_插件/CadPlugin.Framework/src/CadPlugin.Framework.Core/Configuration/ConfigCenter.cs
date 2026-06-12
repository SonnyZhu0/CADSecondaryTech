using System;
using System.IO;
using System.Text.Json;
using CadPlugin.Framework.Abstractions.Config;
using CadPlugin.Framework.Core.Diagnostics;

namespace CadPlugin.Framework.Core.Configuration
{
    /// <summary>
    /// 插件配置中心（单例）。
    /// 统一管理 plugin-config.json 的读取、缓存与热重载。
    /// 并在配置就绪后暴露统一的 Logger 实例，供全框架共享。
    /// </summary>
    public sealed class ConfigCenter
    {
        private static ConfigCenter _instance;
        private static readonly object _instanceLock = new object();

        private PluginConfig _config;
        private IPluginLogger _logger;
        private string _configFilePath;
        private DateTime _lastLoadTime;

        private readonly JsonSerializerOptions _serializerOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            ReadCommentHandling = JsonCommentHandling.Skip,
            AllowTrailingCommas = true,
            WriteIndented = true
        };

        private ConfigCenter() { }

        /// <summary>全局唯一实例。</summary>
        public static ConfigCenter Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_instanceLock)
                    {
                        if (_instance == null)
                        {
                            _instance = new ConfigCenter();
                        }
                    }
                }

                return _instance;
            }
        }

        /// <summary>当前插件配置。</summary>
        public PluginConfig Config
        {
            get
            {
                EnsureLoaded();
                if (_config.HotReload)
                {
                    TryReload();
                }

                return _config;
            }
        }

        /// <summary>配置中心共享日志器。</summary>
        public IPluginLogger Logger
        {
            get
            {
                EnsureLoaded();
                return _logger;
            }
        }

        /// <summary>
        /// 初始化配置中心，指定配置文件路径。
        /// 若文件不存在，则使用默认配置并写入文件供后续编辑。
        /// </summary>
        public void Initialize(string configFilePath)
        {
            _configFilePath = configFilePath;
            Load();
        }

        /// <summary>强制重新从文件加载配置（不依赖 HotReload 标志）。</summary>
        public void Reload()
        {
            Load();
        }

        /// <summary>将当前配置写回配置文件（用于首次生成默认配置文件）。</summary>
        public void Save()
        {
            if (string.IsNullOrEmpty(_configFilePath) || _config == null)
            {
                return;
            }

            string dir = Path.GetDirectoryName(_configFilePath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            string json = JsonSerializer.Serialize(_config, _serializerOptions);
            File.WriteAllText(_configFilePath, json, System.Text.Encoding.UTF8);
        }

        private void EnsureLoaded()
        {
            if (_config == null)
            {
                _config = new PluginConfig();
                InitLogger();
            }
        }

        private void TryReload()
        {
            if (string.IsNullOrEmpty(_configFilePath) || !File.Exists(_configFilePath))
            {
                return;
            }

            DateTime lastWrite = File.GetLastWriteTime(_configFilePath);
            if (lastWrite > _lastLoadTime)
            {
                Load();
            }
        }

        private void Load()
        {
            try
            {
                if (!string.IsNullOrEmpty(_configFilePath) && File.Exists(_configFilePath))
                {
                    string json = File.ReadAllText(_configFilePath, System.Text.Encoding.UTF8);
                    _config = JsonSerializer.Deserialize<PluginConfig>(json, _serializerOptions)
                              ?? new PluginConfig();
                }
                else
                {
                    _config = new PluginConfig();
                    Save(); // 第一次运行时写出默认配置文件
                }

                _lastLoadTime = DateTime.Now;
                InitLogger();
            }
            catch
            {
                _config = new PluginConfig();
                InitLogger();
            }
        }

        private void InitLogger()
        {
            try
            {
                string logDir = ResolveLogDirectory(_config.LogDirectory);
                _logger = new FileLogger(logDir, _config.LogRetentionDays, _config.LogLevel);
            }
            catch
            {
                _logger = new NullLogger();
            }
        }

        private string ResolveLogDirectory(string dir)
        {
            if (Path.IsPathRooted(dir))
            {
                return dir;
            }

            // 相对路径 → 相对于本程序集所在目录
            string assemblyDir = Path.GetDirectoryName(
                System.Reflection.Assembly.GetExecutingAssembly().Location) ?? string.Empty;

            return Path.GetFullPath(Path.Combine(assemblyDir, dir));
        }

        /// <summary>空日志器：当日志系统初始化失败时使用，静默丢弃所有消息。</summary>
        private sealed class NullLogger : IPluginLogger
        {
            public void Info(string message) { }
            public void Warn(string message) { }
            public void Error(string message) { }
        }
    }
}
