import { useCallback, useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { api } from '../api/client';

const labels = { LowStock: 'أقل من الحد الأدنى', NearExpiry: 'قريب الانتهاء', Expired: 'منتهي الصلاحية' };
const number = (value) => value.toLocaleString('ar-EG', { maximumFractionDigits: 3 });
const day = (value) => value ? new Date(value).toLocaleDateString('ar-EG') : 'غير محدد';
const itemLink = (row) => <Link className="link-button" to={`/items/${row.itemId}/stock`}>{row.itemName}</Link>;

export function InventoryAlertsPanel({ mode }) {
    const [page, setPage] = useState(1);
    const [unreadOnly, setUnreadOnly] = useState(false);
    const [data, setData] = useState(null);
    const [error, setError] = useState(null);
    const [busyId, setBusyId] = useState(null);
    const [loading, setLoading] = useState(true);
    const alerts = mode === 'alerts';
    const load = useCallback(async () => {
        setLoading(true);
        setError(null);
        try {
            setData(alerts ? await api.inventoryAlerts(page, unreadOnly) : await api.reorderSuggestions());
        } catch (e) {
            setData(null);
            setError(e.message || 'تعذر تحميل البيانات.');
        } finally { setLoading(false); }
    }, [alerts, page, unreadOnly]);
    useEffect(() => { void load(); }, [load]);
    async function markRead(id) {
        setBusyId(id);
        setError(null);
        try {
            await api.markInventoryAlertRead(id);
            if (unreadOnly && data.items.length === 1 && page > 1) setPage(page - 1);
            else await load();
        } catch (e) { setError(e.message || 'تعذر تحديث التنبيه.'); }
        finally { setBusyId(null); }
    }
    const rows = (alerts ? data?.items : data) ?? [];
    return (<div className="card">
      <div className="card__header">
        <div>
          <h3 style={{ fontSize: 16 }}>{alerts ? 'سجل تنبيهات المخزون' : 'اقتراحات إعادة الطلب'}</h3>
          <div className="muted">{alerts ? 'يُفحص المخزون تلقائياً. القراءة لا تغلق التنبيه.' : 'الكمية المقترحة تكمل الحد الأدنى للأصناف المسجلة في كل فرع. الكمية المنتهية لا تُحسب ولا تُنشأ أوامر شراء تلقائياً.'}</div>
        </div>
        <button type="button" className="btn btn--ghost" disabled={loading} onClick={load}>تحديث القائمة</button>
      </div>
      {alerts && <label style={{ display: 'flex', alignItems: 'center', gap: 8, marginBottom: 12 }}>
        <input type="checkbox" checked={unreadOnly} onChange={(e) => { setUnreadOnly(e.target.checked); setPage(1); }}/>
        غير المقروءة فقط
      </label>}
      {error && <div className="alert alert--error" role="alert">{error}</div>}
      {loading ? <p className="muted">جارٍ التحميل…</p> : !data ? null : rows.length === 0 ? <div className="empty">{alerts ? 'لا توجد تنبيهات في هذه القائمة.' : 'لا توجد أصناف تحتاج إلى إعادة طلب.'}</div> : <div className="table-wrap">
        {alerts ? <table><thead><tr><th>الصنف</th><th>الفرع</th><th>التنبيه</th><th>التفاصيل</th><th>ظهر في</th><th>الحالة</th><th>القراءة</th></tr></thead>
          <tbody>{rows.map((row) => <tr key={row.id}>
            <td>{itemLink(row)}</td><td>{row.branch}</td><td>{labels[row.kind]}</td>
            <td>{number(row.quantity)} {row.unit}{row.minimumQuantity != null ? ` / الحد ${number(row.minimumQuantity)}` : ` · ${row.batch ?? 'دفعة بلا رقم'} · ${day(row.expiry)}`}</td>
            <td>{day(row.raisedAt)}</td><td>{row.resolvedAt ? `انتهى ${day(row.resolvedAt)}` : 'قائم'}</td>
            <td>{row.isRead ? 'مقروء' : <button type="button" className="link-button" disabled={busyId !== null} onClick={() => markRead(row.id)}>تعليم كمقروء</button>}</td>
          </tr>)}</tbody></table> : <table><thead><tr><th>الصنف</th><th>الفرع</th><th>الصالح للبيع</th><th>الحد الأدنى</th><th>المقترح طلبه</th></tr></thead>
          <tbody>{rows.map((row) => <tr key={`${row.itemId}:${row.branchId}`}>
            <td>{itemLink(row)} <span className="muted">{row.itemCode}</span></td><td>{row.branch}</td>
            <td>{number(row.sellableQuantity)} {row.unit}</td><td>{number(row.minimumQuantity)} {row.unit}</td><td>{number(row.suggestedQuantity)} {row.unit}</td>
          </tr>)}</tbody></table>}
      </div>}
      {alerts && data && !loading && <div className="form-actions">
        <button type="button" className="btn btn--ghost" disabled={!data.hasPreviousPage || busyId !== null} onClick={() => setPage(page - 1)}>السابق</button>
        <button type="button" className="btn btn--ghost" disabled={!data.hasNextPage || busyId !== null} onClick={() => setPage(page + 1)}>التالي</button>
      </div>}
    </div>);
}
