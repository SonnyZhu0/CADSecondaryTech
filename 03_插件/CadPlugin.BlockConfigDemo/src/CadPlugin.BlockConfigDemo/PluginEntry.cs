using Autodesk.AutoCAD.Runtime;

[assembly: ExtensionApplication(typeof(CadPlugin.BlockConfigDemo.PluginEntry))]

namespace CadPlugin.BlockConfigDemo
{
    public sealed class PluginEntry : IExtensionApplication
    {
        public void Initialize()
        {
        }

        public void Terminate()
        {
        }
    }
}
