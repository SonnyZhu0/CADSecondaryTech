# CAD External API

This directory provides an external API service for MES and ERP systems to trigger CAD workflows.

## Projects

- src/Cad.Workflow.Contracts: shared DTOs and workflow contracts
- src/Cad.ExternalApi: ASP.NET Core API for workflow orchestration
- docs/CAD_Workflow_Design.md: workflow design for parametric modeling, auto drawing generation, and BOM management
- docs/Plugin_Adapter_Contract.md: adapter contract for real CAD plugin hosts
- scripts/sql/001_create_workflow_records.sql: SQL Server persistence script
- samples/vbnet/CadApiCaller.vb: VB.NET sample caller

## Main endpoints

- POST /api/workflows/parametric-modeling
- POST /api/workflows/auto-drawing
- POST /api/workflows/bom-management
- GET /api/workflows/{workflowId}
- POST /api/integration/mes/callback
- POST /api/integration/erp/callback

## Complete API Invocation Guide

### 1. Common call requirements

- Auth header: `X-API-KEY: <Integration:ApiKey>`
- Content-Type: `application/json`
- Response format:
	- Success: `200` with typed JSON payload
	- Validation error: `400` with `{ "code": "INVALID_REQUEST", "message": "..." }`
	- Auth error: `401` or `403`
	- Not found: `404` with `{ "code": "NOT_FOUND", "message": "..." }`

### 2. Required runtime configuration

The API behavior depends on these settings in `src/Cad.ExternalApi/appsettings.json`:

- Integration
	- `MesBaseUrl`: callback target for MES
	- `ErpBaseUrl`: callback target for ERP
	- `ApiKey`: external caller key (X-API-KEY)
	- `RequestTimeoutSeconds`: callback timeout
- CadExecution
	- `Provider`: default CAD platform (`AutoCAD` or `SolidWorks`)
	- `AutoCadApiBaseUrl`: AutoCAD plugin host URL
	- `SolidWorksApiBaseUrl`: SolidWorks plugin host URL
	- `PluginApiPath`: plugin execution path (default `/api/plugin/workflow/execute`)
	- `CadApiKeyHeaderName`: plugin auth header
	- `CadApiKey`: plugin auth key
	- `RequestTimeoutSeconds`: CAD execution timeout
	- `WorkspaceRoot`, `EnableDryRun`: execution context
- Persistence
	- `ConnectionString`: SQL Server connection string
	- `SchemaName`, `TableName`: workflow storage table

### 3. Shared request envelope fields

All workflow POST APIs include these common fields:

| Field | Type | Required | Description |
| --- | --- | --- | --- |
| sourceSystem | string | No | Caller source, default `MES` |
| correlationId | string | No | Global idempotency/tracking id, auto-generated if omitted |
| productCode | string | No | Product code |
| productRevision | string | No | Product revision, default `A` |
| requestedBy | string | No | Caller service/user |
| metadata | object<string,string> | No | Extra context, supports `cadPlatform=autocad|solidworks` for per-request routing |

### 4. Enum values in responses

- workflowType
	- `1`: ParametricModeling
	- `2`: AutoDrawing
	- `3`: BomManagement
- status
	- `1`: Pending
	- `2`: Running
	- `3`: Succeeded
	- `4`: Failed

### 5. Endpoint details

#### 5.1 POST /api/workflows/parametric-modeling

Purpose: trigger parametric modeling workflow.

Required business fields:

- `templateCode`
- `outputPartName`

Request example:

