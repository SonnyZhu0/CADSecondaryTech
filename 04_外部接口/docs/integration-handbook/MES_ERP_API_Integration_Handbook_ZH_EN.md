# MES/ERP API Integration Handbook (ZH/EN)

## 1. 目的 Purpose

中文：本手册用于 MES/ERP 团队对接 CAD External API，覆盖认证、配置、接口调用、返回结构、错误处理与字段导出模板。

English: This handbook is for MES/ERP teams integrating with CAD External API, covering authentication, configuration, endpoint invocation, response schema, error handling, and field export templates.

## 2. 基础信息 Basics

- Base URL: `http://<host>:<port>`
- Auth Header: `X-API-KEY: <Integration.ApiKey>`
- Content-Type: `application/json`
- Time format: ISO-8601 (UTC recommended)

## 3. 配置项映射 Configuration Mapping

| Key | 中文说明 | English Description | Example |
| --- | --- | --- | --- |
| Integration:MesBaseUrl | MES 回调基础地址 | MES callback base URL | http://mes.local/api |
| Integration:ErpBaseUrl | ERP 回调基础地址 | ERP callback base URL | http://erp.local/api |
| Integration:ApiKey | 外部调用认证密钥 | External API key | replace-with-secure-key |
| Integration:RequestTimeoutSeconds | 回调超时秒数 | Callback timeout in seconds | 60 |
| CadExecution:Provider | 默认 CAD 平台 | Default CAD platform | SolidWorks |
| CadExecution:AutoCadApiBaseUrl | AutoCAD 插件服务地址 | AutoCAD plugin host URL | http://localhost:5101 |
| CadExecution:SolidWorksApiBaseUrl | SolidWorks 插件服务地址 | SolidWorks plugin host URL | http://localhost:5201 |
| CadExecution:PluginApiPath | 插件执行路径 | Plugin execution path | /api/plugin/workflow/execute |
| CadExecution:CadApiKeyHeaderName | 插件认证头名 | Plugin auth header name | X-PLUGIN-KEY |
| CadExecution:CadApiKey | 插件认证密钥 | Plugin auth key | replace-with-plugin-key |
| Persistence:ConnectionString | SQL Server 连接串 | SQL Server connection string | Server=localhost;... |
| Persistence:SchemaName | 数据库架构名 | DB schema name | dbo |
| Persistence:TableName | 工作流表名 | Workflow table name | WorkflowRecords |

## 4. 枚举定义 Enum Definitions

### 4.1 workflowType
- 1 = ParametricModeling
- 2 = AutoDrawing
- 3 = BomManagement

### 4.2 status
- 1 = Pending
- 2 = Running
- 3 = Succeeded
- 4 = Failed

## 5. 公共字段 Common Envelope Fields

| Field | Type | 必填 Required | 中文说明 | English Description |
| --- | --- | --- | --- | --- |
| sourceSystem | string | 否 No | 来源系统，默认 MES | Source system, default MES |
| correlationId | string | 否 No | 幂等与追踪 ID，建议全局唯一 | Idempotency/tracking ID, globally unique |
| productCode | string | 否 No | 产品编码 | Product code |
| productRevision | string | 否 No | 产品版本，默认 A | Product revision, default A |
| requestedBy | string | 否 No | 请求发起服务/用户 | Request initiator service/user |
| metadata | object<string,string> | 否 No | 扩展上下文，支持 cadPlatform=autocad/solidworks | Extra context, supports cadPlatform=autocad/solidworks |

## 6. 接口说明 Endpoint Specifications

### 6.1 POST /api/workflows/parametric-modeling

中文：发起参数化建模流程。
English: Start parametric modeling workflow.

必填字段 Required fields:
- templateCode
- outputPartName

示例请求 Example request:
```json
{
  "sourceSystem": "MES",
  "correlationId": "req-20260611-2001",
  "productCode": "CELL-21700",
  "productRevision": "B",
  "requestedBy": "mes-service",
  "metadata": {
    "cadPlatform": "solidworks",
    "plant": "XM01"
  },
  "templateCode": "BATTERY_CELL_TEMPLATE",
  "outputPartName": "CELL_21700_B",
  "parameters": {
    "diameter": "21.2",
    "height": "70.1"
  },
  "generateAssembly": false,
  "publishToPdm": true
}
```

成功返回 Success response (WorkflowStartResponse):
```json
{
  "workflowId": "a6f47d28-cf64-4670-a5aa-9eced6c29f6a",
  "workflowType": 1,
  "status": 3,
  "message": "Workflow succeeded."
}
```

### 6.2 POST /api/workflows/auto-drawing

中文：发起自动出图流程。
English: Start automatic drawing generation workflow.

必填字段 Required fields:
- modelFilePath
- drawingTemplateCode

