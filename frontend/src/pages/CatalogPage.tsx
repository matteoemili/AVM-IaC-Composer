import { useState } from 'react';
import { useQuery } from '@tanstack/react-query';
import { fetchCatalog } from '../services/api';
import CatalogCard from '../components/catalog/CatalogCard';
import './CatalogPage.css';

export default function CatalogPage() {
  const [search, setSearch] = useState('');
  const [category, setCategory] = useState('');

  const { data, isLoading, isError } = useQuery({
    queryKey: ['catalog', search, category],
    queryFn: () => fetchCatalog(search || undefined, category || undefined, 100),
  });

  const categories = [...new Set((data?.items ?? []).map((m) => m.category))].sort();

  return (
    <div className="catalog-page">
      <h1>AVM Catalog</h1>
      <p className="catalog-subtitle">Browse Azure Verified Modules and add them to your composition.</p>

      <div className="catalog-filters">
        <input
          type="search"
          placeholder="Search modules…"
          value={search}
          onChange={(e) => setSearch(e.target.value)}
          className="catalog-search"
        />
        <select
          value={category}
          onChange={(e) => setCategory(e.target.value)}
          className="catalog-category-select"
        >
          <option value="">All categories</option>
          {categories.map((c) => (
            <option key={c} value={c}>
              {c}
            </option>
          ))}
        </select>
      </div>

      {isLoading && <p className="catalog-status">Loading modules…</p>}
      {isError && (
        <p className="catalog-status catalog-status--error">
          Could not load catalog. Make sure the backend is running.
        </p>
      )}

      {data && (
        <>
          <p className="catalog-count">{data.items.length} modules</p>
          <div className="catalog-grid">
            {data.items.map((module) => (
              <CatalogCard key={module.id} module={module} />
            ))}
          </div>
        </>
      )}
    </div>
  );
}
