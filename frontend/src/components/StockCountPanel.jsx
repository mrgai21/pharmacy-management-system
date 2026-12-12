import { useEffect, useState } from 'react';
import { api } from '../api/client';

const quantity = (value) => value.toLocaleString('ar-EG', { maximumFractionDigits: 3 });

export function StockCountPanel({ batch, onClose, onRefresh }) {
    const [count, setCount] = useState('');
    const [reason, setReason] = useState('');
    const [error, setError] = useState(null);
    const [historyError, setHistoryError] = useState(null);
    const [saved, setSaved] = useState(null);
    const [loading, setLoading] = useState(false);
    const [stale, setStale] = useState(false);
    const [page, setPage] = useState(1);
    const [history, setHistory] = useState(null);
    useEffect(() => {
        let active = true;
        setHistoryError(null);
        api.stockAdjustments(batch.stockId, page).then((data) => {
            if (active) setHistory(data);
        }).catch(() => {
            if (active) setHistoryError('تعذر تحميل سجل التسويات.');
        });
        return () => { active = false; };
    }, [batch.stockId, page, saved]);
    const difference = count === '' ? null : Math.round((Number(count) - batch.quantity) * 1000) / 1000;
    async function submit(event) {
        event.preventDefault();
        if (difference === null || difference === 0 || stale || loading) return;
        setLoading(true);
        setError(null);
        try {
            const entry = await api.reconcileStock(batch.stockId, {
                expectedQuantity: batch.quantity, countedQuantity: Number(count), reason: reason.trim()
            });
            setSaved(entry);
            setCount('');
            setReason('');
            setPage(1);
            if (!await onRefresh()) setStale(true);
        } catch (exception) {
            setStale(exception.status === 409);
            setError(Object.values(exception.fieldErrors ?? {}).flat()[0] ?? exception.message ?? 'تعذر حفظ التسوية.');
        } finally {
            setLoading(false);
        }
    }
    async function refresh() {
        setLoading(true);
        try {
            if (!await onRefresh()) throw new Error();
            setCount('');
            setError(null);
            setStale(false);
        } catch {
            setError('تعذر تحديث الكمية. أعد المحاولة قبل تسجيل التسوية.');
        } finally { setLoading(false); }
    }
    return (<div className="card">
      <div className="card__header">
        <div>
          <h3 style={{ fontSize: 16 }}>تسوية الجرد: {batch.batch ?? `دفعة ${batch.stockId}`}</h3>
          <div className="muted">{batch.branchName} · المسجّل {quantity(batch.quantity)} {batch.minUnitLabel}</div>
        </div>
        <button type="button" className="btn btn--ghost" disabled={loading} onClick={onClose}>إغلاق</button>
      </div>
      {error && <p className="alert alert--error" role="alert">{error}</p>}
      {saved && !error && <p className="alert alert--success" role="status">تمت التسوية من {quantity(saved.previousQuantity)} إلى {quantity(saved.countedQuantity)} {batch.minUnitLabel}.</p>}
      <form onSubmit={submit}>
        <div className="form-grid">
          <div className="field field--plain"><label htmlFor="stock-count">الكمية الفعلية ({batch.minUnitLabel})</label>
            <input id="stock-count" type="number" min="0" step="0.001" required value={count} onChange={(event) => setCount(event.target.value)}/>
          </div>
          <div className="field field--plain"><label htmlFor="stock-count-reason">سبب التسوية</label>
            <input id="stock-count-reason" required maxLength={300} value={reason} onChange={(event) => setReason(event.target.value)}/>
          </div>
        </div>
        <div className="form-actions">
          <button className="btn btn--primary" type="submit" disabled={loading || stale || !difference || !reason.trim()}>حفظ التسوية</button>
          {stale && <button className="btn btn--ghost" type="button" disabled={loading} onClick={refresh}>تحديث الكمية</button>}
          {difference !== null && <span className="muted">الفرق: <bdi>{difference > 0 ? '+' : ''}{quantity(difference)}</bdi> {batch.minUnitLabel}</span>}
        </div>
      </form>
      <div className="section-title"><h3 style={{ fontSize: 16 }}>سجل تسويات الدفعة</h3></div>
      {historyError ? <p role="alert">{historyError}</p> : !history ? <p className="muted">جارٍ التحميل…</p> : history.items.length === 0 ? <p className="muted">لا توجد تسويات مسجلة لهذه الدفعة.</p> : <>
        <div className="table-wrap"><table><thead><tr><th>التاريخ</th><th>الموظف</th><th>قبل</th><th>بعد</th><th>الفرق</th><th>السبب</th></tr></thead>
          <tbody>{history.items.map((entry) => <tr key={entry.id}>
            <td>{new Date(entry.recordedAt).toLocaleString('ar-EG')}</td><td>{entry.employee}</td>
            <td>{quantity(entry.previousQuantity)}</td><td>{quantity(entry.countedQuantity)}</td>
            <td><bdi>{quantity(entry.difference)}</bdi></td><td style={{ overflowWrap: 'anywhere' }}>{entry.reason}</td>
          </tr>)}</tbody></table></div>
        <div className="form-actions">
          <button className="btn btn--ghost" type="button" disabled={!history.hasPreviousPage} onClick={() => setPage(page - 1)}>السابق</button>
          <button className="btn btn--ghost" type="button" disabled={!history.hasNextPage} onClick={() => setPage(page + 1)}>التالي</button>
        </div>
      </>}
    </div>);
}
