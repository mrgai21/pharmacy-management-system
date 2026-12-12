import { NavLink, Outlet } from 'react-router-dom';
import { useAuth } from '../auth/AuthContext';
import { BoxIcon, PillIcon } from './Icons';
import { ShiftIndicator } from './ShiftIndicator';

export function AppLayout() {
  const { user, signOut } = useAuth();

  return (
    <div className="shell">
      <aside className="sidebar">
        <div className="sidebar__brand">
          <PillIcon size={24} />
          <span>إدارة الصيدلية</span>
        </div>

        <NavLink to="/pos" className="sidebar__cta">
          + بيع جديد
        </NavLink>

        <nav className="sidebar__nav">
          <span className="sidebar__group">لوحة التحكم</span>
          <NavLink
            to="/dashboard"
            className={({ isActive }) => `sidebar__link${isActive ? ' sidebar__link--active' : ''}`}
          >
            <BoxIcon />
            الرئيسية
          </NavLink>
          <NavLink
            to="/items"
            className={({ isActive }) => `sidebar__link${isActive ? ' sidebar__link--active' : ''}`}
          >
            <BoxIcon />
            الأصناف
          </NavLink>
          <span className="sidebar__group">المبيعات</span>
          <NavLink
            to="/pos"
            className={({ isActive }) => `sidebar__link${isActive ? ' sidebar__link--active' : ''}`}
          >
            <BoxIcon />
            نقطة البيع
          </NavLink>
          <NavLink
            to="/sales"
            className={({ isActive }) => `sidebar__link${isActive ? ' sidebar__link--active' : ''}`}
          >
            <BoxIcon />
            سجل المبيعات
          </NavLink>
          <NavLink
            to="/prescriptions"
            className={({ isActive }) => `sidebar__link${isActive ? ' sidebar__link--active' : ''}`}
          >
            <BoxIcon />
            الروشتات
          </NavLink>
          <span className="sidebar__group">المرضى</span>
          <NavLink
            to="/customers"
            className={({ isActive }) => `sidebar__link${isActive ? ' sidebar__link--active' : ''}`}
          >
            <BoxIcon />
            المرضى
          </NavLink>
          <span className="sidebar__group">المشتريات</span>
          <NavLink
            to="/purchases"
            className={({ isActive }) => `sidebar__link${isActive ? ' sidebar__link--active' : ''}`}
          >
            <BoxIcon />
            فواتير المشتريات
          </NavLink>
          <span className="sidebar__group">المخزون</span>
          <NavLink
            to="/inventory"
            className={({ isActive }) => `sidebar__link${isActive ? ' sidebar__link--active' : ''}`}
          >
            <BoxIcon />
            المخزون
          </NavLink>
          <span className="sidebar__group">الإدارة</span>
          <NavLink
            to="/shift"
            className={({ isActive }) => `sidebar__link${isActive ? ' sidebar__link--active' : ''}`}
          >
            <BoxIcon />
            الوردية والدرج
          </NavLink>
          <NavLink
            to="/users"
            className={({ isActive }) => `sidebar__link${isActive ? ' sidebar__link--active' : ''}`}
          >
            <BoxIcon />
            المستخدمون
          </NavLink>
          <NavLink
            to="/returns"
            className={({ isActive }) => `sidebar__link${isActive ? ' sidebar__link--active' : ''}`}
          >
            <BoxIcon />
            المرتجعات
          </NavLink>
          <NavLink
            to="/reports"
            className={({ isActive }) => `sidebar__link${isActive ? ' sidebar__link--active' : ''}`}
          >
            <BoxIcon />
            التقارير
          </NavLink>
          <NavLink
            to="/audit"
            className={({ isActive }) => `sidebar__link${isActive ? ' sidebar__link--active' : ''}`}
          >
            <BoxIcon />
            سجل النشاط
          </NavLink>
          <NavLink
            to="/backup"
            className={({ isActive }) => `sidebar__link${isActive ? ' sidebar__link--active' : ''}`}
          >
            <BoxIcon />
            النسخ الاحتياطي
          </NavLink>
        </nav>

        <div className="sidebar__footer">
          <span>النسخة 0.2 — الأصناف والمخزون والبيع والمرضى</span>
          <span>المرتجعات والتقارير في الشريحة القادمة</span>
        </div>
      </aside>

      <div className="main">
        <header className="topbar">
          <div>
            <div style={{ fontWeight: 700 }}>صيدلية النور</div>
            <div className="muted" style={{ fontSize: 12 }}>
              الفرع الرئيسي
            </div>
          </div>
          <div style={{ display: 'flex', alignItems: 'center', gap: 12 }}>
            <ShiftIndicator />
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
