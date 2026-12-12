import { useCallback, useEffect, useMemo, useState } from 'react';
import { api, ApiError } from '../api/client';

const emptyForm = {
    id: null,
    userName: '',
    password: '',
    fullName: '',
    phone: '',
    jobTitle: '',
    role: 'Cashier',
    branchId: '',
    maxDiscountPercent: 5,
    isActive: true,
    permissionKeys: []
};

const permissionGroup = (key) => key.split('.')[0];

export function UsersPage() {
    const [users, setUsers] = useState([]);
    const [options, setOptions] = useState(null);
    const [form, setForm] = useState(null);
    const [copyFrom, setCopyFrom] = useState('');
    const [passwordFor, setPasswordFor] = useState(null);
    const [newPassword, setNewPassword] = useState('');
    const [error, setError] = useState(null);
    const [notice, setNotice] = useState(null);
    const [loading, setLoading] = useState(true);
    const [saving, setSaving] = useState(false);

    const load = useCallback(async () => {
        setLoading(true);
        setError(null);
        try {
            setUsers(await api.users());
            setOptions(await api.userOptions());
        }
        catch (exception) {
            setError(exception instanceof ApiError ? exception.message : 'تعذر تحميل المستخدمين.');
        }
        finally {
            setLoading(false);
        }
    }, []);

    useEffect(() => { void load(); }, [load]);

    const groups = useMemo(() => {
        const map = new Map();
        for (const permission of options?.permissions ?? []) {
            const group = permissionGroup(permission.key);
            if (!map.has(group)) map.set(group, []);
            map.get(group).push(permission);
        }
        return [...map.entries()];
    }, [options]);

    function startCreate() {
        setNotice(null);
        setForm({ ...emptyForm });
        setCopyFrom('');
    }

    function startEdit(user) {
        setNotice(null);
        setForm({
            id: user.id,
            userName: user.userName,
            password: '',
            fullName: user.displayName,
            phone: user.phone ?? '',
            jobTitle: user.jobTitle ?? '',
            role: user.role,
            branchId: user.branchId ?? '',
            maxDiscountPercent: user.maxDiscountPercent,
            isActive: user.isActive,
            permissionKeys: [...user.permissionKeys]
        });
        setCopyFrom('');
    }

    function togglePermission(key) {
        setForm((current) => ({
            ...current,
            permissionKeys: current.permissionKeys.includes(key)
                ? current.permissionKeys.filter((value) => value !== key)
                : [...current.permissionKeys, key]
        }));
    }

    function copyPermissions() {
        const source = users.find((user) => String(user.id) === copyFrom);
        if (!source) return;
        setForm((current) => ({ ...current, permissionKeys: [...source.permissionKeys] }));
        setNotice(`تم نسخ صلاحيات ${source.displayName}. راجعها ثم احفظ.`);
    }

    async function save() {
        if (!form) return;
        setSaving(true);
        setError(null);
        setNotice(null);
        try {
            const payload = {
                fullName: form.fullName,
                phone: form.phone,
                jobTitle: form.jobTitle,
                role: form.role,
                branchId: form.branchId === '' ? null : Number(form.branchId),
                maxDiscountPercent: Number(form.maxDiscountPercent),
                permissionKeys: form.permissionKeys
            };
            if (form.id) {
                await api.updateUser(form.id, { ...payload, id: form.id, isActive: form.isActive });
            }
            else {
                await api.createUser({ ...payload, userName: form.userName, password: form.password });
            }
            setForm(null);
            setNotice(form.id ? 'تم حفظ بيانات المستخدم.' : 'تم إنشاء المستخدم.');
            await load();
        }
        catch (exception) {
            setError(exception instanceof ApiError ? exception.message : 'تعذر حفظ المستخدم.');
        }
        finally {
            setSaving(false);
        }
    }

    async function changePassword() {
        if (!passwordFor) return;
        setSaving(true);
        setError(null);
        try {
            await api.resetUserPassword(passwordFor.id, newPassword);
            setPasswordFor(null);
            setNewPassword('');
            setNotice(`تم تغيير كلمة مرور ${passwordFor.displayName}.`);
        }
        catch (exception) {
            setError(exception instanceof ApiError ? exception.message : 'تعذر تغيير كلمة المرور.');
        }
        finally {
            setSaving(false);
        }
    }

    return (<>
      <div className="card__header" style={{ marginBottom: 0 }}>
        <div>
          <h2 className="page-title">المستخدمون</h2>
          <div className="page-subtitle">حسابات الموظفين، الأدوار، حد الخصم، والصلاحيات لكل شاشة</div>
        </div>
        <button type="button" className="btn btn--primary" onClick={startCreate} disabled={!options}>
          + مستخدم جديد
        </button>
      </div>

      {error && <div className="alert alert--error">{error}</div>}
      {notice && <div className="alert alert--success">{notice}</div>}

      {form && (<div className="card">
          <div className="card__header">
            <h3 style={{ fontSize: 16 }}>{form.id ? 'تعديل مستخدم' : 'مستخدم جديد'}</h3>
            <button type="button" className="btn btn--ghost" onClick={() => setForm(null)}>إلغاء</button>
          </div>

          <div className="form-grid">
            <div className="field">
              <label htmlFor="fullName">اسم الموظف</label>
              <input id="fullName" value={form.fullName} onChange={(event) => setForm({ ...form, fullName: event.target.value })}/>
            </div>
            <div className="field">
              <label htmlFor="userName">اسم الدخول</label>
              <input id="userName" value={form.userName} disabled={Boolean(form.id)} onChange={(event) => setForm({ ...form, userName: event.target.value })}/>
            </div>
            {!form.id && (<div className="field">
                <label htmlFor="password">كلمة المرور</label>
                <input id="password" type="password" value={form.password} onChange={(event) => setForm({ ...form, password: event.target.value })}/>
              </div>)}
            <div className="field">
              <label htmlFor="phone">الهاتف</label>
              <input id="phone" value={form.phone} onChange={(event) => setForm({ ...form, phone: event.target.value })}/>
            </div>
            <div className="field">
              <label htmlFor="jobTitle">الوظيفة</label>
              <input id="jobTitle" value={form.jobTitle} onChange={(event) => setForm({ ...form, jobTitle: event.target.value })}/>
            </div>
            <div className="field">
              <label htmlFor="role">الدور</label>
              <select id="role" value={form.role} onChange={(event) => setForm({ ...form, role: event.target.value })}>
                {(options?.roles ?? []).map((role) => (<option key={role.value} value={role.value}>{role.label}</option>))}
              </select>
            </div>
            <div className="field">
              <label htmlFor="branchId">الفرع</label>
              <select id="branchId" value={form.branchId} onChange={(event) => setForm({ ...form, branchId: event.target.value })}>
                <option value="">بدون فرع</option>
                {(options?.branches ?? []).map((branch) => (<option key={branch.id} value={branch.id}>{branch.name}</option>))}
              </select>
            </div>
            <div className="field">
              <label htmlFor="maxDiscountPercent">حد الخصم %</label>
              <input id="maxDiscountPercent" type="number" min={0} max={100} value={form.maxDiscountPercent} onChange={(event) => setForm({ ...form, maxDiscountPercent: event.target.value })}/>
            </div>
            {form.id && (<div className="field">
                <label htmlFor="isActive">الحساب يعمل</label>
                <input id="isActive" type="checkbox" checked={form.isActive} onChange={(event) => setForm({ ...form, isActive: event.target.checked })}/>
              </div>)}
          </div>

          <div className="toolbar" style={{ alignItems: 'flex-end' }}>
            <div className="field field--plain">
              <label htmlFor="copyFrom">نسخ صلاحيات من</label>
              <select id="copyFrom" value={copyFrom} onChange={(event) => setCopyFrom(event.target.value)}>
                <option value="">اختر مستخدماً</option>
                {users.filter((user) => user.id !== form.id).map((user) => (<option key={user.id} value={user.id}>{user.displayName}</option>))}
              </select>
            </div>
            <button type="button" className="btn btn--ghost" onClick={copyPermissions} disabled={!copyFrom}>نسخ</button>
          </div>

          <div className="permissions">
            {groups.map(([group, permissions]) => (<div key={group} style={{ marginBottom: 12 }}>
                <div className="sidebar__group">{group}</div>
                <div style={{ display: 'flex', flexWrap: 'wrap', gap: 12 }}>
                  {permissions.map((permission) => (<label key={permission.key} style={{ display: 'flex', gap: 6, alignItems: 'center', fontSize: 13 }}>
                      <input type="checkbox" checked={form.permissionKeys.includes(permission.key)} onChange={() => togglePermission(permission.key)}/>
                      {permission.name}
                    </label>))}
                </div>
              </div>))}
          </div>

          <div className="toolbar">
            <button type="button" className="btn btn--primary" onClick={() => void save()} disabled={saving}>
              {saving ? 'جارٍ الحفظ…' : 'حفظ'}
            </button>
          </div>
        </div>)}

      {passwordFor && (<div className="card">
          <div className="card__header">
            <h3 style={{ fontSize: 16 }}>كلمة مرور جديدة لـ {passwordFor.displayName}</h3>
            <button type="button" className="btn btn--ghost" onClick={() => { setPasswordFor(null); setNewPassword(''); }}>إلغاء</button>
          </div>
          <div className="field">
            <label htmlFor="newPassword">كلمة المرور</label>
            <input id="newPassword" type="password" value={newPassword} onChange={(event) => setNewPassword(event.target.value)}/>
          </div>
          <div className="toolbar">
            <button type="button" className="btn btn--primary" onClick={() => void changePassword()} disabled={saving || newPassword.length < 8}>
              تغيير كلمة المرور
            </button>
          </div>
        </div>)}

      <div className="card">
        {loading ? (<div className="empty">جارٍ التحميل…</div>) : (<div className="table-wrap">
            <table>
              <thead>
                <tr>
                  <th>الاسم</th>
                  <th>اسم الدخول</th>
                  <th>الدور</th>
                  <th>الفرع</th>
                  <th>حد الخصم</th>
                  <th>الصلاحيات</th>
                  <th>الحالة</th>
                  <th></th>
                </tr>
              </thead>
              <tbody>
                {users.map((user) => (<tr key={user.id}>
                    <td style={{ fontWeight: 600 }}>{user.displayName}</td>
                    <td className="muted">{user.userName}</td>
                    <td><span className="badge badge--neutral">{user.roleLabel}</span></td>
                    <td>{user.branchName ?? '—'}</td>
                    <td>{user.maxDiscountPercent}%</td>
                    <td className="muted">{user.permissionKeys.length} صلاحية</td>
                    <td>
                      {user.isActive ? (<span className="badge badge--success">نشط</span>) : (<span className="badge badge--danger">موقوف</span>)}
                    </td>
                    <td>
                      <div style={{ display: 'flex', gap: 6 }}>
                        <button type="button" className="btn btn--ghost" onClick={() => startEdit(user)}>تعديل</button>
                        <button type="button" className="btn btn--ghost" onClick={() => { setPasswordFor(user); setNewPassword(''); setError(null); }}>كلمة المرور</button>
                      </div>
                    </td>
                  </tr>))}
              </tbody>
            </table>
          </div>)}
      </div>
    </>);
}
