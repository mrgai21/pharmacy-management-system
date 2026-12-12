import { useEffect, useState } from 'react';
import { api, ApiError } from '../api/client';
import type { UserListItem } from '../api/types';

export function UsersPage() {
  const [users, setUsers] = useState<UserListItem[]>([]);
  const [error, setError] = useState<string | null>(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    let alive = true;

    api
      .users()
      .then((result) => {
        if (alive) setUsers(result);
      })
      .catch((exception) => {
        if (alive) setError(exception instanceof ApiError ? exception.message : 'تعذر تحميل المستخدمين.');
      })
      .finally(() => {
        if (alive) setLoading(false);
      });

    return () => {
      alive = false;
    };
  }, []);

  return (
    <>
      <div className="card__header" style={{ marginBottom: 0 }}>
        <div>
          <h2 className="page-title">المستخدمون</h2>
          <div className="page-subtitle">الصلاحيات وحد الخصم المسموح لكل مستخدم في الفرع</div>
        </div>
      </div>

      {error && <div className="alert alert--error">{error}</div>}

      <div className="card">
        {loading ? (
          <div className="empty">جارٍ التحميل…</div>
        ) : (
          <div className="table-wrap">
            <table>
              <thead>
                <tr>
                  <th>الاسم</th>
                  <th>اسم الدخول</th>
                  <th>الدور</th>
                  <th>الوظيفة</th>
                  <th>الفرع</th>
                  <th>حد الخصم</th>
                  <th>الحالة</th>
                </tr>
              </thead>
              <tbody>
                {users.map((user) => (
                  <tr key={user.id}>
                    <td style={{ fontWeight: 600 }}>{user.displayName}</td>
                    <td className="muted">{user.userName}</td>
                    <td>
                      <span className="badge badge--neutral">{user.roleLabel}</span>
                    </td>
                    <td>{user.jobTitle ?? '—'}</td>
                    <td>{user.branchName ?? '—'}</td>
                    <td>{user.maxDiscountPercent}%</td>
                    <td>
                      {user.isActive ? (
                        <span className="badge badge--success">نشط</span>
                      ) : (
                        <span className="badge badge--danger">موقوف</span>
                      )}
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </div>
    </>
  );
}
