using System;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.Windows;
using CadPlugin.Framework.Core.Diagnostics;

namespace CadPlugin.PluginTemplate.Ribbon
{
    /// <summary>
    /// 在 AutoCAD Ribbon 中添加"参数化工具"选项卡。
    /// Initialize() 在 PluginEntry.Initialize() 中调用。
    /// </summary>
    public static class RibbonBuilder
    {
        private const string TabId    = "CPF_RIBBON_TAB";
        private const string TabTitle = "参数化工具";

        public static void Build(IPluginLogger logger)
        {
            try
            {
                RibbonControl ribbon = ComponentManager.Ribbon;
                if (ribbon == null) return;

                // 避免重复添加（插件热重载时）
                foreach (RibbonTab existing in ribbon.Tabs)
                {
                    if (existing.Id == TabId) return;
                }

                RibbonTab tab = new RibbonTab { Title = TabTitle, Id = TabId };

                tab.Panels.Add(BuildBasicPanel());
                tab.Panels.Add(BuildBatchPanel());
                tab.Panels.Add(BuildViewPanel());

                ribbon.Tabs.Add(tab);
                tab.IsActive = false;
                logger.Info("Ribbon 选项卡已添加: " + TabTitle);
            }
            catch (Exception ex)
            {
                logger.Warn("Ribbon 添加失败（AutoCAD 可能未完全启动）: " + ex.Message);
            }
        }

        // ─── 面板：基础操作 ─────────────────────────────────────────

        private static RibbonPanel BuildBasicPanel()
        {
            RibbonPanelSource src = new RibbonPanelSource { Title = "基础操作" };

            src.Items.Add(MakeButton(
                id:       "CPF_BTN_INSERT_JSON",
                label:    "JSON 插块",
                tooltip:  "按 JSON 配置文件插入块 (CPF_INSERT_BLOCK_BY_JSON)",
                command:  "CPF_INSERT_BLOCK_BY_JSON "));

            src.Items.Add(MakeButton(
                id:       "CPF_BTN_INSERT_SAMPLE",
                label:    "示例插块",
                tooltip:  "插入内置样例块 (CPF_INSERT_SAMPLE_BLOCK_JSON)",
                command:  "CPF_INSERT_SAMPLE_BLOCK_JSON "));

            src.Items.Add(new RibbonSeparator());

            src.Items.Add(MakeButton(
                id:      "CPF_BTN_HELLO",
                label:   "插件信息",
                tooltip: "显示插件版本信息 (CPF_HELLO)",
                command: "CPF_HELLO "));

            return new RibbonPanel { Source = src };
        }

        // ─── 面板：批量处理 ─────────────────────────────────────────

        private static RibbonPanel BuildBatchPanel()
        {
            RibbonPanelSource src = new RibbonPanelSource { Title = "批量处理" };

            src.Items.Add(MakeButton(
                id:      "CPF_BTN_BATCH_JSON",
                label:   "批量插块\nJSON",
                tooltip: "从 JSON 批次文件批量插入块 (CPF_BATCH_INSERT_JSON)",
                command: "CPF_BATCH_INSERT_JSON "));

            src.Items.Add(MakeButton(
                id:      "CPF_BTN_BATCH_CSV",
                label:   "批量插块\nCSV",
                tooltip: "从 CSV 文件批量插入块 (CPF_BATCH_INSERT_CSV)",
                command: "CPF_BATCH_INSERT_CSV "));

            src.Items.Add(new RibbonSeparator());

            src.Items.Add(MakeButton(
                id:      "CPF_BTN_BATCH_REPORT",
                label:   "批量报告",
                tooltip: "输出上次批量操作报告 (CPF_BATCH_REPORT)",
                command: "CPF_BATCH_REPORT "));

            return new RibbonPanel { Source = src };
        }

        // ─── 面板：视图工具 ─────────────────────────────────────────

        private static RibbonPanel BuildViewPanel()
        {
            RibbonPanelSource src = new RibbonPanelSource { Title = "视图工具" };

            src.Items.Add(MakeButton(
                id:      "CPF_BTN_ZOOM_ALL",
                label:   "全图缩放",
                tooltip: "缩放以显示全部图形 (ZOOM E)",
                command: "_.ZOOM _E "));

            src.Items.Add(MakeButton(
                id:      "CPF_BTN_ZOOM_WIN",
                label:   "窗口缩放",
                tooltip: "窗口缩放到指定区域 (ZOOM W)",
                command: "_.ZOOM _W "));

            return new RibbonPanel { Source = src };
        }

        // ─── 工厂方法 ──────────────────────────────────────────────

        private static RibbonButton MakeButton(string id, string label, string tooltip, string command)
        {
            return new RibbonButton
            {
                Id               = id,
                Text             = label,
                ToolTip          = new RibbonToolTip { Title = label, Content = tooltip },
                ShowText         = true,
                ShowImage        = false,
                Size             = RibbonItemSize.Standard,
                Orientation      = System.Windows.Controls.Orientation.Vertical,
                CommandHandler   = new RibbonCommandHandler(),
                CommandParameter = command
            };
        }
    }

    // ─── RibbonCommandHandler ────────────────────────────────────────

    /// <summary>
    /// 通用 Ribbon 命令处理器：将 CommandParameter 作为 CAD 命令字符串发送到命令行。
    /// </summary>
    internal sealed class RibbonCommandHandler : System.Windows.Input.ICommand
    {
        public bool CanExecute(object parameter) => true;

        public void Execute(object parameter)
        {
            if (parameter is string cmd && !string.IsNullOrWhiteSpace(cmd))
            {
                Document doc = Application.DocumentManager.MdiActiveDocument;
                doc?.SendStringToExecute(cmd, true, false, true);
            }
        }

#pragma warning disable CS0067
        public event EventHandler CanExecuteChanged;
#pragma warning restore CS0067
    }
}
