import type { WorkloadModule } from '../../types';
import { useCompositionStore } from '../../state/compositionStore';
import './CatalogCard.css';

interface Props {
  module: WorkloadModule;
}

export default function CatalogCard({ module }: Props) {
  const addModule = useCompositionStore((s) => s.addModule);

  const handleAdd = () => {
    addModule(module.id, module.name, module.version);
  };

  return (
    <div className="catalog-card">
      <div className="catalog-card-header">
        <span className="catalog-card-category">{module.category}</span>
        <span className="catalog-card-version">v{module.version}</span>
      </div>
      <h3 className="catalog-card-name">{module.name}</h3>
      <p className="catalog-card-desc">{module.description || 'No description available.'}</p>
      <div className="catalog-card-footer">
        <span className="catalog-card-params">
          {module.parameters.filter((p) => p.required).length} required params
        </span>
        <button className="btn-add" onClick={handleAdd} title="Add to composition">
          + Add
        </button>
      </div>
    </div>
  );
}
