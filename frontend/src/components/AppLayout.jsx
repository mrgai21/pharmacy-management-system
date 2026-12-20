import { useEffect, useState } from 'react';
import { NavLink, Outlet, useLocation } from 'react-router-dom';
import { useAuth } from '../auth/AuthContext';
import { BoxIcon, PillIcon } from './Icons';
export function AppLayout() {
    const { user, signOut } = useAuth();
    const location = useLocation();
    const [menuOpen, setMenuOpen] = useState(false);

    // A phone drawer left open would sit over the next screen, so it closes on every move.
    useEffect(() => {
        setMenuOpen(false);
    }, [location.pathname]);
    // A screen the account has no right to is not offered in the menu; the API refuses it as well.
    const can = (key) => user?.role === 'Administrator' || (user?.permissions ?? []).includes(key);
    return (<div className="shell">
      {menuOpen && (<button type="button" className="sidebar-backdrop" aria-label="إغلاق القائمة" onClick={() => setMenuOpen(false)}/>)}
      <aside className={menuOpen ? 'sidebar sidebar--open' : 'sidebar'}>
        <div className="sidebar__brand">
          <PillIcon size={24}/>
          <span>إدارة الصيدلية</span>
        </div>

        <NavLink to="/pos" className="sidebar__cta">
          + بيع جديد
        </NavLink>

        <nav className="sidebar__nav">
          <span className="sidebar__group">الأصناف والمخزون</span>
          <NavLink to="/items" className={({ isActive }) => `sidebar__link${isActive ? ' sidebar__link--active' : ''}`}>
            <BoxIcon />
            الأصناف
          </NavLink>
          <span className="sidebar__group">المبيعات</span>
          <NavLink to="/pos" className={({ isActive }) => `sidebar__link${isActive ? ' sidebar__link--active' : ''}`}>
            <BoxIcon />
            نقطة البيع
          </NavLink>
          <NavLink to="/sales" className={({ isActive }) => `sidebar__link${isActive ? ' sidebar__link--active' : ''}`}>
            <BoxIcon />
            سجل المبيعات
          </NavLink>
          <span className="sidebar__group">المشتريات</span>
          {can('purchases.create') && (<NavLink to="/purchases" className={({ isActive }) => `sidebar__link${isActive ? ' sidebar__link--active' : ''}`}>
            <BoxIcon />
            فواتير المشتريات
          </NavLink>)}
          <span className="sidebar__group">المخزون</span>
          <NavLink to="/inventory" className={({ isActive }) => `sidebar__link${isActive ? ' sidebar__link--active' : ''}`}>
            <BoxIcon />
            المخزون
          </NavLink>
          <span className="sidebar__group">الإدارة</span>
          {can('users.manage') && (<NavLink to="/users" className={({ isActive }) => `sidebar__link${isActive ? ' sidebar__link--active' : ''}`}>
            <BoxIcon />
            المستخدمون
          </NavLink>)}
        </nav>

        <div className="sidebar__footer">
          <span>النسخة 0.5 — بيع وشراء ومخزون</span>
          <span>نقطة البيع وفواتير الشراء والمخزون</span>
        </div>
      </aside>

      <div className="main">
        <header className="topbar">
          <button type="button" className="topbar__menu" aria-label="القائمة" aria-expanded={menuOpen} onClick={() => setMenuOpen((open) => !open)}>
            ☰
          </button>
          <div>
            <div style={{ fontWeight: 700 }}>صيدلية النور</div>
            <div className="muted" style={{ fontSize: 12 }}>
              الفرع الرئيسي
            </div>
          </div>
          <div style={{ display: 'flex', alignItems: 'center', gap: 12 }}>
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
    </div>);
}
