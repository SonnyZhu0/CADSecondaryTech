# CAD 插件工程目录

本目录包含两套可直接落地的 AutoCAD .NET 插件工程资源：

- `CadPluginFramework`：可复用的插件开发框架，适合作为后续项目模板。
- `CadBlockByJsonDemo`：基于框架分层思想独立实现的示例工程，对应说明文档中的“按 JSON 配置插入块”案例。

## 目录说明

```text
03_插件/
├─ CadPluginFramework/         # 可复用框架方案
├─ CadBlockByJsonDemo/         # 独立示例工程
└─ README.md
```

## 适用说明

- 目标平台：AutoCAD .NET 插件开发
- 建议语言：C#
- 建议框架：.NET Framework 4.8
- 依赖程序集：`AcMgd.dll`、`AcDbMgd.dll`、`AcCoreMgd.dll`

## 构建前准备

1. 安装对应版本的 AutoCAD 与 Visual Studio。
2. 在每个方案的 `build/AutoCAD.props` 中设置 `AutoCADSdkDir`。
3. 用 Visual Studio 打开 `.sln`，恢复并编译。

## 说明

当前工作区未检测到可用 `dotnet` SDK，因此本次交付以源码、解决方案、项目文件和构建说明为主，未在本机执行编译验证。
