# CADSecondaryTech
AUTOCAD Secondary Development Technology Application.
CAD二次开发技术栈和API参数配置调用说明。

## 目录

- [CADSecondaryTech](#cadsecondarytech)
  - [目录](#目录)
  - [1. 文档概述](#1-文档概述)
    - [1.1 文档目的](#11-文档目的)
    - [1.2 适用范围](#12-适用范围)
    - [1.3 目标读者](#13-目标读者)
  - [2. 技术栈说明](#2-技术栈说明)
    - [2.1 CAD 二次开发主流技术栈](#21-cad-二次开发主流技术栈)
    - [2.2 推荐技术组合](#22-推荐技术组合)
      - [中小型项目](#中小型项目)
      - [企业级项目](#企业级项目)
    - [2.3 推荐开发环境](#23-推荐开发环境)
      - [2.3.1 AutoCAD 版本与 .NET 版本对照](#231-autocad-版本与-net-版本对照)
      - [2.3.2 IDE 分步配置说明](#232-ide-分步配置说明)
        - [第一步：安装 AutoCAD 与 Visual Studio](#第一步安装-autocad-与-visual-studio)
        - [第二步：创建类库项目](#第二步创建类库项目)
        - [第三步：添加 AutoCAD 程序集引用](#第三步添加-autocad-程序集引用)
        - [第四步：配置 .csproj（推荐使用 SDK 风格项目）](#第四步配置-csproj推荐使用-sdk-风格项目)
        - [第五步：设置调试配置（可选，便于 F5 直接启动 AutoCAD）](#第五步设置调试配置可选便于-f5-直接启动-autocad)
        - [第六步：编译与测试](#第六步编译与测试)
      - [2.3.3 AutoCAD Managed .NET API 程序集完整说明](#233-autocad-managed-net-api-程序集完整说明)
        - [核心程序集一览](#核心程序集一览)
        - [AcMgd.dll — 应用与交互](#acmgddll--应用与交互)
          - [命名空间 `Autodesk.AutoCAD.ApplicationServices`](#命名空间-autodeskautocadapplicationservices)
          - [命名空间 `Autodesk.AutoCAD.EditorInput`](#命名空间-autodeskautocadeditorinput)
        - [AcDbMgd.dll — 数据库与图元](#acdbmgddll--数据库与图元)
          - [命名空间 `Autodesk.AutoCAD.DatabaseServices`](#命名空间-autodeskautocaddatabaseservices)
          - [命名空间 `Autodesk.AutoCAD.Geometry`](#命名空间-autodeskautocadgeometry)
        - [AcCoreMgd.dll — 运行时与命令注册](#accoremgddll--运行时与命令注册)
          - [命名空间 `Autodesk.AutoCAD.Runtime`](#命名空间-autodeskautocadruntime)
        - [AcWindows.dll — UI 面板与 Palette](#acwindowsdll--ui-面板与-palette)
          - [命名空间 `Autodesk.AutoCAD.Windows`](#命名空间-autodeskautocadwindows)
        - [AcCui.dll — Ribbon 与菜单自定义](#accuidll--ribbon-与菜单自定义)
          - [命名空间 `Autodesk.AutoCAD.Customization`](#命名空间-autodeskautocadcustomization)
        - [程序集引用原则总结](#程序集引用原则总结)
  - [3. 系统总体设计](#3-系统总体设计)
    - [3.1 架构目标](#31-架构目标)
    - [3.2 分层架构](#32-分层架构)
    - [3.3 数据流说明](#33-数据流说明)
  - [4. 基于 AutoCAD .NET 的 API 分类说明书](#4-基于-autocad-net-的-api-分类说明书)
    - [4.1 应用与文档管理类](#41-应用与文档管理类)
      - [主要命名空间](#主要命名空间)
      - [常用对象](#常用对象)
      - [典型用途](#典型用途)
      - [示例](#示例)
    - [4.2 数据库与事务管理类](#42-数据库与事务管理类)
      - [主要命名空间](#主要命名空间-1)
      - [常用对象](#常用对象-1)
      - [典型用途](#典型用途-1)
      - [说明](#说明)
      - [示例](#示例-1)
    - [4.3 图形空间与表管理类](#43-图形空间与表管理类)
      - [常用对象](#常用对象-2)
      - [典型用途](#典型用途-2)
      - [示例](#示例-2)
    - [4.4 基础图元类](#44-基础图元类)
      - [常见图元](#常见图元)
      - [典型用途](#典型用途-3)
    - [4.5 块与属性类](#45-块与属性类)
      - [常用对象](#常用对象-3)
      - [典型用途](#典型用途-4)
    - [4.6 图层与样式管理类](#46-图层与样式管理类)
      - [常用对象](#常用对象-4)
      - [典型用途](#典型用途-5)
    - [4.7 标注与注释类](#47-标注与注释类)
      - [常见对象](#常见对象)
      - [典型用途](#典型用途-6)
    - [4.8 几何计算类](#48-几何计算类)
      - [主要命名空间](#主要命名空间-2)
      - [常用对象](#常用对象-5)
      - [典型用途](#典型用途-7)
    - [4.9 交互输入与选择集类](#49-交互输入与选择集类)
      - [常用对象](#常用对象-6)
      - [典型用途](#典型用途-8)
    - [4.10 事件处理类](#410-事件处理类)
      - [常见事件类型](#常见事件类型)
      - [典型用途](#典型用途-9)
  - [5. 参数配置规范](#5-参数配置规范)
    - [5.1 设计目标](#51-设计目标)
    - [5.2 推荐格式](#52-推荐格式)
    - [5.3 JSON 配置总体结构](#53-json-配置总体结构)
    - [5.4 参数字段说明](#54-参数字段说明)
    - [5.5 坐标对象规范](#55-坐标对象规范)
    - [5.6 缩放对象规范](#56-缩放对象规范)
    - [5.7 属性集合规范](#57-属性集合规范)
    - [5.8 参数校验规则](#58-参数校验规则)
      - [基础校验](#基础校验)
      - [业务校验](#业务校验)
      - [版本校验](#版本校验)
  - [6. API 调用规范说明](#6-api-调用规范说明)
    - [6.1 接口命名建议](#61-接口命名建议)
    - [6.2 接口设计原则](#62-接口设计原则)
    - [6.3 标准返回结果结构](#63-标准返回结果结构)
      - [返回字段说明](#返回字段说明)
    - [6.4 错误码建议](#64-错误码建议)
  - [7. C# 数据模型示例](#7-c-数据模型示例)
  - [8. JSON 反序列化示例](#8-json-反序列化示例)
  - [9. AutoCAD .NET 参数化调用 C# 示例](#9-autocad-net-参数化调用-c-示例)
    - [9.1 基础命令入口](#91-基础命令入口)
    - [9.2 图层检查与创建示例](#92-图层检查与创建示例)
    - [9.3 块属性写入示例](#93-块属性写入示例)
    - [9.4 参数校验示例](#94-参数校验示例)
    - [9.5 按 JSON 配置插入块的完整示例](#95-按-json-配置插入块的完整示例)
    - [9.6 命令中调用配置文件示例](#96-命令中调用配置文件示例)
  - [10. JSON 配置示例文件](#10-json-配置示例文件)
  - [11. 推荐目录结构](#11-推荐目录结构)
  - [12. 开发规范建议](#12-开发规范建议)
    - [12.1 事务规范](#121-事务规范)
    - [12.2 命名规范](#122-命名规范)
    - [12.3 日志规范](#123-日志规范)
    - [12.4 异常处理规范](#124-异常处理规范)
    - [12.5 兼容性建议](#125-兼容性建议)
  - [13. 部署说明](#13-部署说明)
    - [13.1 编译输出](#131-编译输出)
    - [13.2 加载方式](#132-加载方式)
    - [13.3 运行步骤](#133-运行步骤)
  - [14. 扩展建议](#14-扩展建议)
  - [15. 总结](#15-总结)

---

## 1. 文档概述

### 1.1 文档目的

本文档用于说明 CAD 二次开发的主流技术栈、基于 AutoCAD .NET 的 API 分类、参数配置规范，以及典型的 C# 调用示例，为 CAD 插件开发、参数化出图、批量处理和业务系统集成提供统一的设计与实施依据。

### 1.2 适用范围

本文档适用于以下场景：

- 基于 AutoCAD 的桌面插件开发
- 参数化绘图与自动出图
- 块、图层、文字、标注等对象的自动化处理
- CAD 与 Excel、JSON、数据库、Web API 的集成
- 企业级 CAD 标准化、模板化和批量化应用开发

### 1.3 目标读者

- CAD 二次开发工程师
- .NET 开发工程师
- 技术负责人 / 架构师
- 项目实施与运维人员
- 编制技术方案、设计说明书、投标文件的人员

---

## 2. 技术栈说明

### 2.1 CAD 二次开发主流技术栈

| 技术 | 语言 | 适用场景 | 优点 | 局限 |
|---|---|---|---|---|
| AutoLISP | LISP | 快速命令开发、批处理 | 简单、轻量、上手快 | 结构化能力弱，不适合大型项目 |
| VBA | VBA | 老项目维护 | 集成方便 | 新项目不推荐，扩展性较弱 |
| .NET API | C# / VB.NET | 主流插件开发、业务系统集成 | 类型安全、开发效率高、生态完善 | 依赖 AutoCAD 版本和 SDK |
| ObjectARX | C++ | 底层扩展、高性能、复杂对象操作 | 性能高、能力强 | 开发复杂、维护成本高 |
| COM Automation | C# / Python / VBA | 外部程序驱动 CAD | 易于与外部系统交互 | 能力和性能通常不如原生 .NET API |
| Python（桥接方式） | Python | 数据处理、批量集成 | 生态丰富、脚本灵活 | 非官方主线插件开发方式 |

### 2.2 推荐技术组合

#### 中小型项目

- AutoCAD .NET API
- C#
- WinForms / WPF
- JSON 配置文件
- Excel / SQLite

#### 企业级项目

- AutoCAD .NET API
- C#
- WPF
- SQL Server / MySQL / SQLite
- JSON / XML 配置中心
- REST API
- 日志框架（Serilog / NLog）
- 分层架构 / 插件化架构

### 2.3 推荐开发环境

| 环境组件 | 说明 |
|---|---|
| AutoCAD 对应版本 | 需与目标插件版本一致，建议安装与用户同版本 |
| Visual Studio | 推荐 Visual Studio 2022（社区版及以上） |
| .NET Framework | 按 AutoCAD SDK 要求选型（见下方版本对照表） |
| AutoCAD Managed .NET API | 随 AutoCAD 安装，核心程序集见下方完整说明 |

#### 2.3.1 AutoCAD 版本与 .NET 版本对照

| AutoCAD 版本 | 推荐 .NET 版本 | 备注 |
|---|---|---|
| AutoCAD 2015~2019 | .NET Framework 4.6 | 老版本项目维护 |
| AutoCAD 2020~2022 | .NET Framework 4.7.2 | 主流稳定选项 |
| AutoCAD 2023~2024 | .NET Framework 4.8 | 当前推荐 |
| AutoCAD 2025+ | .NET 8.0（部分支持） | 请参阅 Autodesk 官方发布说明 |

#### 2.3.2 IDE 分步配置说明

##### 第一步：安装 AutoCAD 与 Visual Studio

1. 安装目标版本 AutoCAD（建议与用户实际部署版本一致）。
2. 安装 Visual Studio 2022（Community / Professional / Enterprise）。
3. 在 VS 安装向导中，确保勾选以下工作负载：
   - `.NET 桌面开发`
   - `ASP.NET 和 Web 开发`（可选，如需 Web API 集成）

##### 第二步：创建类库项目

1. 打开 Visual Studio，选择 **创建新项目 → 类库（.NET Framework）**。
2. 命名工程（如 `MyCADPlugin`），选择与目标 AutoCAD 版本对应的 `.NET Framework` 版本。
3. 项目类型选择 **类库 (.NET Framework)**，输出类型为 `类库（.dll）`。

> ⚠️ 不能选择控制台应用或 WinForms 应用作为插件主工程，必须是类库（Class Library）。

##### 第三步：添加 AutoCAD 程序集引用

1. 打开安装目录（通常为 `C:\Program Files\Autodesk\AutoCAD 20xx\`）。
2. 在 Visual Studio 的"解决方案资源管理器"中，右键项目 → **添加 → 引用 → 浏览**。
3. 选择以下程序集（详见 2.3.3 节）：
   - `AcMgd.dll`
   - `AcDbMgd.dll`
   - `AcCoreMgd.dll`
   - 根据需要添加 `AcWindows.dll`、`AcCui.dll` 等
4. 将每个引用的"复制本地（Copy Local）"属性设置为 **`false`**，防止将 AutoCAD DLL 复制到输出目录。

##### 第四步：配置 .csproj（推荐使用 SDK 风格项目）

在 `.csproj` 中集中管理引用路径，便于多版本切换：

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net48</TargetFramework>
    <AutoCADSdkDir>C:\Program Files\Autodesk\AutoCAD 2024</AutoCADSdkDir>
  </PropertyGroup>

  <ItemGroup>
    <Reference Include="AcMgd">
      <HintPath>$(AutoCADSdkDir)\AcMgd.dll</HintPath>
      <Private>false</Private>
    </Reference>
    <Reference Include="AcDbMgd">
      <HintPath>$(AutoCADSdkDir)\AcDbMgd.dll</HintPath>
      <Private>false</Private>
    </Reference>
    <Reference Include="AcCoreMgd">
      <HintPath>$(AutoCADSdkDir)\AcCoreMgd.dll</HintPath>
      <Private>false</Private>
    </Reference>
  </ItemGroup>
</Project>
```

##### 第五步：设置调试配置（可选，便于 F5 直接启动 AutoCAD）

1. 右键项目 → **属性 → 调试**。
2. 将"启动外部程序"设置为 AutoCAD 可执行文件路径：
   ```
   C:\Program Files\Autodesk\AutoCAD 2024\acad.exe
   ```
3. 在"命令行参数"中填写自动加载配置（可选）：
   ```
   /b load-plugin.scr
   ```
   其中 `load-plugin.scr` 是一个脚本文件，内容为：
   ```
   netload "C:\your\output\path\MyCADPlugin.dll"
   ```

##### 第六步：编译与测试

1. 编译项目（Ctrl+Shift+B），确认无错误，输出目录生成 `.dll`。
2. 启动 AutoCAD。
3. 在 AutoCAD 命令行输入 `NETLOAD`，选择编译输出的 `.dll` 文件。
4. 输入插件中注册的命令名（如 `InsertBlockByJson`）进行测试。

#### 2.3.3 AutoCAD Managed .NET API 程序集完整说明

AutoCAD Managed .NET API 程序集默认位于 AutoCAD 安装目录：

```
C:\Program Files\Autodesk\AutoCAD 20xx\
```

---

##### 核心程序集一览

| 程序集文件名 | 主要命名空间 | 说明 |
|---|---|---|
| `AcMgd.dll` | `Autodesk.AutoCAD.ApplicationServices` / `EditorInput` | 应用程序与用户交互核心 |
| `AcDbMgd.dll` | `Autodesk.AutoCAD.DatabaseServices` / `Geometry` | 图形数据库与图元操作核心 |
| `AcCoreMgd.dll` | `Autodesk.AutoCAD.Runtime` / `Internal` | 命令注册与扩展应用接口 |
| `AcWindows.dll` | `Autodesk.AutoCAD.Windows` | WinForms/WPF 面板与 Palette 支持 |
| `AcCui.dll` | `Autodesk.AutoCAD.Customization` | Ribbon、菜单、工具栏自定义 |
| `AcLayout.dll` | `Autodesk.AutoCAD.Layout` | 布局与视口管理 |
| `AcDynBlocksRes.dll` | `Autodesk.AutoCAD.DynamicBlock` | 动态块参数控制（部分版本） |

---

##### AcMgd.dll — 应用与交互

###### 命名空间 `Autodesk.AutoCAD.ApplicationServices`

| 类型 | 说明 |
|---|---|
| `Application` | AutoCAD 程序入口；通过 `DocumentManager` 访问文档集合 |
| `DocumentCollection` | 所有打开文档的集合 |
| `Document` | 单个图档对象；提供 `Database`、`Editor`、`LockDocument()` 等 |
| `DocumentCollectionEventHandler` | 文档新建/打开/关闭事件类型 |

常用方法与属性：

| 成员 | 类型 | 参数 | 说明 |
|---|---|---|---|
| `Application.DocumentManager` | 属性 | - | 获取文档集合 |
| `Application.MainWindow` | 属性 | - | 获取 AutoCAD 主窗口句柄 |
| `Application.ShowAlertDialog(string)` | 方法 | `message` | 弹出提示对话框 |
| `Application.GetSystemVariable(string)` | 方法 | `variableName` | 读取系统变量 |
| `Application.SetSystemVariable(string, object)` | 方法 | `variableName, value` | 设置系统变量 |
| `DocumentManager.MdiActiveDocument` | 属性 | - | 获取当前活动文档 |
| `DocumentManager.NewDocument(string)` | 方法 | `templatePath` | 新建图档 |
| `DocumentManager.Open(string, bool)` | 方法 | `filePath, readOnly` | 打开图档 |
| `Document.Database` | 属性 | - | 获取图形数据库 |
| `Document.Editor` | 属性 | - | 获取命令行编辑器 |
| `Document.LockDocument()` | 方法 | - | 锁定文档（在非命令线程中必须调用） |

###### 命名空间 `Autodesk.AutoCAD.EditorInput`

| 类型 | 说明 |
|---|---|
| `Editor` | 命令行交互核心；输入、输出、选择集 |
| `PromptPointOptions` | 点输入配置项 |
| `PromptPointResult` | 点输入返回结果 |
| `PromptStringOptions` | 字符串输入配置项 |
| `PromptStringResult` | 字符串输入返回结果 |
| `PromptIntegerOptions` | 整数输入配置项 |
| `PromptDoubleOptions` | 浮点数输入配置项 |
| `PromptEntityOptions` | 单图元选择配置项 |
| `PromptEntityResult` | 单图元选择返回结果 |
| `PromptSelectionOptions` | 选择集配置项 |
| `PromptSelectionResult` | 选择集返回结果 |
| `SelectionSet` | 被选中的图元集合 |
| `SelectionFilter` | 选择过滤器（按类型、图层等过滤） |

常用方法：

| 成员 | 类型 | 参数 | 说明 |
|---|---|---|---|
| `Editor.WriteMessage(string)` | 方法 | `message` | 向命令行输出文本 |
| `Editor.GetPoint(PromptPointOptions)` | 方法 | `options` | 提示用户点选坐标，返回 `PromptPointResult` |
| `Editor.GetString(PromptStringOptions)` | 方法 | `options` | 提示用户输入字符串 |
| `Editor.GetInteger(PromptIntegerOptions)` | 方法 | `options` | 提示用户输入整数 |
| `Editor.GetDouble(PromptDoubleOptions)` | 方法 | `options` | 提示用户输入浮点数 |
| `Editor.GetEntity(PromptEntityOptions)` | 方法 | `options` | 提示用户点选单个图元 |
| `Editor.GetSelection(PromptSelectionOptions)` | 方法 | `options` | 提示用户框选图元集合 |
| `Editor.GetSelection(SelectionFilter)` | 方法 | `filter` | 带过滤条件的批量选择 |
| `Editor.SelectAll(SelectionFilter)` | 方法 | `filter` | 全图选择（可带过滤器） |
| `Editor.Zoom(Extents3d)` | 方法 | `extents` | 缩放到指定范围 |

---

##### AcDbMgd.dll — 数据库与图元

###### 命名空间 `Autodesk.AutoCAD.DatabaseServices`

**事务与数据库核心：**

| 类型 | 说明 |
|---|---|
| `Database` | 图形数据库；含所有表和图元 |
| `Transaction` | 事务对象；`Commit()` 提交，`Abort()` 回滚 |
| `TransactionManager` | 通过 `db.TransactionManager.StartTransaction()` 创建事务 |
| `DBObject` | 所有数据库对象基类；提供 `ObjectId`、`IsDisposed`、`IsErased` |
| `ObjectId` | 对象唯一标识；可在事务中通过 `tr.GetObject(id, mode)` 打开 |
| `OpenMode` | 枚举：`ForRead`（只读）、`ForWrite`（读写）、`ForNotify` |

| 成员 | 类型 | 参数 | 说明 |
|---|---|---|---|
| `Database.BlockTableId` | 属性 | - | 获取块表 ObjectId |
| `Database.LayerTableId` | 属性 | - | 获取图层表 ObjectId |
| `Database.TextStyleTableId` | 属性 | - | 获取文字样式表 ObjectId |
| `Database.DimStyleTableId` | 属性 | - | 获取标注样式表 ObjectId |
| `Database.LinetypeTableId` | 属性 | - | 获取线型表 ObjectId |
| `Database.Clayer` | 属性 | - | 当前图层 ObjectId |
| `Database.Insert(string, Database, bool)` | 方法 | `blockName, srcDb, unifyLayerLinetypeStyles` | 从外部图形数据库导入块定义 |
| `Transaction.GetObject(ObjectId, OpenMode)` | 方法 | `id, mode` | 在事务中打开对象 |
| `Transaction.AddNewlyCreatedDBObject(DBObject, bool)` | 方法 | `obj, add` | 将新建对象加入事务（必须调用） |
| `Transaction.Commit()` | 方法 | - | 提交事务 |
| `Transaction.Abort()` | 方法 | - | 回滚事务 |

**空间与符号表：**

| 类型 | 说明 |
|---|---|
| `BlockTable` | 块表，包含所有块定义、模型空间、图纸空间 |
| `BlockTableRecord` | 块记录；`ModelSpace`、`PaperSpace` 是特殊记录 |
| `LayerTable` | 图层表 |
| `LayerTableRecord` | 单个图层；含颜色、线型、线宽、可见性等属性 |
| `TextStyleTable` | 文字样式表 |
| `TextStyleTableRecord` | 单个文字样式；含字体、高度、宽度比例等 |
| `DimStyleTable` | 标注样式表 |
| `DimStyleTableRecord` | 单个标注样式 |
| `LinetypeTable` | 线型表 |
| `LinetypeTableRecord` | 单个线型定义 |

| 成员 | 类型 | 参数 | 说明 |
|---|---|---|---|
| `BlockTable.Has(string)` | 方法 | `blockName` | 判断块是否存在 |
| `BlockTable[string]` | 索引器 | `blockName` | 按名称获取块记录 ObjectId |
| `BlockTableRecord.ModelSpace` | 静态字段 | - | 模型空间的标准块名 |
| `BlockTableRecord.PaperSpace` | 静态字段 | - | 图纸空间的标准块名 |
| `BlockTableRecord.AppendEntity(Entity)` | 方法 | `entity` | 向空间添加图元 |
| `LayerTableRecord.Name` | 属性 | - | 图层名称 |
| `LayerTableRecord.Color` | 属性 | - | 图层颜色 |
| `LayerTableRecord.LineWeight` | 属性 | - | 图层线宽 |
| `LayerTableRecord.IsOff` | 属性 | - | 是否关闭图层 |
| `LayerTableRecord.IsFrozen` | 属性 | - | 是否冻结图层 |
| `LayerTableRecord.IsLocked` | 属性 | - | 是否锁定图层 |
| `LayerTable.Has(string)` | 方法 | `layerName` | 判断图层是否存在 |

**常用图元类型：**

| 类型 | 说明 | 主要属性/参数 |
|---|---|---|
| `Line` | 直线 | `StartPoint(Point3d)`, `EndPoint(Point3d)` |
| `Circle` | 圆 | `Center(Point3d)`, `Radius(double)` |
| `Arc` | 圆弧 | `Center`, `Radius`, `StartAngle(double)`, `EndAngle(double)` |
| `Polyline` | 轻量多段线 | `AddVertexAt(int, Point2d, double, double, double)` |
| `Polyline2d` | 二维多段线 | 较旧格式，建议用 `Polyline` |
| `Polyline3d` | 三维多段线 | `AppendVertex(Polyline3dVertex)` |
| `DBText` | 单行文字 | `TextString(string)`, `Position(Point3d)`, `Height(double)`, `Rotation(double)` |
| `MText` | 多行文字 | `Contents(string)`, `Location(Point3d)`, `Width(double)`, `TextStyleId` |
| `Ellipse` | 椭圆 | `Center(Point3d)`, `MajorAxis(Vector3d)`, `RadiusRatio(double)` |
| `Spline` | 样条曲线 | `FitPoints(Point3dCollection)`, `KnotsNorms` |
| `Hatch` | 图案填充 | `PatternName(string)`, `PatternScale(double)`, `AppendLoop(HatchLoopTypes, ObjectIdCollection)` |
| `Region` | 面域 | 通过 `Region.CreateFromCurves(DBObjectCollection)` 创建 |
| `BlockReference` | 块参照 | `Position(Point3d)`, `BlockTableRecord(ObjectId)`, `Rotation(double)`, `ScaleFactors(Scale3d)` |
| `AttributeDefinition` | 属性定义 | `Tag(string)`, `TextString(string)`, `Position(Point3d)`, `Constant(bool)` |
| `AttributeReference` | 属性参照 | `Tag(string)`, `TextString(string)`, `SetAttributeFromBlock(attrDef, Matrix3d)` |

**块参照与属性操作：**

| 成员 | 类型 | 参数 | 说明 |
|---|---|---|---|
| `BlockReference.BlockTableRecord` | 属性 | - | 对应块定义的 ObjectId |
| `BlockReference.BlockTransform` | 属性 | - | 块参照的变换矩阵 |
| `BlockReference.AttributeCollection` | 属性 | - | 该实例上挂载的属性集合 |
| `BlockReference.AttributeCollection.AppendAttribute(AttributeReference)` | 方法 | `attrRef` | 添加属性参照 |
| `AttributeReference.SetAttributeFromBlock(AttributeDefinition, Matrix3d)` | 方法 | `attrDef, transform` | 从属性定义和块变换矩阵初始化属性参照 |
| `AttributeReference.TextString` | 属性 | - | 属性值文本 |
| `AttributeReference.Tag` | 属性 | - | 属性标记名称 |

**标注类型：**

| 类型 | 说明 | 主要属性/参数 |
|---|---|---|
| `RotatedDimension` | 线性标注 | `XLine1Point`, `XLine2Point`, `DimLinePoint`, `Rotation` |
| `AlignedDimension` | 对齐标注 | `XLine1Point`, `XLine2Point`, `DimLinePoint` |
| `RadialDimension` | 半径标注 | `Center`, `ChordPoint`, `LeaderLength` |
| `DiametricDimension` | 直径标注 | `ChordPoint`, `FarChordPoint`, `LeaderLength` |
| `ArcDimension` | 弧长标注 | `Center`, `XLine1Point`, `XLine2Point` |
| `OrdinateDimension` | 坐标标注 | `Origin`, `DefiningPoint`, `UseXAxis` |
| `Leader` | 引线 | `AppendVertex(Point3d)`, `HasArrowHead` |
| `MLeader` | 多重引线 | `AddLeaderLine(Point3d)`, `ContentType` |

###### 命名空间 `Autodesk.AutoCAD.Geometry`

| 类型 | 说明 | 主要成员 |
|---|---|---|
| `Point2d` | 二维点 | `X`, `Y`, `DistanceTo(Point2d)`, `Add(Vector2d)` |
| `Point3d` | 三维点 | `X`, `Y`, `Z`, `DistanceTo(Point3d)`, `TransformBy(Matrix3d)` |
| `Vector2d` | 二维向量 | `X`, `Y`, `Length`, `Normalize()`, `DotProduct(Vector2d)` |
| `Vector3d` | 三维向量 | `X`, `Y`, `Z`, `Length`, `Normalize()`, `CrossProduct(Vector3d)` |
| `Matrix3d` | 4×4 变换矩阵 | `Identity`, `Displacement(Vector3d)`, `Rotation(double, Vector3d, Point3d)`, `Scaling(double, Point3d)` |
| `Scale3d` | 三轴缩放 | `Scale3d(double x, double y, double z)`, `X`, `Y`, `Z` |
| `Plane` | 平面 | `Normal(Vector3d)`, `PointOnPlane(Point3d)`, `DistanceTo(Point3d)` |
| `Extents3d` | 包围盒 | `MinPoint(Point3d)`, `MaxPoint(Point3d)`, `AddExtents(Extents3d)` |
| `Curve3d` | 三维曲线基类 | `StartPoint`, `EndPoint`, `GetClosestPointTo(Point3d)` |
| `LineSegment3d` | 线段 | `StartPoint(Point3d)`, `EndPoint(Point3d)`, `Length` |

常用变换示例：

```csharp
// 绕 Z 轴旋转 45 度（弧度），以 origin 为旋转中心
Matrix3d rotMat = Matrix3d.Rotation(Math.PI / 4, Vector3d.ZAxis, origin);

// 平移向量
Matrix3d transMat = Matrix3d.Displacement(new Vector3d(100, 50, 0));

// 等比缩放
Matrix3d scaleMat = Matrix3d.Scaling(2.0, origin);

// 复合变换（先旋转再平移）
Matrix3d combined = transMat.PreMultiplyBy(rotMat);

// 对点应用变换
Point3d newPt = pt.TransformBy(combined);
```

---

##### AcCoreMgd.dll — 运行时与命令注册

###### 命名空间 `Autodesk.AutoCAD.Runtime`

| 类型 | 说明 |
|---|---|
| `CommandMethodAttribute` | 标记一个方法为 AutoCAD 命令，参数为命令名 |
| `IExtensionApplication` | 插件入口接口；`Initialize()` 在加载时调用，`Terminate()` 在卸载时调用 |
| `ExtensionApplicationAttribute` | 程序集级特性，指定实现 `IExtensionApplication` 的类 |
| `RXClass` | 托管对象的运行时类型；可通过 `DBObject.GetRXClass()` 获取 |
| `SystemObjects` | 提供访问 `DatabaseServices.HostApplicationServices` 等底层对象 |

`CommandMethodAttribute` 参数说明：

| 构造函数重载 | 参数 | 说明 |
|---|---|---|
| `[CommandMethod("CMD")]` | `globalName` | 注册全局命令名（英文，不区分大小写） |
| `[CommandMethod("CMD", CommandFlags.Modal)]` | `globalName, flags` | 附加命令行为标志 |

`CommandFlags` 枚举常用值：

| 标志值 | 说明 |
|---|---|
| `Modal` | 默认；命令执行期间阻止其他命令 |
| `Transparent` | 透明命令，可在其他命令执行中调用 |
| `UsePickSet` | 命令启动时使用当前选择集 |
| `Redraw` | 命令完成后自动重生成 |
| `Session` | 允许在会话级别执行（可在文档锁定外执行） |
| `NoUndoMarker` | 不添加撤销标记 |

插件入口接口示例：

```csharp
using Autodesk.AutoCAD.Runtime;

[assembly: ExtensionApplication(typeof(MyPlugin.PluginEntry))]

namespace MyPlugin
{
    public class PluginEntry : IExtensionApplication
    {
        public void Initialize()
        {
            // 插件加载时执行，如注册事件、初始化配置
        }

        public void Terminate()
        {
            // 插件卸载时执行，如释放资源
        }
    }
}
```

---

##### AcWindows.dll — UI 面板与 Palette

###### 命名空间 `Autodesk.AutoCAD.Windows`

| 类型 | 说明 |
|---|---|
| `PaletteSet` | 浮动工具面板集合（类似 Properties 面板的容器） |
| `Palette` | 单个可停靠面板 |
| `ToolTip` | 工具提示 |
| `StyleManager` | 管理 AutoCAD 主题风格（深色/浅色） |

常见用法：

```csharp
PaletteSet paletteSet = new PaletteSet("我的工具面板");
paletteSet.Add("工具", myWpfControl);
paletteSet.Visible = true;
```

---

##### AcCui.dll — Ribbon 与菜单自定义

###### 命名空间 `Autodesk.AutoCAD.Customization`

| 类型 | 说明 |
|---|---|
| `CustomizationSection` | CUI 文件节；根节点 |
| `Workspace` | 工作空间定义 |
| `MenuGroup` | 菜单组 |
| `StringCollection` | 命令字符串集合 |

Ribbon 定制通常通过 CUI 配置文件（`.cuix`）或 `RibbonControl` API（需要 `AcWindows.dll` + `Autodesk.Windows` 引用）实现：

```csharp
using Autodesk.Windows;

RibbonControl ribbon = ComponentManager.Ribbon;
RibbonTab tab = new RibbonTab { Title = "我的插件", Id = "MY_PLUGIN_TAB" };

RibbonPanelSource panelSource = new RibbonPanelSource { Title = "功能面板" };
RibbonPanel panel = new RibbonPanel { Source = panelSource };

RibbonButton btn = new RibbonButton
{
    Text = "插入块",
    CommandHandler = new RibbonCommandHandler(),
    CommandParameter = "InsertBlockByJson ",
    ShowText = true
};
panelSource.Items.Add(btn);
tab.Panels.Add(panel);
ribbon.Tabs.Add(tab);
```

---

##### 程序集引用原则总结

| 原则 | 说明 |
|---|---|
| `Copy Local = false` | AutoCAD 程序集不能随 DLL 输出；必须依赖 AutoCAD 安装目录 |
| 版本锁定 | 程序集版本与目标 AutoCAD 版本绑定，跨版本引用会在运行时报错 |
| 按需引用 | 只引用实际用到的程序集，降低兼容风险 |
| 路径集中配置 | 通过 `.props` 文件管理 SDK 路径，不在 `.csproj` 中硬编码 |
| 适配层封装 | 如需兼容 ZWCAD / BricsCAD，建议封装 CAD API 适配层屏蔽差异 |

---

## 3. 系统总体设计

### 3.1 架构目标

通过“参数配置 + 业务规则 + CAD API 适配层”的方式，实现：

- 图形生成逻辑与参数配置解耦
- 统一接口调用规范
- 提高开发效率和可维护性
- 便于业务扩展和多项目复用

### 3.2 分层架构

```text
┌─────────────────────────────┐
│ 表现层                      │
│ 命令入口 / Ribbon / 菜单 / UI │
└─────────────┬───────────────┘
              │
┌─────────────▼───────────────┐
│ 业务层                      │
│ 参数校验 / 业务规则 / 流程编排 │
└─────────────┬───────────────┘
              │
┌─────────────▼───────────────┐
│ 配置层                      │
│ JSON/XML/Excel/数据库读取    │
└─────────────┬───────────────┘
              │
┌─────────────▼───────────────┐
│ CAD API 适配层              │
│ 图元创建 / 块操作 / 属性写入  │
└─────────────┬───────────────┘
              │
┌─────────────▼───────────────┐
│ AutoCAD 运行环境            │
│ Database / Editor / Document │
└─────────────────────────────┘
```

### 3.3 数据流说明

```text
配置文件/数据库参数
        ↓
配置对象反序列化
        ↓
参数合法性校验
        ↓
业务规则处理
        ↓
调用 AutoCAD .NET API
        ↓
创建/修改图元对象
        ↓
输出日志与结果
```

---

## 4. 基于 AutoCAD .NET 的 API 分类说明书

### 4.1 应用与文档管理类

用于访问当前 CAD 应用、活动文档、命令行输出和多文档环境。

#### 主要命名空间

- `Autodesk.AutoCAD.ApplicationServices`
- `Autodesk.AutoCAD.EditorInput`

#### 常用对象

| 类型 | 说明 |
|---|---|
| `Application` | AutoCAD 应用程序入口 |
| `DocumentManager` | 文档管理器 |
| `Document` | 当前图档对象 |
| `Editor` | 命令行交互、输入输出、选择 |

#### 典型用途

- 获取当前活动文档
- 向命令行输出信息
- 获取用户输入点、字符串、选择集
- 处理文档切换和文档事件

#### 示例

```csharp
Document doc = Application.DocumentManager.MdiActiveDocument;
Editor ed = doc.Editor;
ed.WriteMessage("\n命令执行开始...");
```

### 4.2 数据库与事务管理类

用于读写图形数据库对象，是 AutoCAD .NET API 的核心机制。

#### 主要命名空间

- `Autodesk.AutoCAD.DatabaseServices`

#### 常用对象

| 类型 | 说明 |
|---|---|
| `Database` | 图形数据库 |
| `Transaction` | 事务对象 |
| `TransactionManager` | 事务管理器 |
| `DBObject` | 数据库对象基类 |
| `ObjectId` | 对象唯一标识 |

#### 典型用途

- 打开表对象
- 读写图元
- 管理新增对象
- 提交或回滚操作

#### 说明

所有对图形数据库的修改通常都需要放在事务中完成。

#### 示例

```csharp
Database db = doc.Database;

using (Transaction tr = db.TransactionManager.StartTransaction())
{
    // 数据库读写操作
    tr.Commit();
}
```

### 4.3 图形空间与表管理类

用于访问模型空间、图纸空间及各种符号表。

#### 常用对象

| 类型 | 说明 |
|---|---|
| `BlockTable` | 块表 |
| `BlockTableRecord` | 块记录，可表示模型空间/图纸空间/块定义 |
| `LayerTable` | 图层表 |
| `TextStyleTable` | 文字样式表 |
| `DimStyleTable` | 标注样式表 |
| `LinetypeTable` | 线型表 |

#### 典型用途

- 获取模型空间
- 新建或查找图层
- 检查块是否存在
- 获取样式定义

#### 示例

```csharp
BlockTable bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
BlockTableRecord ms =
    (BlockTableRecord)tr.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite);
```

### 4.4 基础图元类

用于创建和修改常见二维/三维几何对象。

#### 常见图元

| 类型 | 说明 |
|---|---|
| `Line` | 直线 |
| `Circle` | 圆 |
| `Arc` | 圆弧 |
| `Polyline` | 多段线 |
| `DBText` | 单行文字 |
| `MText` | 多行文字 |
| `Ellipse` | 椭圆 |
| `Spline` | 样条 |
| `Hatch` | 填充 |
| `Point` | 点 |

#### 典型用途

- 自动绘制几何图形
- 生成辅助线、轴线、设备轮廓
- 创建说明文字和标记

### 4.5 块与属性类

用于块定义、块插入和属性读写，是参数化设计中最常用的一类。

#### 常用对象

| 类型 | 说明 |
|---|---|
| `BlockReference` | 块参照 |
| `AttributeDefinition` | 属性定义 |
| `AttributeReference` | 属性参照 |
| `BlockTableRecord` | 块定义记录 |

#### 典型用途

- 插入标准图块
- 修改块属性值
- 按业务数据批量生成设备/构件图元
- 动态块参数扩展处理

### 4.6 图层与样式管理类

用于图层、文字样式、标注样式等标准化控制。

#### 常用对象

| 类型 | 说明 |
|---|---|
| `LayerTableRecord` | 图层定义 |
| `TextStyleTableRecord` | 文字样式定义 |
| `DimStyleTableRecord` | 标注样式定义 |
| `LinetypeTableRecord` | 线型定义 |

#### 典型用途

- 自动创建标准图层
- 设置图层颜色、线型、线宽
- 统一文字与标注风格
- 规范化出图标准

### 4.7 标注与注释类

用于尺寸标注、引线、注释说明等。

#### 常见对象

| 类型 | 说明 |
|---|---|
| `RotatedDimension` | 线性标注 |
| `AlignedDimension` | 对齐标注 |
| `RadialDimension` | 半径标注 |
| `DiametricDimension` | 直径标注 |
| `Leader` / `MLeader` | 引线 / 多重引线 |

#### 典型用途

- 自动尺寸标注
- 自动生成注释引线
- 工程图批量标识

### 4.8 几何计算类

用于点、向量、矩阵、坐标变换等数学处理。

#### 主要命名空间

- `Autodesk.AutoCAD.Geometry`

#### 常用对象

| 类型 | 说明 |
|---|---|
| `Point2d` / `Point3d` | 二维/三维点 |
| `Vector2d` / `Vector3d` | 向量 |
| `Matrix3d` | 变换矩阵 |
| `Scale3d` | 缩放参数 |
| `Plane` | 平面 |

#### 典型用途

- 坐标计算
- 旋转、平移、缩放
- 图元定位
- 几何关系计算

### 4.9 交互输入与选择集类

用于用户输入、点选、框选和对象过滤。

#### 常用对象

| 类型 | 说明 |
|---|---|
| `PromptPointOptions` | 点输入选项 |
| `PromptStringOptions` | 字符串输入选项 |
| `PromptEntityOptions` | 单对象选择选项 |
| `PromptSelectionOptions` | 选择集选项 |
| `SelectionSet` | 选择集 |

#### 典型用途

- 选择图元
- 获取插入点
- 输入参数
- 交互式命令开发

### 4.10 事件处理类

用于监听文档、数据库、命令和对象的生命周期事件。

#### 常见事件类型

- 文档打开/关闭
- 图纸保存
- 命令开始/结束
- 对象添加/修改/删除

#### 典型用途

- 自动执行标准化检查
- 图纸保存前校验
- 自动记录操作日志
- 命令后处理

---

## 5. 参数配置规范

### 5.1 设计目标

参数配置规范用于描述 CAD 业务对象的绘制规则和调用参数，要求：

- 可读性强
- 易扩展
- 支持默认值
- 支持业务校验
- 支持与 UI、数据库、Web API 对接

### 5.2 推荐格式

推荐使用 JSON 作为参数配置格式，原因如下：

- 结构清晰
- 易于序列化/反序列化
- 适合前后端、桌面程序、服务端统一交互
- 便于版本管理和模板化

### 5.3 JSON 配置总体结构

```json
{
  "version": "1.0",
  "drawingUnit": "mm",
  "targetSpace": "ModelSpace",
  "entityType": "BlockReference",
  "layer": "EQUIP",
  "blockName": "PUMP_A",
  "insertPoint": {
    "x": 1000.0,
    "y": 2000.0,
    "z": 0.0
  },
  "scale": {
    "x": 1.0,
    "y": 1.0,
    "z": 1.0
  },
  "rotation": 0.0,
  "attributes": {
    "TAG": "P-101",
    "POWER": "5.5kW",
    "FLOW": "120m3/h"
  },
  "style": {
    "colorIndex": 256,
    "linetype": "ByLayer"
  },
  "metadata": {
    "source": "ERP",
    "operator": "admin",
    "timestamp": "2026-06-02T10:00:00"
  }
}
```

### 5.4 参数字段说明

| 字段名 | 类型 | 必填 | 默认值 | 说明 |
|---|---|---:|---|---|
| `version` | string | 是 | - | 配置版本号 |
| `drawingUnit` | string | 否 | `mm` | 绘图单位 |
| `targetSpace` | string | 否 | `ModelSpace` | 目标空间 |
| `entityType` | string | 是 | - | 实体类型，如 `BlockReference` |
| `layer` | string | 否 | `0` | 目标图层 |
| `blockName` | string | 条件必填 | - | 当实体为块时必填 |
| `insertPoint` | object | 是 | - | 插入点坐标 |
| `scale` | object | 否 | `{x:1,y:1,z:1}` | 缩放参数 |
| `rotation` | number | 否 | `0` | 旋转角 |
| `attributes` | object | 否 | `{}` | 块属性键值集合 |
| `style` | object | 否 | - | 样式参数 |
| `metadata` | object | 否 | - | 扩展元数据 |

### 5.5 坐标对象规范

```json
{
  "x": 1000.0,
  "y": 2000.0,
  "z": 0.0
}
```

说明：

- `x`：X 坐标
- `y`：Y 坐标
- `z`：Z 坐标，二维绘图时可默认为 `0`

### 5.6 缩放对象规范

```json
{
  "x": 1.0,
  "y": 1.0,
  "z": 1.0
}
```

说明：

- 当需要统一缩放时，三个值建议一致
- 若使用动态块或特殊比例控制，可按轴单独指定

### 5.7 属性集合规范

```json
{
  "TAG": "P-101",
  "POWER": "5.5kW",
  "FLOW": "120m3/h"
}
```

说明：

- Key 对应块属性 Tag
- Value 对应待写入属性值
- Tag 建议统一大写，避免大小写不一致

### 5.8 参数校验规则

#### 基础校验

- `entityType` 不可为空
- `insertPoint` 必须存在
- 坐标值必须为数字
- `rotation` 必须为数字
- `scale.x/y/z` 必须大于 0

#### 业务校验

- `entityType = BlockReference` 时，`blockName` 必填
- `layer` 不存在时可自动创建，或按系统策略报错
- `attributes` 中的键应与块定义中的属性 Tag 对应

#### 版本校验

- 建议加入 `version` 字段
- 不同版本配置结构变更时，通过版本号进行兼容处理

---

## 6. API 调用规范说明

### 6.1 接口命名建议

推荐使用统一命名风格：

- `CreateLineByConfig`
- `CreateBlockByConfig`
- `EnsureLayerExists`
- `WriteBlockAttributes`
- `BatchInsertBlocks`
- `ImportEntitiesFromJson`

### 6.2 接口设计原则

- 输入输出清晰
- 参数对象化
- 支持异常捕获
- 支持日志记录
- 支持事务控制
- 支持扩展字段

### 6.3 标准返回结果结构

```json
{
  "success": true,
  "code": 0,
  "message": "Block inserted successfully",
  "entityId": "4A32",
  "elapsedMs": 35
}
```

#### 返回字段说明

| 字段 | 类型 | 说明 |
|---|---|---|
| `success` | bool | 是否成功 |
| `code` | int | 业务状态码 |
| `message` | string | 结果说明 |
| `entityId` | string | 创建对象 ID |
| `elapsedMs` | int | 执行耗时（毫秒） |

### 6.4 错误码建议

| 错误码 | 说明 |
|---:|---|
| 0 | 成功 |
| 1001 | 参数为空 |
| 1002 | 参数格式错误 |
| 1003 | 图层不存在且创建失败 |
| 1004 | 块定义不存在 |
| 1005 | 属性写入失败 |
| 1006 | 事务提交失败 |
| 9999 | 未知异常 |

---

## 7. C# 数据模型示例

```csharp
using System;
using System.Collections.Generic;

namespace CadPlugin.Config
{
    public class CadPointConfig
    {
        public double X { get; set; }
        public double Y { get; set; }
        public double Z { get; set; } = 0.0;
    }

    public class CadScaleConfig
    {
        public double X { get; set; } = 1.0;
        public double Y { get; set; } = 1.0;
        public double Z { get; set; } = 1.0;
    }

    public class CadStyleConfig
    {
        public short ColorIndex { get; set; } = 256;
        public string Linetype { get; set; } = "ByLayer";
    }

    public class CadEntityConfig
    {
        public string Version { get; set; } = "1.0";
        public string DrawingUnit { get; set; } = "mm";
        public string TargetSpace { get; set; } = "ModelSpace";
        public string EntityType { get; set; }
        public string Layer { get; set; } = "0";
        public string BlockName { get; set; }
        public CadPointConfig InsertPoint { get; set; }
        public CadScaleConfig Scale { get; set; } = new CadScaleConfig();
        public double Rotation { get; set; } = 0.0;
        public Dictionary<string, string> Attributes { get; set; } = new Dictionary<string, string>();
        public CadStyleConfig Style { get; set; } = new CadStyleConfig();
        public Dictionary<string, string> Metadata { get; set; } = new Dictionary<string, string>();
    }

    public class ApiResult
    {
        public bool Success { get; set; }
        public int Code { get; set; }
        public string Message { get; set; }
        public string EntityId { get; set; }
        public long ElapsedMs { get; set; }
    }
}
```

---

## 8. JSON 反序列化示例

以 `System.Text.Json` 为例：

```csharp
using System.Text.Json;
using CadPlugin.Config;

string json = System.IO.File.ReadAllText(@"C:\Temp\block-config.json");
CadEntityConfig config = JsonSerializer.Deserialize<CadEntityConfig>(json);
```

如需兼容旧框架，也可使用 `Newtonsoft.Json`。

---

## 9. AutoCAD .NET 参数化调用 C# 示例

### 9.1 基础命令入口

```csharp
using Autodesk.AutoCAD.Runtime;

namespace CadPlugin.Commands
{
    public class CommandEntry
    {
        [CommandMethod("InsertBlockByJson")]
        public void InsertBlockByJson()
        {
            // 在此调用配置读取与绘图逻辑
        }
    }
}
```

### 9.2 图层检查与创建示例

```csharp
using Autodesk.AutoCAD.Colors;
using Autodesk.AutoCAD.DatabaseServices;

public static class LayerHelper
{
    public static void EnsureLayerExists(Database db, Transaction tr, string layerName)
    {
        LayerTable layerTable = (LayerTable)tr.GetObject(db.LayerTableId, OpenMode.ForRead);

        if (layerTable.Has(layerName))
            return;

        layerTable.UpgradeOpen();

        LayerTableRecord layer = new LayerTableRecord
        {
            Name = layerName,
            Color = Color.FromColorIndex(ColorMethod.ByAci, 7)
        };

        layerTable.Add(layer);
        tr.AddNewlyCreatedDBObject(layer, true);
    }
}
```

### 9.3 块属性写入示例

```csharp
using System.Collections.Generic;
using Autodesk.AutoCAD.DatabaseServices;

public static class AttributeHelper
{
    public static void WriteBlockAttributes(
        BlockReference blockRef,
        Transaction tr,
        Dictionary<string, string> attributes)
    {
        if (attributes == null || attributes.Count == 0)
            return;

        BlockTableRecord blockDef = (BlockTableRecord)tr.GetObject(blockRef.BlockTableRecord, OpenMode.ForRead);

        foreach (ObjectId id in blockDef)
        {
            DBObject obj = tr.GetObject(id, OpenMode.ForRead);
            if (obj is AttributeDefinition attrDef && !attrDef.Constant)
            {
                AttributeReference attrRef = new AttributeReference();
                attrRef.SetAttributeFromBlock(attrDef, blockRef.BlockTransform);

                string tag = attrDef.Tag?.ToUpperInvariant();
                if (!string.IsNullOrWhiteSpace(tag) && attributes.ContainsKey(tag))
                {
                    attrRef.TextString = attributes[tag];
                }

                blockRef.AttributeCollection.AppendAttribute(attrRef);
                tr.AddNewlyCreatedDBObject(attrRef, true);
            }
        }
    }
}
```

### 9.4 参数校验示例

```csharp
using System;
using CadPlugin.Config;

public static class ConfigValidator
{
    public static void Validate(CadEntityConfig config)
    {
        if (config == null)
            throw new ArgumentNullException(nameof(config), "配置对象不能为空");

        if (string.IsNullOrWhiteSpace(config.EntityType))
            throw new ArgumentException("EntityType 不能为空");

        if (config.InsertPoint == null)
            throw new ArgumentException("InsertPoint 不能为空");

        if (config.Scale == null)
            throw new ArgumentException("Scale 不能为空");

        if (config.Scale.X <= 0 || config.Scale.Y <= 0 || config.Scale.Z <= 0)
            throw new ArgumentException("Scale 必须大于 0");

        if (string.Equals(config.EntityType, "BlockReference", StringComparison.OrdinalIgnoreCase) &&
            string.IsNullOrWhiteSpace(config.BlockName))
        {
            throw new ArgumentException("当 EntityType 为 BlockReference 时，BlockName 必填");
        }
    }
}
```

### 9.5 按 JSON 配置插入块的完整示例

```csharp
using System;
using System.Diagnostics;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using CadPlugin.Config;

public static class CadEntityService
{
    public static ApiResult CreateBlockByConfig(CadEntityConfig config)
    {
        Stopwatch sw = Stopwatch.StartNew();

        try
        {
            ConfigValidator.Validate(config);

            Document doc = Application.DocumentManager.MdiActiveDocument;
            Database db = doc.Database;

            using (DocumentLock docLock = doc.LockDocument())
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                LayerHelper.EnsureLayerExists(db, tr, config.Layer);

                BlockTable bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
                if (!bt.Has(config.BlockName))
                {
                    return new ApiResult
                    {
                        Success = false,
                        Code = 1004,
                        Message = $"块定义不存在: {config.BlockName}",
                        ElapsedMs = sw.ElapsedMilliseconds
                    };
                }

                ObjectId spaceId = bt[BlockTableRecord.ModelSpace];
                BlockTableRecord space =
                    (BlockTableRecord)tr.GetObject(spaceId, OpenMode.ForWrite);

                Point3d insertPoint = new Point3d(
                    config.InsertPoint.X,
                    config.InsertPoint.Y,
                    config.InsertPoint.Z);

                BlockReference br = new BlockReference(insertPoint, bt[config.BlockName])
                {
                    Layer = config.Layer,
                    Rotation = config.Rotation,
                    ScaleFactors = new Scale3d(
                        config.Scale.X,
                        config.Scale.Y,
                        config.Scale.Z)
                };

                space.AppendEntity(br);
                tr.AddNewlyCreatedDBObject(br, true);

                AttributeHelper.WriteBlockAttributes(br, tr, config.Attributes);

                tr.Commit();

                return new ApiResult
                {
                    Success = true,
                    Code = 0,
                    Message = "块插入成功",
                    EntityId = br.ObjectId.ToString(),
                    ElapsedMs = sw.ElapsedMilliseconds
                };
            }
        }
        catch (ArgumentNullException ex)
        {
            return new ApiResult
            {
                Success = false,
                Code = 1001,
                Message = ex.Message,
                ElapsedMs = sw.ElapsedMilliseconds
            };
        }
        catch (ArgumentException ex)
        {
            return new ApiResult
            {
                Success = false,
                Code = 1002,
                Message = ex.Message,
                ElapsedMs = sw.ElapsedMilliseconds
            };
        }
        catch (Exception ex)
        {
            return new ApiResult
            {
                Success = false,
                Code = 9999,
                Message = ex.Message,
                ElapsedMs = sw.ElapsedMilliseconds
            };
        }
    }
}
```

### 9.6 命令中调用配置文件示例

```csharp
using System.IO;
using System.Text.Json;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.Runtime;
using CadPlugin.Config;

namespace CadPlugin.Commands
{
    public class CommandEntry
    {
        [CommandMethod("InsertBlockByJson")]
        public void InsertBlockByJson()
        {
            Document doc = Application.DocumentManager.MdiActiveDocument;
            var ed = doc.Editor;

            string jsonPath = @"C:\Temp\block-config.json";

            if (!File.Exists(jsonPath))
            {
                ed.WriteMessage($"\n配置文件不存在: {jsonPath}");
                return;
            }

            string json = File.ReadAllText(jsonPath);
            CadEntityConfig config = JsonSerializer.Deserialize<CadEntityConfig>(json);

            ApiResult result = CadEntityService.CreateBlockByConfig(config);
            ed.WriteMessage($"\n执行结果: {result.Message}");
        }
    }
}
```

---

## 10. JSON 配置示例文件

```json
{
  "version": "1.0",
  "drawingUnit": "mm",
  "targetSpace": "ModelSpace",
  "entityType": "BlockReference",
  "layer": "PIPE-EQPM",
  "blockName": "Valve_A",
  "insertPoint": {
    "x": 1200.0,
    "y": 850.0,
    "z": 0.0
  },
  "scale": {
    "x": 1.0,
    "y": 1.0,
    "z": 1.0
  },
  "rotation": 0.0,
  "attributes": {
    "TAG": "V-101",
    "DN": "100",
    "SERVICE": "WATER"
  },
  "style": {
    "colorIndex": 256,
    "linetype": "ByLayer"
  },
  "metadata": {
    "source": "PDM",
    "operator": "designer01",
    "timestamp": "2026-06-02T10:00:00"
  }
}
```

---

## 11. 推荐目录结构

```text
CadPluginSolution/
├─ CadPlugin.Commands/
│  └─ CommandEntry.cs
├─ CadPlugin.Config/
│  ├─ CadEntityConfig.cs
│  └─ ApiResult.cs
├─ CadPlugin.Services/
│  ├─ CadEntityService.cs
│  ├─ LayerHelper.cs
│  ├─ AttributeHelper.cs
│  └─ ConfigValidator.cs
├─ Config/
│  └─ block-config.json
└─ README.md
```

---

## 12. 开发规范建议

### 12.1 事务规范

- 所有数据库写操作必须放入事务中
- 所有新增对象必须调用 `AddNewlyCreatedDBObject`
- 异常时由事务自动回滚，避免脏数据

### 12.2 命名规范

- 图层名称、块名称、属性 Tag 建议标准化
- 命令名建议统一前缀，避免冲突
- 配置字段命名建议统一英文小驼峰或大驼峰

### 12.3 日志规范

建议记录以下内容：

- 命令名称
- 配置来源
- 执行时间
- 成功/失败状态
- 异常堆栈
- 生成对象数量与对象 ID

### 12.4 异常处理规范

- 参数异常单独处理
- CAD API 调用异常统一兜底
- 对用户输出友好提示
- 对日志保留详细异常信息

### 12.5 兼容性建议

- 不同 AutoCAD 版本对应不同 .NET/SDK 依赖
- 发布前需验证目标 CAD 版本
- 若考虑兼容 ZWCAD / GstarCAD / BricsCAD，建议封装 API 适配层

---

## 13. 部署说明

### 13.1 编译输出

编译生成 `.dll` 插件程序集。

### 13.2 加载方式

可通过以下方式加载：

- AutoCAD 命令 `NETLOAD`
- 启动组加载
- 企业部署脚本自动加载

### 13.3 运行步骤

1. 启动 AutoCAD
2. 加载插件 DLL
3. 执行自定义命令，如 `InsertBlockByJson`
4. 插件读取 JSON 配置
5. 完成绘制和属性写入

---

## 14. 扩展建议

在当前文档基础上，可继续扩展以下能力：

- 批量读取 Excel 生成图元
- 图框与标题栏自动填写
- 批量导出 PDF / DXF
- 动态块参数控制
- 图层标准自动检查
- 与 ERP / PDM / PLM / MES 的接口集成
- 参数配置在线化、数据库化、服务化

---

## 15. 总结

本文档给出了 CAD 二次开发的正式说明框架，重点包括：

- CAD 二次开发技术栈说明
- 基于 AutoCAD .NET 的 API 分类说明
- 参数配置 JSON 规范
- 参数化调用的 C# 实现示例
- 开发、部署和扩展建议

推荐在实际项目中采用以下组合：

- **C# + AutoCAD .NET API**
- **JSON 参数配置**
- **分层架构**
- **统一异常与日志机制**
- **标准化图层/块/属性命名体系**

这样能够较好地支持参数化绘图、标准化出图和企业级系统集成。