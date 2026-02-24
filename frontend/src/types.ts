// Domain types mirroring backend models

export interface ParameterSchema {
  name: string;
  type: string;
  required: boolean;
  defaultValue?: unknown;
  allowedValues: unknown[];
  description: string;
}

export interface WorkloadModule {
  id: string;
  name: string;
  description: string;
  version: string;
  category: string;
  isRegionLocked: boolean;
  readmeUrl: string;
  mainUrl: string;
  parameters: ParameterSchema[];
}

export interface CatalogListResponse {
  items: WorkloadModule[];
}

export interface Position {
  x: number;
  y: number;
}

export interface DependencyLink {
  targetInstanceId: string;
  bindingMap: Record<string, string>;
}

export interface ModuleInstance {
  instanceId: string;
  moduleId: string;
  displayName: string;
  version: string;
  parameterValues: Record<string, unknown>;
  position: Position;
  links: DependencyLink[];
}

export type ValidationStatus = 'Valid' | 'Warnings' | 'Blocked';
export type IssueSeverity = 'Error' | 'Warning';

export interface ValidationIssue {
  code: string;
  message: string;
  instanceId?: string;
  field?: string;
  severity: IssueSeverity;
}

export interface CompositionValidationResult {
  status: ValidationStatus;
  issues: ValidationIssue[];
}

export interface ExportRequest {
  name?: string;
  description?: string;
  modules: ModuleInstance[];
}
