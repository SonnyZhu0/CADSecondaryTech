# CadPlugin.Framework（参数化模块版）

适用于 AutoCAD C# .NET 二次开发的分层框架，包含 Ribbon UI、配置中心、文件日志落盘和批量处理命令。

## 架构分层

```text
CadPlugin.Framework/
├─ build/
├─ samples/
│  ├─ block-config.sample.json      # 单块插入样例
│  ├─ batch-config.sample.json      # JSON 批量插入样例
│  ├─ batch-config.sample.csv       # CSV 批量插入样例
│  └─ plugin-config.sample.json     # 插件全局配置样例
├─ src/
│  ├─ CadPlugin.Framework.Abstractions/
│  │  ├─ Config/PluginConfig.cs           # 插件全局配置模型
│  │  └─ Models/                          # CadEntityConfig / ApiResult / BatchEntityConfig / BatchApiResult
│  ├─ CadPlugin.Framework.Core/
│  │  ├─ Configuration/ConfigCenter.cs    # 配置中心（单例，含热重载）
│  │  ├─ Diagnostics/IPluginLogger.cs     # 日志接口
│  │  ├─ Diagnostics/FileLogger.cs        # 滚动文件日志实现
│  │  ├─ Serialization/JsonConfigLoader.cs
│  │  ├─ Serialization/BatchConfigLoader.cs  # JSON/CSV 批次配置加载
│  │  └─ Validation/
│  ├─ CadPlugin.Framework.AutoCAD/
│  │  ├─ Diagnostics/EditorLogger.cs
│  │  └─ Services/
│  │     ├─ LayerService.cs
│  │     ├─ AttributeService.cs
│  │     ├─ BlockConfigInsertService.cs   # 单块插入
│  │     └─ BatchInsertService.cs         # 批量插入（分页事务）
│  └─ CadPlugin.PluginTemplate/
│     ├─ Commands/TemplateCommands.cs     # 基础命令
│     ├─ Commands/BatchCommands.cs        # 批量 + 配置命令
│     ├─ Ribbon/RibbonBuilder.cs          # Ribbon 选项卡构建
│     └─ PluginEntry.cs                   # 插件入口（初始化配置中心 + Ribbon）
└─ CadPlugin.Framework.sln
```

## 项目说明

| 项目 | 说明 |
|---|---|
| `CadPlugin.Framework.Abstractions` | 模型层，不依赖 AutoCAD 程序集 |
| `CadPlugin.Framework.Core` | 核心逻辑：配置中心、文件日志、JSON/CSV 加载、校验 |
| `CadPlugin.Framework.AutoCAD` | AutoCAD API 适配：图层、属性、单块插入、批量插入 |
| `CadPlugin.PluginTemplate` | 可复制为新插件的起步模板，含 Ribbon 和批量命令 |

## 命令清单

| 命令 | 说明 |
|---|---|
| `CPF_HELLO` | 显示插件信息 |
| `CPF_INSERT_BLOCK_BY_JSON` | 交互式输入 JSON 路径并插入单块 |
| `CPF_INSERT_SAMPLE_BLOCK_JSON` | 使用内置样例 JSON 插块 |
| `CPF_BATCH_INSERT_JSON` | 从 JSON 批次文件批量插入块 |
| `CPF_BATCH_INSERT_CSV` | 从 CSV 文件批量插入块 |
| `CPF_BATCH_REPORT` | 显示上次批量操作的详细结果 |
| `CPF_CONFIG_RELOAD` | 强制重新加载 plugin-config.json |
| `CPF_CONFIG_PATH` | 显示当前配置文件路径和关键参数 |

## Ribbon 选项卡

插件加载后会在 Ribbon 添加"**参数化工具**"选项卡，包含三个面板：

- **基础操作**：JSON 插块 / 示例插块 / 插件信息
- **批量处理**：批量 JSON / 批量 CSV / 批量报告
- **视图工具**：全图缩放 / 窗口缩放

## 使用步骤

1. 将 `build/AutoCAD.Reference.props.example` 复制为 `build/AutoCAD.Reference.props`，设置 `AutoCADSdkDir`
2. 用 Visual Studio 打开 `CadPlugin.Framework.sln` 并编译 `CadPlugin.PluginTemplate`
3. 将 `samples/plugin-config.sample.json` 复制到 DLL 输出目录，重命名为 `plugin-config.json` 按需修改
4. 通过 AutoCAD 的 `NETLOAD` 加载 DLL

## 配置说明

`plugin-config.json` 位于 DLL 同级目录，首次运行时若不存在会自动生成默认版本。

| 字段 | 说明 | 默认值 |
|---|---|---|
| `logDirectory` | 日志输出目录（相对或绝对路径） | `logs` |
| `logRetentionDays` | 日志保留天数 | `30` |
| `logLevel` | 最低级别 Debug/Info/Warn/Error | `Info` |
| `defaultLayer` | 批量操作默认图层 | `0` |
| `batchPageSize` | 每批事务最大条目数 | `50` |
| `hotReload` | 检测文件变更后自动重载 | `false` |

## CSV 格式说明

```csv
blockName,layer,x,y,z,rotation,scaleX,scaleY,scaleZ,attrs
Valve_A,PIPE-EQPM,1000,1000,0,0,1,1,1,TAG=V-101;DN=100;SERVICE=WATER
```

- `attrs` 列：多个属性用 `;` 分隔，格式为 `KEY=VALUE`
- 空行和 `#` 开头行会被跳过
