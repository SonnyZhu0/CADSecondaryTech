# CAD External API Workflow Design for MES and ERP

## 1. Scope

This document defines the workflow integration model between external systems (MES and ERP) and CAD automation APIs.

- Parametric modeling workflow design
- Auto drawing workflow design
- BOM management workflow design

## 2. System Architecture

```mermaid
flowchart LR
    MES[MES System] -->|REST API| API[CAD External API Service]
    ERP[ERP System] -->|REST API| API
    API --> ORCH[Workflow Orchestrator]
    ORCH --> CAD[CAD Execution Adapter]
    CAD --> SW[SolidWorks or AutoCAD Plugin Layer]
    ORCH --> CALLBACK[Callback Notifier]
    CALLBACK --> MES
    CALLBACK --> ERP
```

## 3. Common API Rules

- Authentication: `X-API-KEY` header is required.
- Idempotency: `correlationId` must be globally unique per business request.
- Response mode: start API returns immediate workflow ticket; result is queryable with workflowId.
- Retry strategy: caller retries only for HTTP 5xx and timeout, max 3 attempts with exponential backoff.

### 3.1 Common request envelope

```json
{
  "sourceSystem": "MES",
  "correlationId": "8f4c8d2159514bb8a2f57fe6a0123456",
  "productCode": "CELL-21700",
  "productRevision": "B",
  "requestedBy": "mes-service",
  "metadata": {
    "plant": "XM01",
    "line": "PACK-LINE-02"
  }
}
```

### 3.2 Common callback payload

```json
{
  "workflowId": "01e3f1df-5ea0-4dd4-9e18-8ea2adfa71aa",
  "workflowType": 1,
  "status": 3,
  "correlationId": "8f4c8d2159514bb8a2f57fe6a0123456",
  "message": "Workflow succeeded.",
  "outputs": {
    "nativeModelPath": "D:/CADWorkspace/CELL_21700_B.sldprt"
  }
}
```

## 4. Parametric Modeling Workflow Design

### 4.1 API

- Endpoint: `POST /api/workflows/parametric-modeling`
- Purpose: build or update CAD model from external parameter set.

### 4.2 Request fields

- `templateCode`: CAD template identifier.
- `outputPartName`: target model name.
- `parameters`: key-value design parameters.
- `generateAssembly`: whether to create assembly artifacts.
- `publishToPdm`: whether to publish to PDM after success.

### 4.3 Sequence

```mermaid
sequenceDiagram
    participant MES
    participant API as CAD External API
    participant ORCH as Workflow Orchestrator
    participant CAD as CAD Adapter
    participant ERP

    MES->>API: POST parametric-modeling
    API->>ORCH: Start workflow
    ORCH->>CAD: Apply parameters and build model
    CAD-->>ORCH: Model path and output artifacts
    ORCH-->>API: workflowId + status
    ORCH->>MES: callback(workflow result)
    ORCH->>ERP: callback(master-data update)
```

### 4.4 MES and ERP handoff

- MES receives model generation status and artifact paths.
- ERP receives item code, revision, and produced model references.

## 5. Auto Drawing Workflow Design

### 5.1 API

- Endpoint: `POST /api/workflows/auto-drawing`
- Purpose: generate engineering drawings and exports from existing model.

### 5.2 Request fields

- `modelFilePath`: source model path.
- `drawingTemplateCode`: drawing standard template.
- `viewCodes`: required view set.
- `exportPdf`: whether to export PDF.
- `exportDxf`: whether to export DXF.

### 5.3 Sequence

```mermaid
sequenceDiagram
    participant MES
    participant API as CAD External API
    participant ORCH as Workflow Orchestrator
    participant CAD as CAD Adapter
    participant ERP

    MES->>API: POST auto-drawing
    API->>ORCH: Start drawing workflow
    ORCH->>CAD: Generate drawing views and dimensions
    CAD-->>ORCH: slddrw/pdf/dxf paths
    ORCH->>MES: callback(drawing package ready)
    ORCH->>ERP: callback(document references)
```

### 5.4 MES and ERP handoff

- MES binds documents to production order.
- ERP updates document references for change management.

## 6. BOM Management Workflow Design

### 6.1 API

- Endpoint: `POST /api/workflows/bom-management`
- Purpose: extract BOM from assembly and synchronize to ERP.

### 6.2 Request fields

- `assemblyFilePath`: source assembly path.
- `bomTemplateCode`: BOM extraction template.
- `expandAllLevels`: include full hierarchy.
- `syncToErp`: push to ERP.
- `exportExcel`: output Excel snapshot.

### 6.3 Sequence

```mermaid
sequenceDiagram
    participant MES
    participant API as CAD External API
    participant ORCH as Workflow Orchestrator
    participant CAD as CAD Adapter
    participant ERP

    MES->>API: POST bom-management
    API->>ORCH: Start BOM workflow
    ORCH->>CAD: Read assembly and compute BOM
    CAD-->>ORCH: BOM data + excel path
    ORCH->>ERP: callback(BOM upsert payload)
    ORCH->>MES: callback(BOM sync state)
```

### 6.4 MES and ERP handoff

- MES receives BOM completion status for manufacturing release gate.
- ERP receives normalized BOM with version and effectivity date.

## 7. Error Code Design

| Code | Meaning | Typical action |
| --- | --- | --- |
| INVALID_REQUEST | Required field missing or invalid | Fix payload and retry |
| UNAUTHORIZED | Missing API key | Add API key header |
| FORBIDDEN | API key mismatch | Rotate or correct key |
| WORKFLOW_FAILED | CAD execution failed | Check CAD logs and rerun |
| INTEGRATION_TIMEOUT | MES/ERP callback timeout | Retry callback with same correlationId |

## 8. Operations and Security

- Keep API service in isolated network zone and expose via gateway.
- Store API key in secure secret manager, not plain text files.
- Add persistent workflow store (SQL Server/Redis) before production.
- Add distributed trace fields: `correlationId`, `workflowId`, `sourceSystem`.

## 9. Production Upgrade Suggestions

1. Replace `InMemoryWorkflowStore` with SQL-backed repository.
2. Replace `MockCadExecutionGateway` with SolidWorks/AutoCAD connector adapters.
3. Add queue-based asynchronous execution for high-volume requests.
4. Add rate limit and signature-based request verification.
