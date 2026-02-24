import { useState } from 'react';
import type { ModuleInstance, ParameterSchema } from '../../types';
import './ModuleInstanceCard.css';

interface Props {
  instance: ModuleInstance;
  parameters: ParameterSchema[];
  onRemove: (instanceId: string) => void;
  onUpdateParams: (instanceId: string, values: Record<string, unknown>) => void;
}

export default function ModuleInstanceCard({ instance, parameters, onRemove, onUpdateParams }: Props) {
  const [expanded, setExpanded] = useState(false);

  const handleChange = (name: string, value: string) => {
    onUpdateParams(instance.instanceId, { [name]: value });
  };

  return (
    <div className="module-card">
      <div className="module-card-header">
        <div>
          <span className="module-card-name">{instance.displayName}</span>
          <span className="module-card-version"> v{instance.version}</span>
        </div>
        <div className="module-card-actions">
          <button className="btn-toggle" onClick={() => setExpanded((e) => !e)} title="Configure">
            {expanded ? '▲' : '▼'} Configure
          </button>
          <button className="btn-remove" onClick={() => onRemove(instance.instanceId)} title="Remove">
            ✕
          </button>
        </div>
      </div>

      {expanded && (
        <div className="module-card-params">
          {parameters.length === 0 && <p className="no-params">No parameters available.</p>}
          {parameters.map((p) => (
            <div key={p.name} className="param-field">
              <label className="param-label">
                {p.name}
                {p.required && <span className="param-required">*</span>}
                {p.description && <span className="param-desc"> — {p.description}</span>}
              </label>
              {p.allowedValues.length > 0 ? (
                <select
                  className="param-input"
                  value={(instance.parameterValues[p.name] as string) ?? ''}
                  onChange={(e) => handleChange(p.name, e.target.value)}
                >
                  <option value="">— select —</option>
                  {p.allowedValues.map((v) => (
                    <option key={String(v)} value={String(v)}>
                      {String(v)}
                    </option>
                  ))}
                </select>
              ) : (
                <input
                  className="param-input"
                  type={p.type === 'int' ? 'number' : 'text'}
                  placeholder={p.defaultValue !== undefined ? String(p.defaultValue) : ''}
                  value={(instance.parameterValues[p.name] as string) ?? ''}
                  onChange={(e) => handleChange(p.name, e.target.value)}
                />
              )}
            </div>
          ))}
        </div>
      )}
    </div>
  );
}
