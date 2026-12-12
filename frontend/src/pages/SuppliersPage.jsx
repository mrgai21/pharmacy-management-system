import { useCallback, useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { api } from '../api/client';
import { useAuth } from '../auth/AuthContext';

const empty = { code: '', name: '', phone: '', phone2: '', address: '', branchCode: '', isActive: true };
const fields = [['name', 'اسم المورد', 250], ['code', 'كود المورد', 40], ['branchCode', 'كود فرع المورد', 40],
    ['phone', 'الهاتف الأول', 30], ['phone2', 'الهاتف الثاني', 30], ['address', 'العنوان', 300]];

export function SuppliersPage() {
    const { user } = useAuth();
    const admin = user?.role === 'Administrator';
    const [search, setSearch] = useState('');
    const [page, setPage] = useState(1);
    const [data, setData] = useState(null);
    const [form, setForm] = useState(null);
    const [loadError, setLoadError] = useState(null);
    const [saveError, setSaveError] = useState(null);
    const [notice, setNotice] = useState(null);
    const [busy, setBusy] = useState(false);
    const load = useCallback(async () => {
        setLoadError(null);
        try { setData(await api.supplierRecords(search, page)); }
        catch (e) { setData(null); setLoadError(e.message); }
    }, [search, page]);
    useEffect(() => {
        if (!admin) return;
        const timer = setTimeout(load, 200);
        return () => clearTimeout(timer);
    }, [admin, load]);
    function edit(row) {
        setSaveError(null);
        setNotice(null);
        setForm(row ? { ...row } : { ...empty });
    }
    async function submit(event) {
        event.preventDefault();
        setBusy(true);
        setSaveError(null);
        try {
            const saved = await api.saveSupplier(form.id, form);
            setNotice(`تم حفظ بيانات ${saved.name}.`);
            setForm(null);
            await load();
        } catch (e) {
            setSaveError(Object.values(e.fieldErrors ?? {}).flat()[0] ?? e.message);
        } finally { setBusy(false); }
    }
    return (<>
      <div className="card__header">
        <div><h2 className="page-title">الموردون</h2><div className="page-subtitle">بيانات الاتصال وحالة المورد وسجل مشترياته</div></div>
        <div style={{display:'flex', gap:8, flexWrap:'wrap'}}>
          <Link className="btn btn--ghost" to="/purchases">فواتير المشتريات</Link>
          {admin && <button className="btn btn--primary" type="button" disabled={busy} onClick={() => edit(null)}>إضافة مورد</button>}
        </div>
      </div>
      {!admin ? <p className="alert alert--error">إدارة الموردين متاحة للمدير فقط.</p> : <>
        {notice && <div className="alert alert--success" role="status">{notice}</div>}
        {form && <form className="card" onSubmit={submit}>
          <div className="card__header"><h3 style={{fontSize:16}}>{form.id ? 'تعديل بيانات المورد' : 'مورد جديد'}</h3></div>
          {saveError && <div className="alert alert--error" role="alert">{saveError}</div>}
          <div className="form-grid">
            {fields.map(([key,label,max]) => <div key={key} className="field field--plain">
              <label htmlFor={`supplier-${key}`}>{label}</label>
              <input id={`supplier-${key}`} value={form[key] ?? ''} maxLength={max}
                required={key === 'name' || key === 'code'} onChange={(e) => setForm({...form,[key]:e.target.value})}/>
            </div>)}
          </div>
          <label style={{display:'flex',alignItems:'center',gap:8,marginTop:12}}>
            <input type="checkbox" checked={form.isActive} onChange={(e) => setForm({...form,isActive:e.target.checked})}/> مورد نشط
          </label>
          <p className="muted">إيقاف المورد يمنع إضافة فواتير جديدة له، ولا يحذف الفواتير السابقة.</p>
          <div className="form-actions">
            <button className="btn btn--primary" type="submit" disabled={busy}>حفظ المورد</button>
            <button className="btn btn--ghost" type="button" disabled={busy} onClick={() => setForm(null)}>إلغاء</button>
          </div>
        </form>}
        <div className="card">
          <div className="field field--plain" style={{marginBottom:12}}>
            <label htmlFor="supplier-search">بحث عن مورد</label>
            <input id="supplier-search" value={search} placeholder="الاسم أو الكود أو الهاتف" onChange={(e) => {setSearch(e.target.value);setPage(1);}}/>
          </div>
          {loadError ? <div className="alert alert--error" role="alert">{loadError}</div> : !data ? <p>جارٍ التحميل…</p> : data.items.length === 0 ? <div className="empty">لا يوجد مورد مطابق.</div> : <>
            <div className="table-wrap"><table><thead><tr><th>الكود</th><th>المورد</th><th>الهاتف</th><th>العنوان</th><th>الحالة</th><th>الإجراءات</th></tr></thead>
              <tbody>{data.items.map((row) => <tr key={row.id}>
                <td>{row.code}</td><td>{row.name}</td><td>{row.phone ?? 'غير مسجل'}</td><td>{row.address ?? 'غير مسجل'}</td>
                <td><span className={`badge ${row.isActive ? 'badge--success' : 'badge--neutral'}`}>{row.isActive ? 'نشط' : 'موقوف'}</span></td>
                <td><button type="button" className="link-button" disabled={busy} onClick={() => edit(row)}>تعديل</button>{' · '}
                  <Link className="link-button" to={`/purchases?supplierId=${row.id}`}>سجل المشتريات</Link></td>
              </tr>)}</tbody>
            </table></div>
            <div className="form-actions">
              <button className="btn btn--ghost" type="button" disabled={!data.hasPreviousPage} onClick={() => setPage(page - 1)}>السابق</button>
              <button className="btn btn--ghost" type="button" disabled={!data.hasNextPage} onClick={() => setPage(page + 1)}>التالي</button>
            </div>
          </>}
        </div>
      </>}
    </>);
}
