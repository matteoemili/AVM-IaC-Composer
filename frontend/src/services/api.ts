import axios from 'axios';
import type {
  CatalogListResponse,
  WorkloadModule,
  ExportRequest,
  CompositionValidationResult,
} from '../types';

const BASE_URL = import.meta.env.VITE_API_URL ?? '/api';

export const apiClient = axios.create({
  baseURL: BASE_URL,
  headers: { 'Content-Type': 'application/json' },
});

// ── Catalog ─────────────────────────────────────────────────────────────────

export async function fetchCatalog(
  q?: string,
  category?: string,
  limit = 50,
): Promise<CatalogListResponse> {
  const { data } = await apiClient.get<CatalogListResponse>('/catalog', {
    params: { q, category, limit },
  });
  return data;
}

export async function fetchModule(id: string): Promise<WorkloadModule> {
  const { data } = await apiClient.get<WorkloadModule>(`/catalog/${id}`);
  return data;
}

// ── Export ───────────────────────────────────────────────────────────────────

export async function exportStack(request: ExportRequest): Promise<Blob> {
  const { data } = await apiClient.post<Blob>('/export', request, {
    responseType: 'blob',
  });
  return data;
}

// ── Validate ─────────────────────────────────────────────────────────────────

export async function validateComposition(
  request: ExportRequest,
): Promise<CompositionValidationResult> {
  const { data } = await apiClient.post<CompositionValidationResult>('/validate', request);
  return data;
}
