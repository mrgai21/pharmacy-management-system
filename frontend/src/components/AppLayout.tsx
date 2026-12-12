import { NavLink, Outlet } from 'react-router-dom';
import { useAuth } from '../auth/AuthContext';
import { BoxIcon, PillIcon } from './Icons';

const comingSoon = ['نقطة البيع', 'سجل المبيعات', 'المرتجعات', 'المشتريات', 'العملاء', 'التقارير'];

export function AppLayout() {
  const { user, signOut } = useAuth();

  return (
    <div className="shell">
      <aside className="sidebar">
        <div className="sidebar__brand">
          <PillIcon size={24} />
          <span>إدارة الصيدلية</span>
        </div>

        <nav className="sidebar__nav">
          <NavLink
            to="/items"
            className={({ isActive }) => `sidebar__link${isActive ? ' sidebar__link--active' : ''}`}
          >
            <BoxIcon />
            الأصناف
          </NavLink>
          <NavLink
            to="/inventory"
            className={({ isActive }) => `sidebar__link${isActive ? ' sidebar__link--active' : ''}`}
          >
            <BoxIcon />
            المخزون
          </NavLink>
          {comingSoon.map((label) => (
            <span key={label} className="sidebar__link sidebar__link--disabled" title="يُبنى في مرحلة لاحقة">
              {label}
            </span>
          ))}
        </nav>

        <div className="sidebar__footer">
          <span>النسخة 0.1 — الأساس</span>
          <span>وحدات لاحقة تُضاف كشرائح رأسية</span>
        </div>
      </aside>

      <div className="main">
        <header className="topbar">
          <div>
            <div style={{ fontWeight: 700 }}>لوحة التحكم</div>
            <div className="muted" style={{ fontSize: 12 }}>
              الفرع الرئيسي
            </div>
          </div>
          <div className="topbar__user">
            <div className="avatar">{(user?.displayName ?? '؟').slice(0, 1)}</div>
            <div>
              <div style={{ color: 'var(--text)', fontWeight: 600 }}>{user?.displayName}</div>
              <div>{user?.roleLabel}</div>
            </div>
            <button type="button" className="link-button" onClick={signOut}>
              خروج
            </button>
          </div>
        </header>

        <main className="content">
          <Outlet />
        </main>
      </div>
    </div>
  );
}
