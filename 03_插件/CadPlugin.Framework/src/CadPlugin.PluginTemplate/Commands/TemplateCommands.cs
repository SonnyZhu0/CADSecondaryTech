using System.IO;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Runtime;
using CadPlugin.Framework.AutoCAD.Diagnostics;
using CadPlugin.Framework.AutoCAD.Services;
using CadPlugin.Framework.Core.Serialization;

namespace CadPlugin.PluginTemplate.Commands
{
    public sealed class TemplateCommands
    {
        [CommandMethod("CPF_HELLO")]
        public void Hello()
        {
            Document document = Application.DocumentManager.MdiActiveDocument;
            document.Editor.WriteMessage("\nCadPlugin.Framework 模板插件已加载。");
        }

        [CommandMethod("CPF_INSERT_BLOCK_BY_JSON")]
        public void InsertBlockByJson()
        {
            Document document = Application.DocumentManager.MdiActiveDocument;
            Editor editor = document.Editor;
            PromptStringOptions options = new PromptStringOptions("\n请输入 JSON 配置文件完整路径: ")
            {
                AllowSpaces = true
            };

            PromptResult result = editor.GetString(options);
            if (result.Status != PromptStatus.OK)
            {
                return;
            }

            Execute(result.StringResult.Trim('"'), editor);
        }

        [CommandMethod("CPF_INSERT_SAMPLE_BLOCK_JSON")]
        public void InsertSampleBlockByJson()
        {
            Document document = Application.DocumentManager.MdiActiveDocument;
            Editor editor = document.Editor;
            string assemblyDirectory = Path.GetDirectoryName(typeof(TemplateCommands).Assembly.Location) ?? string.Empty;
            string samplePath = Path.Combine(assemblyDirectory, "samples", "block-config.sample.json");
            Execute(samplePath, editor);
        }

        private static void Execute(string path, Editor editor)
        {
            if (!File.Exists(path))
            {
                editor.WriteMessage("\n配置文件不存在: " + path);
                return;
            }

            JsonConfigLoader loader = new JsonConfigLoader();
            EditorLogger logger = new EditorLogger(editor);
            BlockConfigInsertService service = new BlockConfigInsertService(logger);
            var config = loader.Load(path);
            var apiResult = service.CreateBlockByConfig(config);
            editor.WriteMessage("\n执行结果: " + apiResult.Message);
        }
    }
}
