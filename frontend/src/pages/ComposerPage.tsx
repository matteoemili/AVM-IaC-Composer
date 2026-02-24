import { useState } from 'react';
import { useQuery } from '@tanstack/react-query';
import { useCompositionStore } from '../state/compositionStore';
import { fetchCatalog, exportStack } from '../services/api';
import ModuleInstanceCard from '../components/composer/ModuleInstanceCard';
import './ComposerPage.css';

export default function ComposerPage() {
  const {
    compositionName,
    modules,
    validation,
    setCompositionName,
    removeModule,
    updateParameterValues,
    reset,
  } = useCompositionStore();

  const [exporting, setExporting] = useState(false);
  const [exportError, setExportError] = useState<string | null>(null);

  // Fetch full catalog to look up parameter schemas for each instance
  const { data: catalogData } = useQuery({
    queryKey: ['catalog', '', '', 200],
    queryFn: () => fetchCatalog(undefined, undefined, 200),
  });

  const catalogMap = Object.fromEntries(
    (catalogData?.items ?? []).map((m) => [m.id, m]),
  );

  const handleExport = async () => {
    if (modules.length === 0) return;
    setExporting(true);
    setExportError(null);
    try {
      const blob = await exportStack({ name: compositionName, modules });
      const url = URL.createObjectURL(blob);
      const a = document.createElement('a');
      a.href = url;
      a.download = `${compositionName.replace(/\s+/g, '-').toLowerCase()}.zip`;
      document.body.appendChild(a);
      a.click();
      a.remove();
      URL.revokeObjectURL(url);
    } catch (err: unknown) {
      const msg =
        err instanceof Error ? err.message : 'Export failed. Check that the backend is running.';
      setExportError(msg);
    } finally {
      setExporting(false);
    }
  };

  return (
    <div className="composer-page">
      <div className="composer-header">
        <h2>Composition</h2>
        {modules.length > 0 && (
          <button className="btn-danger-sm" onClick={reset} title="Clear all">
            Clear
          </button>
        )}
      </div>

      <input
        className="composer-name-input"
        type="text"
        value={compositionName}
        onChange={(e) => setCompositionName(e.target.value)}
        placeholder="Stack name…"
      />

      {exportError && (
        <div className="composer-alert composer-alert--error">{exportError}</div>
      )}

      {validation && (
        <div
          className={`composer-validation ${
            validation.status === 'Blocked'
              ? 'composer-validation--blocked'
              : validation.status === 'Warnings'
                ? 'composer-validation--warnings'
                : 'composer-validation--valid'
          }`}
        >
          <strong>Validation: {validation.status}</strong>
          {validation.issues.length > 0 && (
            <ul>
              {validation.issues.map((issue, i) => (
                <li key={i}>
                  [{issue.severity}] {issue.message}
                  {issue.field && ` (field: ${issue.field})`}
                </li>
              ))}
            </ul>
          )}
        </div>
      )}

      {modules.length === 0 ? (
        <div className="composer-empty">
          <span className="composer-empty-icon">🧩</span>
          <p>No modules yet.</p>
          <p className="composer-empty-hint">Click <strong>+ Add</strong> on any catalog card.</p>
        </div>
      ) : (
        <>
          <div className="composer-list">
            {modules.map((instance) => {
              const meta = catalogMap[instance.moduleId];
              return (
                <ModuleInstanceCard
                  key={instance.instanceId}
                  instance={instance}
                  parameters={meta?.parameters ?? []}
                  onRemove={removeModule}
                  onUpdateParams={updateParameterValues}
                />
              );
            })}
          </div>

          <button
            className="btn-export"
            onClick={handleExport}
            disabled={exporting}
          >
            {exporting ? 'Exporting…' : '⬇ Export ZIP'}
          </button>
        </>
      )}
    </div>
  );
}

