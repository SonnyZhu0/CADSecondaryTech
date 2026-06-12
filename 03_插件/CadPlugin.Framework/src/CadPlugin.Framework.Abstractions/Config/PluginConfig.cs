namespace CadPlugin.Framework.Abstractions.Config
{
    /// <summary>
    /// 插件全局配置模型，对应 plugin-config.json 文件结构。
    /// </summary>
    public sealed class PluginConfig
    {
        /// <summary>插件名称，用于日志标头</summary>
        public string PluginName { get; set; } = "CadPlugin";

        /// <summary>日志输出目录（绝对路径或相对于 DLL 的路径）</summary>
        public string LogDirectory { get; set; } = "logs";

        /// <summary>日志保留天数（超期自动清理）</summary>
        public int LogRetentionDays { get; set; } = 30;

        /// <summary>日志级别：Debug / Info / Warn / Error</summary>
        public string LogLevel { get; set; } = "Info";

        /// <summary>默认图层</summary>
        public string DefaultLayer { get; set; } = "0";

        /// <summary>批量操作每批最大数量，超出时分批提交事务</summary>
        public int BatchPageSize { get; set; } = 50;

        /// <summary>配置热重载：true = 每次读取 JSON 时重新加载配置文件</summary>
        public bool HotReload { get; set; } = false;

        /// <summary>扩展字段，供业务层自定义使用</summary>
        public System.Collections.Generic.Dictionary<string, string> Extensions { get; set; }
            = new System.Collections.Generic.Dictionary<string, string>();
    }
}
