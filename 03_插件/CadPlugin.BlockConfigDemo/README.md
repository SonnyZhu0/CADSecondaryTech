# CadPlugin.BlockConfigDemo

`CadPlugin.BlockConfigDemo` 是根据 `CAD二次开发技术栈和API参数配置调用说明.md` 中的示例独立实现的 AutoCAD 插件工程。

## 实现目标

- 提供独立的 AutoCAD .NET 插件项目
- 按 JSON 配置插入块
- 自动校验参数
- 自动创建图层
- 自动写入块属性
- 返回统一执行结果

## 命令

- `InsertBlockByJson`
  - 手动输入 JSON 文件路径并执行
- `InsertBlockBySampleJson`
  - 使用项目自带样例配置执行

## 构建前准备

1. 将 `build/AutoCAD.Reference.props.example` 复制为 `build/AutoCAD.Reference.props`
2. 设置 `AutoCADSdkDir`
3. 用 Visual Studio 打开解决方案并编译
4. 通过 AutoCAD 的 `NETLOAD` 加载 DLL
