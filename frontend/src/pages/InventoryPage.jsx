import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { useAuth } from '../auth/AuthContext';
import { InventoryAlertsPanel } from '../components/InventoryAlertsPanel';
import { api, ApiError } from '../api/client';
export function InventoryPage() {
    const { user } = useAuth();
    const canReview = ['Administrator', 'Pharmacist', 'Supervisor'].includes(user?.role);
    const [tab, setTab] = useState('stock');
    const [batches, setBatches] = useState([]);
    const [includeExpired, setIncludeExpired] = useState(false);
    const [error, setError] = useState(null);
    useEffect(() => {
        if (tab !== 'stock') return;
        setError(null);
        api
            .inventoryStock(includeExpired)
            .then((data) => setBatches(data.items))
            .catch((exception) => setError(exception instanceof ApiError ? exception.message : 'تعذر تحميل المخزون.'));
    }, [includeExpired, tab]);
    return (<>
      <div className="card__header" style={{ marginBottom: 0 }}>
        <div>
          <h2 className="page-title">المخزون</h2>
          <div className="page-subtitle">كل الدفعات في الفرع، الأقرب انتهاءً أولاً</div>
        </div>
        {tab === 'stock' && <label style={{ display: 'flex', gap: 8, alignItems: 'center', fontSize: 13 }}>
          <input type="checkbox" checked={includeExpired} onChange={(event) => setIncludeExpired(event.target.checked)}/>
          إظهار المنتهية
        </label>}
      </div>

      {canReview && <div className="card" style={{ display: 'flex', gap: 8, flexWrap: 'wrap' }}>
        {[['stock', 'الدفعات'], ['alerts', 'تنبيهات المخزون'], ['reorder', 'اقتراحات إعادة الطلب']].map(([key, label]) =>
          <button key={key} type="button" className={`btn ${tab === key ? 'btn--primary' : 'btn--ghost'}`}
            aria-pressed={tab === key} onClick={() => setTab(key)}>{label}</button>)}
      </div>}
      {tab !== 'stock' ? <InventoryAlertsPanel key={tab} mode={tab}/> : <>
      {error && <div className="alert alert--error">{error}</div>}

      <div className="card">
        {batches.length === 0 ? (<div className="empty">لا توجد دفعات لعرضها.</div>) : (<div className="table-wrap">
            <table>
              <thead>
                <tr>
                  <th>الصنف</th>
                  <th>الدفعة</th>
                  <th>الانتهاء</th>
                  <th>الكمية</th>
                  <th>الفرع</th>
                  <th>الحالة</th>
                </tr>
              </thead>
              <tbody>
                {batches.map((row) => (<tr key={row.stockId}>
                    <td>
                      <Link className="link-button" to={`/items/${row.itemId}/stock`}>{row.itemNameAr}</Link>
                      <div className="muted" style={{ fontSize: 12 }}>
                        {row.itemCode}
                      </div>
                    </td>
                    <td>{row.batch ?? '—'}</td>
                    <td>{new Date(row.expDate).toLocaleDateString('ar-EG')}</td>
                    <td style={{ fontWeight: 600 }}>
                      {row.quantity.toLocaleString('ar-EG')} {row.minUnitLabel}
                    </td>
                    <td className="muted">{row.branchName}</td>
                    <td>
                      {row.isExpired ? (<span className="badge badge--danger">منتهية</span>) : row.daysToExpiry <= 90 ? (<span className="badge badge--warning">قريبة الانتهاء</span>) : (<span className="badge badge--success">سارية</span>)}
                    </td>
                  </tr>))}
              </tbody>
            </table>
          </div>)}
      </div>
      </>}
    </>);
}
