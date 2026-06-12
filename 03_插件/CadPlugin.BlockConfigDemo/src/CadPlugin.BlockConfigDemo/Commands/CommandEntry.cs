using System.IO;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Runtime;
using CadPlugin.BlockConfigDemo.Models;
using CadPlugin.BlockConfigDemo.Services;

namespace CadPlugin.BlockConfigDemo.Commands
{
    public sealed class CommandEntry
    {
        [CommandMethod("InsertBlockByJson")]
        public void InsertBlockByJson()
        {
            Document doc = Application.DocumentManager.MdiActiveDocument;
            Editor ed = doc.Editor;
            PromptStringOptions options = new PromptStringOptions("\n请输入 JSON 配置文件完整路径: ")
            {
                AllowSpaces = true
            };

            PromptResult promptResult = ed.GetString(options);
            if (promptResult.Status != PromptStatus.OK)
            {
                return;
            }

            Execute(promptResult.StringResult.Trim('"'), ed);
        }

        [CommandMethod("InsertBlockBySampleJson")]
        public void InsertBlockBySampleJson()
        {
            Document doc = Application.DocumentManager.MdiActiveDocument;
            Editor ed = doc.Editor;
            string assemblyDirectory = Path.GetDirectoryName(typeof(CommandEntry).Assembly.Location) ?? string.Empty;
            string samplePath = Path.Combine(assemblyDirectory, "samples", "block-config.sample.json");
            Execute(samplePath, ed);
        }

        private static void Execute(string jsonPath, Editor ed)
        {
            if (!File.Exists(jsonPath))
            {
                ed.WriteMessage("\n配置文件不存在: " + jsonPath);
                return;
            }

            CadEntityConfig config = JsonConfigLoader.Load(jsonPath);
            ApiResult result = CadEntityService.CreateBlockByConfig(config);
            ed.WriteMessage("\n执行结果: " + result.Message);
        }
    }
}
