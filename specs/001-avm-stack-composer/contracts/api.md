# API Contract: AVM Visual Stack Composer

Base URL: `/api`

## GET /catalog
- **Purpose**: Return catalog entries with parameters for selection/search.
- **Query**: `q` (string, optional search), `category` (string, optional), `limit` (int, optional, default 50)
- **Response 200**:
```json
{
  "items": [
    {
      "id": "avm/res/compute/virtual-machine",
      "name": "Virtual Machine",
      "description": "Deploys a VM",
      "version": "0.1.0",
      "category": "compute",
      "isRegionLocked": false,
      "parameters": [
        {"name": "location", "type": "string", "required": true, "allowedValues": [], "defaultValue": null}
      ]
    }
  ]
}
```

## GET /catalog/{id}
- **Purpose**: Return a specific module with full parameter schema.
- **Response 200**: `WorkloadModule`

## POST /validate
- **Purpose**: Validate a composition without exporting.
- **Request**:
```json
{
  "modules": [
    {
      "instanceId": "guid",
      "moduleId": "avm/res/compute/virtual-machine",
      "version": "0.1.0",
      "parameterValues": {"location": "eastus"},
      "links": []
    }
  ]
}
```
- **Response 200**:
```json
{
  "status": "Blocked",
  "issues": [
    {"code": "MISSING_PARAM", "instanceId": "guid", "field": "adminUsername", "severity": "Error", "message": "adminUsername is required"}
  ]
}
```

## POST /export
- **Purpose**: Validate then generate stack bundle.
- **Request**: Same payload as `/validate` plus optional `name`, `description`.
- **Response 200**: Binary zip (content-disposition attachment) containing `main.bicep` and `parameters.json`.
- **Errors**: `400` when validation status is Blocked (returns validation body), `409` when composition hash conflicts with existing saved version.

## POST /compositions
- **Purpose**: Save a composition.
- **Request**: Composition payload.
- **Response 200**:
```json
{"compositionId": "guid", "etag": "W/\"datetime\""}
```

## GET /compositions/{id}
- **Purpose**: Load a saved composition.
- **Response 200**: Composition payload.
- **Errors**: `404` if not found.

## DELETE /compositions/{id}
- **Purpose**: Delete a saved composition.
- **Response 204**: No content.

## Error Model
```json
{
  "code": "string",
  "message": "string",
  "details": ["optional"]
}
```
