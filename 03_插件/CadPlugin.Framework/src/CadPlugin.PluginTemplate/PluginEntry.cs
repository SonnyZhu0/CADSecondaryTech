using System.IO;
using Autodesk.AutoCAD.Runtime;
using CadPlugin.Framework.Core.Configuration;
using CadPlugin.PluginTemplate.Ribbon;

[assembly: ExtensionApplication(typeof(CadPlugin.PluginTemplate.PluginEntry))]

namespace CadPlugin.PluginTemplate
{
    public sealed class PluginEntry : IExtensionApplication
    {
        public void Initialize()
        {
            // 1. 初始化配置中心
            //    配置文件放在 DLL 同目录下，第一次运行时自动生成默认配置
            string assemblyDir = Path.GetDirectoryName(typeof(PluginEntry).Assembly.Location) ?? string.Empty;
            string configPath  = Path.Combine(assemblyDir, "plugin-config.json");
            ConfigCenter.Instance.Initialize(configPath);

            var logger = ConfigCenter.Instance.Logger;
            logger.Info("插件初始化开始: CadPlugin.PluginTemplate");

            // 2. 构建 Ribbon（异常时降级，不阻断加载）
            RibbonBuilder.Build(logger);

            logger.Info("插件初始化完成");
        }

        public void Terminate()
        {
            ConfigCenter.Instance.Logger.Info("插件卸载");
        }
    }
}
