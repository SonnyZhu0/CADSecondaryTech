using System;
using System.IO;
using System.Linq;
using System.Text;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Runtime;
using CadPlugin.Framework.AutoCAD.Diagnostics;
using CadPlugin.Framework.AutoCAD.Services;
using CadPlugin.Framework.Core.Configuration;
using CadPlugin.Framework.Core.Serialization;

namespace CadPlugin.PluginTemplate.Commands
{
    /// <summary>
    /// 批量处理命令集，包含：
    ///   CPF_BATCH_INSERT_JSON  — 从 JSON 批次文件批量插入块
    ///   CPF_BATCH_INSERT_CSV   — 从 CSV 文件批量插入块
    ///   CPF_BATCH_REPORT       — 输出上次批量操作报告
    ///   CPF_CONFIG_RELOAD      — 强制重载配置中心
    ///   CPF_CONFIG_PATH        — 显示当前配置文件路径
    /// </summary>
    public sealed class BatchCommands
    {
        // 缓存上次批量结果，供 CPF_BATCH_REPORT 使用
        [ThreadStatic]
        private static Framework.Abstractions.Models.BatchApiResult _lastBatchResult;

        // ─── JSON 批量插入 ──────────────────────────────────────────

        [CommandMethod("CPF_BATCH_INSERT_JSON")]
        public void BatchInsertByJson()
        {
            Document doc = Application.DocumentManager.MdiActiveDocument;
            Editor ed = doc.Editor;
            var logger = new EditorLogger(ed);

            PromptStringOptions opts = new PromptStringOptions("\n请输入 JSON 批次配置文件完整路径: ")
            {
                AllowSpaces = true
            };
            PromptResult result = ed.GetString(opts);
            if (result.Status != PromptStatus.OK) return;

            string path = result.StringResult.Trim('"');
            if (!File.Exists(path)) { ed.WriteMessage("\n文件不存在: " + path); return; }

            try
            {
                BatchConfigLoader loader = new BatchConfigLoader();
                var batch = loader.Load(path);
                int pageSize = ConfigCenter.Instance.Config.BatchPageSize;

                BatchInsertService service = new BatchInsertService(logger, pageSize);
                _lastBatchResult = service.BatchInsert(batch);

                PrintBatchSummary(ed, _lastBatchResult);
            }
            catch (Exception ex)
            {
                ed.WriteMessage("\n批量操作异常: " + ex.Message);
                ConfigCenter.Instance.Logger.Error(ex.ToString());
            }
        }

        // ─── CSV 批量插入 ──────────────────────────────────────────

        [CommandMethod("CPF_BATCH_INSERT_CSV")]
        public void BatchInsertByCsv()
        {
            Document doc = Application.DocumentManager.MdiActiveDocument;
            Editor ed = doc.Editor;
            var logger = new EditorLogger(ed);

            PromptStringOptions opts = new PromptStringOptions("\n请输入 CSV 文件完整路径: ")
            {
                AllowSpaces = true
            };
            PromptResult result = ed.GetString(opts);
            if (result.Status != PromptStatus.OK) return;

            string path = result.StringResult.Trim('"');
            if (!File.Exists(path)) { ed.WriteMessage("\n文件不存在: " + path); return; }

            try
            {
                string defaultLayer = ConfigCenter.Instance.Config.DefaultLayer;
                BatchConfigLoader loader = new BatchConfigLoader();
                var batch = loader.LoadFromCsv(path, defaultLayer);
                int pageSize = ConfigCenter.Instance.Config.BatchPageSize;

                BatchInsertService service = new BatchInsertService(logger, pageSize);
                _lastBatchResult = service.BatchInsert(batch);

                PrintBatchSummary(ed, _lastBatchResult);
            }
            catch (Exception ex)
            {
                ed.WriteMessage("\n批量操作异常: " + ex.Message);
                ConfigCenter.Instance.Logger.Error(ex.ToString());
            }
        }

        // ─── 上次批量结果报告 ──────────────────────────────────────

        [CommandMethod("CPF_BATCH_REPORT")]
        public void BatchReport()
        {
            Document doc = Application.DocumentManager.MdiActiveDocument;
            Editor ed = doc.Editor;

            if (_lastBatchResult == null)
            {
                ed.WriteMessage("\n尚未执行过批量操作。");
                return;
            }

            PrintBatchSummary(ed, _lastBatchResult);

            // 列出失败条目
            var failures = _lastBatchResult.Results
                .Select((r, i) => new { Index = i + 1, Result = r })
                .Where(x => !x.Result.Success)
                .ToList();

            if (failures.Count > 0)
            {
                ed.WriteMessage("\n失败条目列表：");
                foreach (var f in failures)
                {
                    ed.WriteMessage($"\n  [{f.Index}] code={f.Result.Code} {f.Result.Message}");
                }
            }
        }

        // ─── 配置中心命令 ──────────────────────────────────────────

        [CommandMethod("CPF_CONFIG_RELOAD")]
        public void ConfigReload()
        {
            Document doc = Application.DocumentManager.MdiActiveDocument;
            Editor ed = doc.Editor;
            ConfigCenter.Instance.Reload();
            ed.WriteMessage("\n配置已重新加载。");
            ConfigCenter.Instance.Logger.Info("手动重载配置。");
        }

        [CommandMethod("CPF_CONFIG_PATH")]
        public void ConfigPath()
        {
            Document doc = Application.DocumentManager.MdiActiveDocument;
            Editor ed = doc.Editor;
            string assemblyDir = Path.GetDirectoryName(typeof(BatchCommands).Assembly.Location) ?? "";
            string configPath = Path.Combine(assemblyDir, "plugin-config.json");
            ed.WriteMessage("\n配置文件路径: " + configPath);
            ed.WriteMessage("\n批次大小: " + ConfigCenter.Instance.Config.BatchPageSize);
            ed.WriteMessage("\n日志目录: " + ConfigCenter.Instance.Config.LogDirectory);
            ed.WriteMessage("\n日志级别: " + ConfigCenter.Instance.Config.LogLevel);
        }

        // ─── 辅助 ──────────────────────────────────────────────────

        private static void PrintBatchSummary(
            Editor ed,
            Framework.Abstractions.Models.BatchApiResult r)
        {
            ed.WriteMessage($"\n========= 批量操作结果 =========");
            ed.WriteMessage($"\n总条数: {r.TotalCount}  成功: {r.SuccessCount}  失败: {r.FailCount}");
            ed.WriteMessage($"\n总耗时: {r.TotalElapsedMs} ms");
            ed.WriteMessage(r.AllSuccess ? "\n状态: 全部成功" : "\n状态: 存在失败，请执行 CPF_BATCH_REPORT 查看详情");
        }
    }
}
