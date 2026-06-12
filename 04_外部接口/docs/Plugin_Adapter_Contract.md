# CAD Plugin Adapter Contract

This document defines the adapter contract between Cad.ExternalApi and concrete CAD plugin hosts.

## Endpoint

- Path: `/api/plugin/workflow/execute`
- Method: `POST`
- Auth: `X-PLUGIN-KEY`

## Request body

```json
{
  "workflowType": "ParametricModeling",
  "correlationId": "req-20260611-0001",
  "sourceSystem": "MES",
  "metadata": {
    "cadPlatform": "solidworks"
  },
  "payload": {
    "templateCode": "BATTERY_CELL_TEMPLATE",
    "outputPartName": "CELL_21700_B",
    "parameters": {
      "diameter": "21.2",
      "height": "70.1"
    }
  }
}
```

## Response body

```json
{
  "success": true,
  "message": "ok",
  "outputs": {
    "nativeModelPath": "D:/CADWorkspace/CELL_21700_B.sldprt",
    "pdfPath": "D:/CADWorkspace/CELL_21700_B.pdf"
  }
}
```

## Notes

- `workflowType` values: `ParametricModeling`, `AutoDrawing`, `BomManagement`.
- Plugin host should return deterministic outputs for traceability.
- On failure, return `success=false` and meaningful `message`.
