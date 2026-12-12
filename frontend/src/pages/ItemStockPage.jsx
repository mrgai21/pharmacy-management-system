import { useCallback, useEffect, useState } from 'react';
import { Link, useParams } from 'react-router-dom';
import { api, ApiError } from '../api/client';
import { useAuth } from '../auth/AuthContext';
import { StockCountPanel } from '../components/StockCountPanel';
export function ItemStockPage() {
    const { id } = useParams();
    const itemId = Number(id);
    const { user } = useAuth();
    const canAdjust = ['Administrator', 'Pharmacist', 'Supervisor'].includes(user?.role);
    const [selected, setSelected] = useState(null);
    const [item, setItem] = useState(null);
    const [batches, setBatches] = useState([]);
    const [includeExpired, setIncludeExpired] = useState(true);
    const [error, setError] = useState(null);
    const [saved, setSaved] = useState(null);
    const [batch, setBatch] = useState('');
    const [expDate, setExpDate] = useState('');
    const [quantity, setQuantity] = useState('0');
    const [cost, setCost] = useState('0');
    const [saving, setSaving] = useState(false);
    const load = useCallback(async () => {
        try {
            const [detail, stock] = await Promise.all([api.item(itemId), api.itemStock(itemId, includeExpired)]);
            setItem(detail);
            setBatches(stock.items);
            return true;
        }
        catch (exception) {
            setError(exception instanceof ApiError ? exception.message : 'تعذر تحميل بيانات الصنف.');
            return false;
        }
    }, [itemId, includeExpired]);
    useEffect(() => {
        void load();
    }, [load]);
    async function addBatch(event) {
        event.preventDefault();
        setSaving(true);
        setError(null);
        setSaved(null);
        try {
            await api.addStock({
                itemId,
                branchId: 1,
                batch: batch.trim() || null,
                expDate: new Date(expDate).toISOString(),
                quantity: Number(quantity),
                costPerBaseUnit: Number(cost)
            });
            setSaved('تمت إضافة الدفعة إلى المخزون.');
            setBatch('');
            setExpDate('');
            setQuantity('0');
            setCost('0');
            await load();
        }
        catch (exception) {
            setError(exception instanceof ApiError ? exception.message : 'تعذر إضافة الدفعة.');
        }
        finally {
            setSaving(false);
        }
    }
    return (<>
      <div className="card__header" style={{ marginBottom: 0 }}>
        <div>
          <h2 className="page-title">{item ? item.nameAr : 'دفعات المخزون'}</h2>
          <div className="page-subtitle">
            {item ? `${item.code} — الرصيد الحالي ${item.totalQuantity.toLocaleString('ar-EG')} ${item.minUnitLabel}` : ''}
          </div>
        </div>
        <Link className="btn btn--ghost" to="/items">
          رجوع للأصناف
        </Link>
      </div>

      {error && <div className="alert alert--error">{error}</div>}
      {saved && <div className="alert alert--success">{saved}</div>}

      <div className="card">
        <div className="card__header">
          <h3 style={{ fontSize: 16 }}>الدفعات</h3>
          <label style={{ display: 'flex', gap: 8, alignItems: 'center', fontSize: 13 }}>
            <input type="checkbox" checked={includeExpired} onChange={(event) => setIncludeExpired(event.target.checked)}/>
            إظهار المنتهية
          </label>
        </div>

        {batches.length === 0 ? (<div className="empty">
            <strong>لا توجد دفعات مسجلة</strong>
            <span className="muted">أضف أول دفعة من النموذج أدناه.</span>
          </div>) : (<div className="table-wrap">
            <table>
              <thead>
                <tr>
                  <th>الدفعة</th>
                  <th>تاريخ الانتهاء</th>
                  <th>الكمية</th>
                  <th>تكلفة الوحدة</th>
                  <th>الفرع</th>
                  <th>الحالة</th>
                  {canAdjust && <th>الجرد</th>}
                </tr>
              </thead>
              <tbody>
                {batches.map((row) => (<tr key={row.stockId}>
                    <td>{row.batch ?? '—'}</td>
                    <td>{new Date(row.expDate).toLocaleDateString('ar-EG')}</td>
                    <td style={{ fontWeight: 600 }}>
                      {row.quantity.toLocaleString('ar-EG')} {row.minUnitLabel}
                    </td>
                    <td>{row.costPerBaseUnit.toFixed(2)}</td>
                    <td className="muted">{row.branchName}</td>
                    <td>
                      {row.isExpired ? (<span className="badge badge--danger">منتهية</span>) : row.daysToExpiry <= 90 ? (<span className="badge badge--warning">قاربت على الانتهاء ({row.daysToExpiry} يوم)</span>) : (<span className="badge badge--success">سارية</span>)}
                    </td>
                    {canAdjust && <td><button type="button" className="link-button" onClick={() => setSelected(row.stockId)}>تسوية الجرد</button></td>}
                  </tr>))}
              </tbody>
            </table>
          </div>)}
      </div>

      {canAdjust && batches.find((row) => row.stockId === selected) && (
        <StockCountPanel key={selected} batch={batches.find((row) => row.stockId === selected)}
          onRefresh={load} onClose={() => setSelected(null)} />
      )}

      {canAdjust && <form className="card" onSubmit={addBatch}>
        <div className="card__header">
          <h3 style={{ fontSize: 16 }}>إضافة دفعة (رصيد افتتاحي أو تسوية)</h3>
        </div>
        <div className="form-grid form-grid--three">
          <div className="field field--plain">
            <label htmlFor="batch">رقم الدفعة</label>
            <input id="batch" value={batch} onChange={(event) => setBatch(event.target.value)}/>
          </div>
          <div className="field field--plain">
            <label htmlFor="expDate">تاريخ الانتهاء</label>
            <input id="expDate" type="date" value={expDate} onChange={(event) => setExpDate(event.target.value)} required/>
          </div>
          <div className="field field--plain">
            <label htmlFor="quantity">الكمية ({item?.minUnitLabel ?? 'وحدة'})</label>
            <input id="quantity" type="number" min={0} step="0.001" value={quantity} onChange={(event) => setQuantity(event.target.value)}/>
          </div>
          <div className="field field--plain">
            <label htmlFor="cost">تكلفة الوحدة</label>
            <input id="cost" type="number" min={0} step="0.01" value={cost} onChange={(event) => setCost(event.target.value)}/>
          </div>
        </div>
        <div className="form-actions">
          <button className="btn btn--primary" type="submit" disabled={saving}>
            {saving ? 'جارٍ الحفظ…' : 'إضافة الدفعة'}
          </button>
        </div>
      </form>}
    </>);
}
