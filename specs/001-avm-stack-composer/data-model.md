# Data Model: AVM Visual Stack Composer

## Entities

### WorkloadModule (catalog entry)
- id: string (module path, e.g., "avm/res/compute/virtual-machine")
- name: string
- description: string
- version: string
- category: string
- parameters: ParameterSchema[]
- isRegionLocked: bool
- readmeUrl: string
- mainUrl: string (link to main.bicep or main.json)

### ParameterSchema
- name: string
- type: string (string, int, bool, object, array)
- required: bool
- defaultValue: any
- allowedValues: any[]
- description: string
- dependsOn: string[] (other parameters within the module if implied)

### ModuleInstance
- instanceId: string (guid)
- moduleId: string (FK to WorkloadModule.id)
- displayName: string
- version: string
- parameterValues: map<string, any>
- position: object (x, y) for canvas/list ordering
- links: DependencyLink[] (outgoing links)

### DependencyLink
- targetInstanceId: string (points to provider module)
- bindingMap: map<string, string> (consumer param -> provider output/key)

### Composition
- compositionId: string (guid)
- name: string
- description: string
- modules: ModuleInstance[]
- createdUtc: datetime
- updatedUtc: datetime
- validation: CompositionValidationResult

### CompositionValidationResult
- status: enum (Valid, Warnings, Blocked)
- issues: ValidationIssue[]

### ValidationIssue
- code: string (e.g., MISSING_PARAM, NAME_CONFLICT, REGION_CONFLICT)
- message: string
- instanceId: string (optional)
- field: string (optional)
- severity: enum (Error, Warning)

### CatalogCacheEntry (Table Storage)
- PartitionKey: string ("catalog")
- RowKey: string (moduleId)
- etag: string (GitHub ETag)
- payload: json (WorkloadModule)
- cachedUtc: datetime

### CompositionRecord (Table Storage)
- PartitionKey: string (userOrTenant placeholder)
- RowKey: string (compositionId)
- name: string
- summary: string
- payload: json (Composition)
- createdUtc: datetime
- updatedUtc: datetime

## Relationships
- Composition aggregates ModuleInstance (1..N).
- ModuleInstance references WorkloadModule by moduleId.
- DependencyLink references ModuleInstance.targetInstanceId within same composition.
- CatalogCacheEntry stores WorkloadModule snapshots; CompositionRecord stores user compositions.
