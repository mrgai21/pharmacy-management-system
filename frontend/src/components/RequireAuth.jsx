import { Navigate, Outlet, useLocation } from 'react-router-dom';
import { useAuth } from '../auth/AuthContext';
export function RequireAuth() {
    const { user, ready } = useAuth();
    const location = useLocation();
    if (!ready) {
        return (<div className="login-page">
        <div className="muted">جارٍ التحقق من الجلسة…</div>
      </div>);
    }
    if (!user) {
        return <Navigate to="/login" state={{ from: location.pathname }} replace/>;
    }
    return <Outlet />;
}