示例请求 Example request:
```json
{
  "sourceSystem": "MES",
  "correlationId": "req-20260611-2002",
  "productCode": "CELL-21700",
  "productRevision": "B",
  "requestedBy": "mes-service",
  "metadata": {
    "cadPlatform": "solidworks"
  },
  "modelFilePath": "D:/CADWorkspace/CELL_21700_B.sldprt",
  "drawingTemplateCode": "STD_A3",
  "viewCodes": ["Front", "Top", "Section-A"],
  "exportPdf": true,
  "exportDxf": true
}
```

成功返回 Success response (WorkflowStartResponse):
```json
{
  "workflowId": "b6db6dd6-495c-4336-ac0c-21b2e98f4419",
  "workflowType": 2,
  "status": 3,
  "message": "Workflow succeeded."
}
```

### 6.3 POST /api/workflows/bom-management

中文：发起 BOM 管理流程（提取/同步 ERP/导出）。
English: Start BOM management workflow (extract/sync ERP/export).

必填字段 Required fields:
- assemblyFilePath
- bomTemplateCode

示例请求 Example request:
```json
{
  "sourceSystem": "MES",
  "correlationId": "req-20260611-2003",
  "productCode": "PACK-100AH",
  "productRevision": "C",
  "requestedBy": "mes-service",
  "metadata": {
    "cadPlatform": "solidworks"
  },
  "assemblyFilePath": "D:/CADWorkspace/PACK_100AH.sldasm",
  "bomTemplateCode": "BOM_STD_V2",
  "expandAllLevels": true,
  "syncToErp": true,
  "exportExcel": true
}
```

成功返回 Success response (WorkflowStartResponse):
```json
{
  "workflowId": "4edf12c9-e3dc-42b5-9eaf-fbc51be86cd6",
  "workflowType": 3,
  "status": 3,
  "message": "Workflow succeeded."
}
```

### 6.4 GET /api/workflows/{workflowId}

中文：查询工作流持久化记录（生产追溯）。
English: Query persisted workflow record (production traceability).

成功返回 Success response (WorkflowQueryResponse):
```json
{
  "workflowId": "4edf12c9-e3dc-42b5-9eaf-fbc51be86cd6",
  "workflowType": 3,
  "status": 3,
  "createdAt": "2026-06-11T09:30:12.106+00:00",
  "completedAt": "2026-06-11T09:30:35.827+00:00",
  "correlationId": "req-20260611-2003",
  "sourceSystem": "MES",
  "message": "Workflow succeeded.",
  "outputs": {
    "bomCode": "BOM-20260611093035",
    "excelPath": "D:/CADWorkspace/BOM/latest-bom.xlsx",
    "erpSync": "True"
  }
}
```

### 6.5 POST /api/integration/mes/callback
### 6.6 POST /api/integration/erp/callback

中文：回调接收接口，消息体均为 CallbackPayload。
English: Callback receiving endpoints, both consume CallbackPayload.

回调消息体 CallbackPayload:
```json
{
  "workflowId": "4edf12c9-e3dc-42b5-9eaf-fbc51be86cd6",
  "workflowType": 3,
  "status": 3,
  "correlationId": "req-20260611-2003",
  "message": "Workflow succeeded.",
  "outputs": {
    "bomCode": "BOM-20260611093035"
  }
}
```

回调成功返回 Callback success:
```json
{
  "code": "OK",
  "message": "MES callback received."
}
```

ERP callback success:
```json
{
  "code": "OK",
  "message": "ERP callback received."
}
```

## 7. 错误码 Error Codes

| Code | 中文 | English | 建议处理 Recommended Action |
| --- | --- | --- | --- |
| INVALID_REQUEST | 请求字段不完整或非法 | Missing/invalid fields | 修正请求后重试 Retry after payload fix |
| UNAUTHORIZED | 缺少 API Key | Missing API key | 补充认证头 Add auth header |
| FORBIDDEN | API Key 校验失败 | Invalid API key | 校验或轮换密钥 Validate/rotate key |
| NOT_FOUND | 工作流不存在 | Workflow not found | 检查 workflowId Check workflowId |
| WORKFLOW_FAILED | CAD 执行失败 | CAD execution failed | 查询详情并重试 Query details and retry |
| INTEGRATION_TIMEOUT | 集成回调超时 | Integration callback timeout | 退避重试 Retry with backoff |

## 8. 字段表导出格式 Field Export Format

CSV export files (UTF-8) are provided for direct import into MES/ERP integration specs:

- field-export/common_envelope_fields.csv
- field-export/endpoint_fields.csv
- field-export/response_fields.csv

Recommended columns:
- field_name
- field_path
- data_type
- required
- description_zh
- description_en
- example
- endpoint

## 9. 上线前检查 Go-Live Checklist

- API key and plugin key are stored in secret manager.
- SQL Server connection and table access are verified.
- Plugin host endpoints are reachable from API service.
- Callback URLs for MES and ERP are reachable.
- correlationId uniqueness strategy is implemented in caller.
- Retry policy and timeout policy are aligned between MES/ERP and API.
