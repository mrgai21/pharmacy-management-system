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
    const [balances, setBalances] = useState(null);
    const [payment, setPayment] = useState(null);
    const [history, setHistory] = useState(null);
    const [moneyError, setMoneyError] = useState(null);
    const loadBalances = useCallback(async () => {
        try { setBalances(await api.supplierBalances()); }
        catch (e) { setMoneyError(e.message); }
    }, []);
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
    useEffect(() => {
        if (!admin) return;
        void loadBalances();
    }, [admin, loadBalances]);
    function openPayment(row) {
        setMoneyError(null);
        setHistory(null);
        setPayment({ supplierId: row.supplierId, name: row.name, balance: row.balance, amount: '', date: new Date().toISOString().slice(0, 10), method: 'BankTransfer', reference: '', notes: '' });
    }
    async function openHistory(supplierId, name) {
        setMoneyError(null);
        setPayment(null);
        try { setHistory({ supplierId, name, rows: await api.supplierPayments(supplierId) }); }
        catch (e) { setMoneyError(e.message); }
    }
    async function savePayment(event) {
        event.preventDefault();
        setBusy(true);
        setMoneyError(null);
        try {
            const after = await api.recordSupplierPayment(payment.supplierId, {
                amount: Number(payment.amount),
                date: payment.date || null,
                method: payment.method,
                reference: payment.reference || null,
                notes: payment.notes || null
            });
            setNotice(`تم تسجيل دفعة ${Number(payment.amount).toFixed(2)} ج.م لـ ${payment.name} — الرصيد بقى ${after.balance.toFixed(2)} ج.م.`);
            setPayment(null);
            await loadBalances();
        } catch (e) {
            setMoneyError(Object.values(e.fieldErrors ?? {}).flat()[0] ?? e.message);
        } finally { setBusy(false); }
    }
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
          <div className="card__header">
            <h3 style={{fontSize:16}}>أرصدة الموردين</h3>
            <span className="muted" style={{fontSize:12}}>فواتير المشتريات المكتملة ناقص المدفوع</span>
          </div>
          {moneyError && <div className="alert alert--error" role="alert">{moneyError}</div>}
          {!balances ? <p>جارٍ تحميل الأرصدة…</p> : balances.length === 0 ? <div className="empty">لا يوجد موردون بعد.</div> : <>
            <div className="table-wrap"><table><thead><tr><th>المورد</th><th>المشتريات</th><th>المدفوع</th><th>الرصيد</th><th>الحالة</th><th>آخر دفعة</th><th>الإجراءات</th></tr></thead>
              <tbody>{balances.map((row) => <tr key={row.supplierId}>
                <td style={{fontWeight:600}}>{row.name}</td>
                <td>{row.purchasesTotal.toFixed(2)} ج.م</td>
                <td>{row.paymentsTotal.toFixed(2)} ج.م</td>
                <td style={{fontWeight:600, color: row.balance > 0 ? 'var(--danger)' : undefined}}>{row.balance.toFixed(2)} ج.م</td>
                <td><span className={`badge ${row.balance > 0 ? 'badge--warning' : row.balance < 0 ? 'badge--neutral' : 'badge--success'}`}>{row.status}</span></td>
                <td className="muted">{row.lastPaymentDate ? new Date(row.lastPaymentDate).toLocaleDateString('ar-EG') : '—'}</td>
                <td><button type="button" className="link-button" disabled={busy} onClick={() => openPayment(row)}>تسجيل دفعة</button>{' · '}
                  <button type="button" className="link-button" disabled={busy} onClick={() => openHistory(row.supplierId, row.name)}>كشف الدفعات</button></td>
              </tr>)}</tbody>
            </table></div>
            <p className="muted">الدفعة بتتسجل في حساب المورد، ومش بتتخصم من درج الوردية.</p>
          </>}
        </div>

        {payment && <form className="card" onSubmit={savePayment}>
          <div className="card__header">
            <h3 style={{fontSize:16}}>دفعة لـ {payment.name}</h3>
            <span className="muted" style={{fontSize:12}}>الرصيد الحالي {payment.balance.toFixed(2)} ج.م</span>
          </div>
          <div className="form-grid">
            <div className="field field--plain">
              <label htmlFor="payment-amount">المبلغ</label>
              <input id="payment-amount" type="number" min="0.01" step="0.01" required value={payment.amount} onChange={(e) => setPayment({...payment, amount: e.target.value})}/>
            </div>
            <div className="field field--plain">
              <label htmlFor="payment-date">التاريخ</label>
              <input id="payment-date" type="date" value={payment.date} onChange={(e) => setPayment({...payment, date: e.target.value})}/>
            </div>
            <div className="field field--plain">
              <label htmlFor="payment-method">طريقة الدفع</label>
              <select id="payment-method" value={payment.method} onChange={(e) => setPayment({...payment, method: e.target.value})}>
                <option value="Cash">نقدي</option>
                <option value="BankTransfer">تحويل بنكي</option>
                <option value="Cheque">شيك</option>
              </select>
            </div>
            <div className="field field--plain">
              <label htmlFor="payment-reference">رقم الشيك أو التحويل</label>
              <input id="payment-reference" maxLength={80} value={payment.reference} onChange={(e) => setPayment({...payment, reference: e.target.value})}/>
            </div>
          </div>
          <div className="field field--plain">
            <label htmlFor="payment-notes">ملاحظات</label>
            <input id="payment-notes" maxLength={500} value={payment.notes} onChange={(e) => setPayment({...payment, notes: e.target.value})}/>
          </div>
          <div className="form-actions">
            <button className="btn btn--primary" type="submit" disabled={busy}>حفظ الدفعة</button>
            <button className="btn btn--ghost" type="button" disabled={busy} onClick={() => setPayment(null)}>إلغاء</button>
          </div>
        </form>}

        {history && <div className="card">
          <div className="card__header">
            <h3 style={{fontSize:16}}>كشف دفعات {history.name}</h3>
            <button type="button" className="btn btn--ghost" onClick={() => setHistory(null)}>إغلاق</button>
          </div>
          {history.rows.length === 0 ? <div className="empty">لا توجد دفعات لهذا المورد.</div> : <div className="table-wrap"><table><thead><tr><th>التاريخ</th><th>المبلغ</th><th>الطريقة</th><th>المرجع</th><th>سجّلها</th><th>ملاحظات</th></tr></thead>
            <tbody>{history.rows.map((row) => <tr key={row.id}>
              <td>{new Date(row.date).toLocaleDateString('ar-EG')}</td>
              <td style={{fontWeight:600}}>{row.amount.toFixed(2)} ج.م</td>
              <td>{row.methodLabel}</td>
              <td className="muted">{row.reference ?? '—'}</td>
              <td className="muted">{row.userName}</td>
              <td className="muted">{row.notes ?? '—'}</td>
            </tr>)}</tbody>
          </table></div>}
        </div>}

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
