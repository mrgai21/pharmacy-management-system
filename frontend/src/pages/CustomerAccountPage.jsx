import { useCallback, useEffect, useMemo, useState } from 'react';
import { Link, useParams } from 'react-router-dom';
import { api, ApiError } from '../api/client';
import { useAuth } from '../auth/AuthContext';
const money = (value) => `${Number(value ?? 0).toFixed(2)} ج.م`;
const toDateInput = (date) => {
    const local = new Date(date.getTime() - date.getTimezoneOffset() * 60000);
    return local.toISOString().slice(0, 10);
};
const today = new Date();
const monthStart = new Date(today.getFullYear(), today.getMonth(), 1);
const presets = [
    { label: 'هذا الشهر', from: toDateInput(monthStart), to: toDateInput(today) },
    { label: 'آخر 30 يوم', from: toDateInput(new Date(today.getTime() - 29 * 86400000)), to: toDateInput(today) },
    { label: 'كل الفترة', from: '', to: '' }
];
export function CustomerAccountPage() {
    const { id } = useParams();
    const customerId = Number(id);
    const { user } = useAuth();
    const [from, setFrom] = useState(presets[0].from);
    const [to, setTo] = useState(presets[0].to);
    const [account, setAccount] = useState(null);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState(null);
    const [notice, setNotice] = useState(null);
    const [fieldErrors, setFieldErrors] = useState({});
    const [busy, setBusy] = useState(false);
    const [payment, setPayment] = useState({ amount: '', method: 'Cash', note: '' });
    const [adjustment, setAdjustment] = useState({ amount: '', note: '' });
    const load = useCallback(async () => {
        setLoading(true);
        setError(null);
        try {
            setAccount(await api.customerAccount(customerId, { from, to }));
        }
        catch (exception) {
            setError(exception instanceof ApiError ? exception.message : 'تعذر تحميل حساب المريض.');
        }
        finally {
            setLoading(false);
        }
    }, [customerId, from, to]);
    useEffect(() => {
        void load();
    }, [load]);
    const isAdmin = user?.role === 'Administrator';
    const owed = account?.balance ?? 0;
    const rows = useMemo(() => account?.entries ?? [], [account]);
    async function recordPayment(event) {
        event.preventDefault();
        setBusy(true);
        setError(null);
        setNotice(null);
        setFieldErrors({});
        try {
            const updated = await api.recordCustomerPayment(customerId, {
                amount: Number(payment.amount) || 0,
                method: payment.method,
                note: payment.note || null
            });
            setAccount(updated);
            setPayment({ amount: '', method: payment.method, note: '' });
            setNotice('تم تسجيل الدفعة على حساب المريض.');
        }
        catch (exception) {
            if (exception instanceof ApiError) {
                setError(exception.message);
                setFieldErrors(exception.fieldErrors);
            }
            else {
                setError('تعذر تسجيل الدفعة.');
            }
        }
        finally {
            setBusy(false);
        }
    }
    async function saveAdjustment(event) {
        event.preventDefault();
        setBusy(true);
        setError(null);
        setNotice(null);
        setFieldErrors({});
        try {
            const updated = await api.adjustCustomerAccount(customerId, {
                amount: Number(adjustment.amount) || 0,
                note: adjustment.note
            });
            setAccount(updated);
            setAdjustment({ amount: '', note: '' });
            setNotice('تم تسجيل التسوية على الحساب.');
        }
        catch (exception) {
            if (exception instanceof ApiError) {
                setError(exception.message);
                setFieldErrors(exception.fieldErrors);
            }
            else {
                setError('تعذر تسجيل التسوية.');
            }
        }
        finally {
            setBusy(false);
        }
    }
    if (loading && !account) {
        return (<div className="card">
        <div className="empty">جارٍ التحميل…</div>
      </div>);
    }
    if (!account) {
        return (<>
        {error && <div className="alert alert--error">{error}</div>}
        <div className="card">
          <div className="empty">
            <strong>لم يتم العثور على المريض</strong>
            <Link to="/customers" className="btn btn--ghost">
              رجوع للقائمة
            </Link>
          </div>
        </div>
      </>);
    }
    return (<>
      <div className="card__header" style={{ marginBottom: 0 }}>
        <div>
          <h2 className="page-title">حساب المريض</h2>
          <div className="page-subtitle">
            {account.fullName} — كود {account.code}
            {account.phone ? ` — ${account.phone}` : ''}
            {account.isActive ? '' : ' — الحساب موقوف'}
          </div>
        </div>
        <div style={{ display: 'flex', gap: 8 }}>
          <Link to={`/customers/${account.customerId}`} className="btn btn--ghost">
            تعديل البيانات
          </Link>
          <Link to="/customers" className="btn btn--ghost">
            رجوع للقائمة
          </Link>
        </div>
      </div>

      {error && <div className="alert alert--error">{error}</div>}
      {notice && <div className="alert alert--success">{notice}</div>}

      <div className="kpi-grid">
        <div className="kpi">
          <span className="muted">الرصيد المستحق على المريض</span>
          <span className="kpi__value" style={{ color: owed > 0 ? 'var(--danger)' : undefined }}>
            {money(owed)}
          </span>
          <span className="muted" style={{ fontSize: 12 }}>
            {owed > 0 ? 'مطلوب سداده' : owed < 0 ? 'رصيد لصالح المريض' : 'الحساب مسدّد بالكامل'}
          </span>
        </div>
        <div className="kpi">
          <span className="muted">حد الائتمان المتفق عليه</span>
          <span className="kpi__value">{account.creditLimit > 0 ? money(account.creditLimit) : 'بلا حد'}</span>
          <span className="muted" style={{ fontSize: 12 }}>
            {account.creditLimit > 0 ? 'أقصى ما يُسمح به على الحساب' : 'البيع الآجل مفتوح لهذا المريض'}
          </span>
        </div>
        <div className="kpi">
          <span className="muted">المتاح على الحساب الآن</span>
          <span className="kpi__value" style={{ color: (account.availableCredit ?? 0) < 0 ? 'var(--danger)' : undefined }}>
            {account.availableCredit === null ? '—' : money(account.availableCredit)}
          </span>
          <span className="muted" style={{ fontSize: 12 }}>
            {account.availableCredit === null
            ? 'لا يوجد حد مسجّل'
            : account.availableCredit < 0
                ? 'تجاوز الحد المتفق عليه'
                : 'يمكن البيع عليه آجل حتى هذا المبلغ'}
          </span>
        </div>
        <div className="kpi">
          <span className="muted">مدفوعات الفترة</span>
          <span className="kpi__value">{money(account.totalPayments)}</span>
          <span className="muted" style={{ fontSize: 12 }}>
            مقابل {money(account.totalCharges)} فواتير ومرتجعات
          </span>
        </div>
      </div>

      <div className="card">
        <div className="toolbar">
          <div className="field field--plain">
            <label htmlFor="from">من تاريخ</label>
            <input id="from" type="date" value={from} onChange={(event) => setFrom(event.target.value)}/>
          </div>
          <div className="field field--plain">
            <label htmlFor="to">إلى تاريخ</label>
            <input id="to" type="date" value={to} onChange={(event) => setTo(event.target.value)}/>
          </div>
          <div style={{ display: 'flex', gap: 8, alignSelf: 'flex-end' }}>
            {presets.map((preset) => (<button key={preset.label} type="button" className="btn btn--ghost" onClick={() => {
                setFrom(preset.from);
                setTo(preset.to);
            }}>
                {preset.label}
              </button>))}
          </div>
        </div>
      </div>

      <div className="card">
        <div className="card__header">
          <h3 style={{ fontSize: 16 }}>كشف الحساب</h3>
          <span className="muted" style={{ fontSize: 12 }}>
            {account.openingBalance !== 0 ? `رصيد سابق: ${money(account.openingBalance)}` : 'يبدأ من أول حركة'}
          </span>
        </div>

        {rows.length === 0 ? (<div className="empty">
            <strong>لا توجد حركات على الحساب في هذه الفترة</strong>
            <span className="muted">البيع الآجل والدفعات والمرتجعات تظهر هنا.</span>
          </div>) : (<div className="table-wrap">
            <table>
              <thead>
                <tr>
                  <th>التاريخ</th>
                  <th>الحركة</th>
                  <th>المرجع</th>
                  <th>عليه</th>
                  <th>له</th>
                  <th>الرصيد</th>
                  <th>الموظف</th>
                  <th>ملاحظة</th>
                </tr>
              </thead>
              <tbody>
                {rows.map((entry) => (<tr key={entry.id}>
                    <td className="muted">{new Date(entry.date).toLocaleString('ar-EG', { dateStyle: 'short', timeStyle: 'short' })}</td>
                    <td>
                      <span className={`badge ${entry.amount >= 0 ? 'badge--warning' : 'badge--success'}`}>{entry.typeLabel}</span>
                    </td>
                    <td className="muted">{entry.reference ?? '—'}</td>
                    <td style={{ fontWeight: entry.amount > 0 ? 600 : 400 }}>
                      {entry.amount > 0 ? money(entry.amount) : '—'}
                    </td>
                    <td style={{ fontWeight: entry.amount < 0 ? 600 : 400 }}>
                      {entry.amount < 0 ? money(-entry.amount) : '—'}
                    </td>
                    <td style={{ fontWeight: 600 }}>{money(entry.balance)}</td>
                    <td className="muted">{entry.userName || '—'}</td>
                    <td className="muted">{entry.note ?? '—'}</td>
                  </tr>))}
              </tbody>
            </table>
          </div>)}
      </div>

      <div style={{ display: 'grid', gridTemplateColumns: isAdmin ? '1fr 1fr' : '1fr', gap: 16 }}>
        <form className="card" onSubmit={recordPayment}>
          <div className="card__header">
            <h3 style={{ fontSize: 16 }}>تسجيل دفعة</h3>
            <span className="muted" style={{ fontSize: 12 }}>المستحق الآن {money(owed)}</span>
          </div>

          <div className="form-grid">
            <div className="field field--plain">
              <label htmlFor="amount">المبلغ</label>
              <input id="amount" type="number" min={0} step="0.01" value={payment.amount} onChange={(event) => setPayment({ ...payment, amount: event.target.value })} required/>
              {fieldErrors.amount && <span className="field__error">{fieldErrors.amount[0]}</span>}
            </div>
            <div className="field field--plain">
              <label htmlFor="method">طريقة الدفع</label>
              <select id="method" value={payment.method} onChange={(event) => setPayment({ ...payment, method: event.target.value })}>
                <option value="Cash">نقدي (يدخل الدرج)</option>
                <option value="Visa">فيزا</option>
              </select>
            </div>
          </div>

          <div className="field field--plain" style={{ marginTop: 12 }}>
            <label htmlFor="paymentNote">ملاحظة (اختياري)</label>
            <input id="paymentNote" value={payment.note} onChange={(event) => setPayment({ ...payment, note: event.target.value })} placeholder="مثال: دفعة من المريض عند الزيارة"/>
          </div>

          <div className="form-actions">
            <button type="submit" className="btn btn--primary" disabled={busy || owed <= 0}>
              {busy ? 'جارٍ الحفظ…' : 'تسجيل الدفعة'}
            </button>
            {fieldErrors.shift && <span className="field__error">{fieldErrors.shift[0]}</span>}
          </div>
        </form>

        {isAdmin && (<form className="card" onSubmit={saveAdjustment}>
            <div className="card__header">
              <h3 style={{ fontSize: 16 }}>تسوية الحساب</h3>
              <span className="muted" style={{ fontSize: 12 }}>للمدير فقط</span>
            </div>

            <div className="form-grid">
              <div className="field field--plain">
                <label htmlFor="adjustAmount">المبلغ</label>
                <input id="adjustAmount" type="number" step="0.01" value={adjustment.amount} onChange={(event) => setAdjustment({ ...adjustment, amount: event.target.value })} placeholder="بالسالب لتخفيض المديونية" required/>
                {fieldErrors.amount && <span className="field__error">{fieldErrors.amount[0]}</span>}
              </div>
              <div className="field field--plain">
                <label htmlFor="adjustNote">السبب</label>
                <input id="adjustNote" value={adjustment.note} onChange={(event) => setAdjustment({ ...adjustment, note: event.target.value })} required/>
                {fieldErrors.note && <span className="field__error">{fieldErrors.note[0]}</span>}
              </div>
            </div>

            <div className="form-actions">
              <button type="submit" className="btn btn--ghost" disabled={busy}>
                {busy ? 'جارٍ الحفظ…' : 'تسجيل التسوية'}
              </button>
            </div>
          </form>)}
      </div>
    </>);
}