```json
{
	"sourceSystem": "MES",
	"correlationId": "req-20260611-1001",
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

Success response (`200`): `WorkflowStartResponse`

```json
{
	"workflowId": "a6f47d28-cf64-4670-a5aa-9eced6c29f6a",
	"workflowType": 1,
	"status": 3,
	"message": "Workflow succeeded."
}
```

Validation error (`400`):

```json
{
	"code": "INVALID_REQUEST",
	"message": "TemplateCode and OutputPartName are required."
}
```

#### 5.2 POST /api/workflows/auto-drawing

Purpose: generate engineering drawing and export package.

Required business fields:

- `modelFilePath`
- `drawingTemplateCode`

Request example:

```json
{
	"sourceSystem": "MES",
	"correlationId": "req-20260611-1002",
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

Success response (`200`): `WorkflowStartResponse`

```json
{
	"workflowId": "b6db6dd6-495c-4336-ac0c-21b2e98f4419",
	"workflowType": 2,
	"status": 3,
	"message": "Workflow succeeded."
}
```

Validation error (`400`):

```json
{
	"code": "INVALID_REQUEST",
	"message": "ModelFilePath and DrawingTemplateCode are required."
}
```

#### 5.3 POST /api/workflows/bom-management

Purpose: extract and process BOM, optionally synchronize to ERP.

Required business fields:

- `assemblyFilePath`
- `bomTemplateCode`

Request example:

```json
{
	"sourceSystem": "MES",
	"correlationId": "req-20260611-1003",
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

Success response (`200`): `WorkflowStartResponse`

```json
{
	"workflowId": "4edf12c9-e3dc-42b5-9eaf-fbc51be86cd6",
	"workflowType": 3,
	"status": 3,
	"message": "Workflow succeeded."
}
```

Validation error (`400`):

```json
{
	"code": "INVALID_REQUEST",
	"message": "AssemblyFilePath and BomTemplateCode are required."
}
```

#### 5.4 GET /api/workflows/{workflowId}

Purpose: query persistent workflow record for audit and traceability.

Path parameter:

- `workflowId`: GUID from workflow start response

Success response (`200`): `WorkflowQueryResponse`

```json
{
	"workflowId": "4edf12c9-e3dc-42b5-9eaf-fbc51be86cd6",
	"workflowType": 3,
	"status": 3,
	"createdAt": "2026-06-11T09:30:12.106+00:00",
	"completedAt": "2026-06-11T09:30:35.827+00:00",
	"correlationId": "req-20260611-1003",
	"sourceSystem": "MES",
	"message": "Workflow succeeded.",
	"outputs": {
		"bomCode": "BOM-20260611093035",
		"excelPath": "D:/CADWorkspace/BOM/latest-bom.xlsx",
		"erpSync": "True"
	}
}
```

Not found (`404`):

```json
{
	"code": "NOT_FOUND",
	"message": "Workflow not found."
}
```

#### 5.5 POST /api/integration/mes/callback

Purpose: receive callback payload from integration flow.

Request body type: `CallbackPayload`

```json
{
	"workflowId": "4edf12c9-e3dc-42b5-9eaf-fbc51be86cd6",
	"workflowType": 3,
	"status": 3,
	"correlationId": "req-20260611-1003",
	"message": "Workflow succeeded.",
	"outputs": {
		"bomCode": "BOM-20260611093035"
	}
}
```

Response (`200`):

```json
{
	"code": "OK",
	"message": "MES callback received."
}
```

#### 5.6 POST /api/integration/erp/callback

Purpose: receive callback payload from integration flow.

Request body type: `CallbackPayload` (same as MES callback).

Response (`200`):

```json
{
	"code": "OK",
	"message": "ERP callback received."
}
```

### 6. cURL sample

```bash
curl -X POST "http://localhost:5000/api/workflows/parametric-modeling" \
	-H "X-API-KEY: replace-with-secure-key" \
	-H "Content-Type: application/json" \
	-d '{
		"sourceSystem":"MES",
		"correlationId":"req-20260611-1001",
		"productCode":"CELL-21700",
		"requestedBy":"mes-service",
		"metadata":{"cadPlatform":"solidworks"},
		"templateCode":"BATTERY_CELL_TEMPLATE",
		"outputPartName":"CELL_21700_B",
		"parameters":{"diameter":"21.2","height":"70.1"},
		"generateAssembly":false,
		"publishToPdm":true
	}'
```

## CAD Adapter Strategy

- ICadExecutionGateway is now routed to real adapters:
	- AutoCadExecutionGateway
	- SolidWorksExecutionGateway
- Routing rule:
	- Default uses `CadExecution:Provider` (`AutoCAD` or `SolidWorks`)
	- Per request override uses `metadata.cadPlatform` (`autocad` or `solidworks`)
- Plugin host contract is defined in docs/Plugin_Adapter_Contract.md.

## SQL Server Persistence

- Workflow records are persisted in SQL Server table `dbo.WorkflowRecords`.
- Table is auto-created on service startup.
- You can also run scripts/sql/001_create_workflow_records.sql manually for controlled deployment.
- Required config is in `src/Cad.ExternalApi/appsettings.json` under `Persistence`.

## Run

1. Open CadExternalInterfaces.sln in Visual Studio.
2. Set startup project to Cad.ExternalApi.
3. Configure src/Cad.ExternalApi/appsettings.json:
	- Integration API key
	- CadExecution endpoints and plugin key
	- Persistence SQL connection string
4. Ensure CAD plugin hosts are running and expose `/api/plugin/workflow/execute`.
5. Run service and call APIs from MES/ERP.
