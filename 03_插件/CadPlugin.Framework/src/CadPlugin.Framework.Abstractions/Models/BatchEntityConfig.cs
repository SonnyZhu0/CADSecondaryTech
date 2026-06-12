using System.Collections.Generic;

namespace CadPlugin.Framework.Abstractions.Models
{
    /// <summary>
    /// 批量插入块的配置列表容器，支持全局默认值覆盖。
    /// </summary>
    public sealed class BatchEntityConfig
    {
        /// <summary>批次版本号</summary>
        public string Version { get; set; } = "1.0";

        /// <summary>批次描述，用于日志标识</summary>
        public string BatchName { get; set; } = string.Empty;

        /// <summary>全局默认图层（每条 item 未指定 layer 时使用）</summary>
        public string DefaultLayer { get; set; } = "0";

        /// <summary>全局默认缩放（每条 item 未指定 scale 时使用）</summary>
        public CadScaleConfig DefaultScale { get; set; } = new CadScaleConfig();

        /// <summary>待处理的实体配置列表</summary>
        public List<CadEntityConfig> Items { get; set; } = new List<CadEntityConfig>();
    }
}
