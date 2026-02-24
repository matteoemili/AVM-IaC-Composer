import { BrowserRouter, Routes, Route, NavLink, useLocation } from 'react-router-dom';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import CatalogPage from './pages/CatalogPage';
import ComposerPage from './pages/ComposerPage';
import { useCompositionStore } from './state/compositionStore';
import './App.css';

const queryClient = new QueryClient({
  defaultOptions: { queries: { staleTime: 60_000, retry: 1 } },
});

function Layout() {
  const location = useLocation();
  const moduleCount = useCompositionStore((s) => s.modules.length);

  return (
    <div className="app">
      {/* ── Top header (always visible) ─────────────────────── */}
      <header className="app-header">
        <span className="app-logo">🧱 IaCComposer</span>
        {/* Desktop nav links (hidden on mobile) */}
        <nav className="app-nav app-nav--desktop">
          <NavLink to="/" end className={({ isActive }) => (isActive ? 'active' : '')}>
            Catalog
          </NavLink>
          <NavLink to="/composer" className={({ isActive }) => (isActive ? 'active' : '')}>
            Composer
            {moduleCount > 0 && <span className="nav-badge">{moduleCount}</span>}
          </NavLink>
        </nav>
      </header>

      {/* ── Content area ────────────────────────────────────── */}
      {/* Desktop: two-column split; Mobile: single routed page */}
      <div className="app-body">
        {/* Desktop left pane / mobile routed page */}
        <main className="app-pane app-pane--catalog">
          <CatalogPage />
        </main>

        {/* Desktop right pane (hidden on mobile unless on /composer route) */}
        <aside
          className={`app-pane app-pane--composer${location.pathname === '/composer' ? ' app-pane--active' : ''}`}
        >
          <ComposerPage />
        </aside>
      </div>

      {/* ── Mobile bottom tab bar ─────────────────────────── */}
      <nav className="app-tabnav">
        <NavLink to="/" end className={({ isActive }) => `app-tab${isActive ? ' active' : ''}`}>
          <span className="app-tab-icon">🗂</span>
          <span>Catalog</span>
        </NavLink>
        <NavLink to="/composer" className={({ isActive }) => `app-tab${isActive ? ' active' : ''}`}>
          <span className="app-tab-icon">🧩</span>
          <span>Composer</span>
          {moduleCount > 0 && <span className="tab-badge">{moduleCount}</span>}
        </NavLink>
      </nav>
    </div>
  );
}

export default function App() {
  return (
    <QueryClientProvider client={queryClient}>
      <BrowserRouter>
        <Routes>
          <Route path="/*" element={<Layout />} />
        </Routes>
      </BrowserRouter>
    </QueryClientProvider>
  );
}

