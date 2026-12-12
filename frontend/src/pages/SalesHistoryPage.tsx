import { useCallback, useEffect, useState } from 'react';
import { api, ApiError } from '../api/client';
import type { PagedResult, Sale, SaleSummary, SalesSummary } from '../api/types';

function toDateInput(date: Date) {
  return date.toISOString().slice(0, 10);
}

const today = new Date();

const presets = [
  { label: 'اليوم', from: toDateInput(today), to: toDateInput(today) },
  { label: 'آخر 7 أيام', from: toDateInput(new Date(today.getTime() - 6 * 86400000)), to: toDateInput(today) },
  {
    label: 'هذا الشهر',
    from: toDateInput(new Date(today.getFullYear(), today.getMonth(), 1)),
    to: toDateInput(today)
  },
  { label: 'الكل', from: '', to: '' }
];

export function SalesHistoryPage() {
  const [from, setFrom] = useState(presets[0].from);
  const [to, setTo] = useState(presets[0].to);
  const [paymentType, setPaymentType] = useState('');
  const [search, setSearch] = useState('');
  const [page, setPage] = useState(1);
  const [result, setResult] = useState<PagedResult<SaleSummary> | null>(null);
  const [selected, setSelected] = useState<Sale | null>(null);
  const [summary, setSummary] = useState<SalesSummary | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [loading, setLoading] = useState(true);

  const load = useCallback(async () => {
    setLoading(true);
    setError(null);

    try {
      const [page1, totals] = await Promise.all([
        api.sales({ from, to, paymentType, search, page, pageSize: 10 }),
        api.salesSummary({ from, to, paymentType, search })
      ]);

      setResult(page1);
      setSummary(totals);
    } catch (exception) {
      setError(exception instanceof ApiError ? exception.message : 'تعذر تحميل سجل المبيعات.');
    } finally {
      setLoading(false);
    }
  }, [from, to, paymentType, search, page]);

  useEffect(() => {
    const timer = setTimeout(load, 250);
    return () => clearTimeout(timer);
  }, [load]);

  async function openSale(id: number) {
    try {
      setSelected(await api.sale(id));
    } catch (exception) {
      setError(exception instanceof ApiError ? exception.message : 'تعذر تحميل الفاتورة.');
    }
  }

  return (
    <>
      <div className="card__header" style={{ marginBottom: 0 }}>
        <div>
          <h2 className="page-title">سجل المبيعات</h2>
          <div className="page-subtitle">
            {result ? `${result.totalCount} فاتورة` : 'جارٍ التحميل…'} — اضغط على أي فاتورة لعرض تفاصيلها
          </div>
        </div>
      </div>

      <div className="kpi-grid">
        <div className="kpi">
          <span className="muted">إجمالي المبيعات</span>
          <span className="kpi__value">{(summary?.totalAmount ?? 0).toFixed(2)} ج.م</span>
        </div>
        <div className="kpi">
          <span className="muted">عدد عمليات البيع</span>
          <span className="kpi__value">{summary?.salesCount ?? 0}</span>
        </div>
        <div className="kpi">
          <span className="muted">متوسط قيمة العملية</span>
          <span className="kpi__value">{(summary?.averageSale ?? 0).toFixed(2)} ج.م</span>
        </div>
      </div>

      <div className="card">
        <div style={{ display: 'flex', gap: 8, flexWrap: 'wrap', marginBottom: 14 }}>
          {presets.map((preset) => (
            <button
              key={preset.label}
              type="button"
              className={`btn ${from === preset.from && to === preset.to ? 'btn--primary' : 'btn--ghost'}`}
              onClick={() => {
                setPage(1);
                setFrom(preset.from);
                setTo(preset.to);
              }}
            >
              {preset.label}
            </button>
          ))}
        </div>

        <div className="toolbar">
          <div className="field field--plain">
            <label htmlFor="from">من تاريخ</label>
            <input id="from" type="date" value={from} onChange={(event) => { setPage(1); setFrom(event.target.value); }} />
          </div>
          <div className="field field--plain">
            <label htmlFor="to">إلى تاريخ</label>
            <input id="to" type="date" value={to} onChange={(event) => { setPage(1); setTo(event.target.value); }} />
          </div>
          <div className="field field--plain">
            <label htmlFor="payment">طريقة الدفع</label>
            <select id="payment" value={paymentType} onChange={(event) => { setPage(1); setPaymentType(event.target.value); }}>
              <option value="">كل الطرق</option>
              <option value="Cash">كاش</option>
              <option value="Visa">فيزا</option>
              <option value="HomeDelivery">توصيل منازل</option>
              <option value="Credit">آجل</option>
            </select>
          </div>
          <div className="field field--plain">
            <label htmlFor="search">بحث</label>
            <input
              id="search"
              value={search}
              onChange={(event) => { setPage(1); setSearch(event.target.value); }}
              placeholder="رقم الفاتورة أو اسم العميل"
            />
          </div>
        </div>
      </div>

      {error && <div className="alert alert--error">{error}</div>}

      <div className="card">
        {loading && !result ? (
          <div className="empty">جارٍ التحميل…</div>
        ) : result && result.items.length === 0 ? (
          <div className="empty">
            <strong>لا توجد فواتير في هذه الفترة</strong>
            <span className="muted">جرّب توسيع نطاق التاريخ أو إزالة الفلاتر.</span>
          </div>
        ) : (
          <div className="table-wrap">
            <table>
              <thead>
                <tr>
                  <th>رقم الفاتورة</th>
                  <th>التاريخ</th>
                  <th>العميل</th>
                  <th>الكاشير</th>
                  <th>الأصناف</th>
                  <th>الدفع</th>
                  <th>الإجمالي</th>
                  <th>حالة الفاتورة</th>
                </tr>
              </thead>
              <tbody>
                {result?.items.map((sale) => (
                  <tr
                    key={sale.id}
                    style={{ cursor: 'pointer' }}
                    onClick={() => void openSale(sale.id)}
                  >
                    <td style={{ fontWeight: 600 }}>{sale.invoiceNo}</td>
                    <td>{new Date(sale.invoiceDate).toLocaleString('ar-EG')}</td>
                    <td>{sale.customerName ?? 'زائر'}</td>
                    <td className="muted">{sale.cashierName}</td>
                    <td>{sale.itemCount}</td>
                    <td>
                      <span className="badge badge--neutral">{sale.paymentTypeLabel}</span>
                    </td>
                    <td style={{ fontWeight: 600 }}>{sale.totalAmount.toFixed(2)} ج.م</td>
                    <td className="muted">{sale.statusLabel ?? '—'}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}

        {result && result.totalCount > 0 && (
          <div className="pagination">
            <span>
              عرض {(result.page - 1) * result.pageSize + 1}-{Math.min(result.page * result.pageSize, result.totalCount)} من{' '}
              {result.totalCount} عملية
            </span>
            <div style={{ display: 'flex', gap: 8 }}>
              <button className="btn btn--ghost" disabled={!result.hasPreviousPage} onClick={() => setPage((value) => value - 1)}>
                السابق
              </button>
              <button className="btn btn--ghost" disabled={!result.hasNextPage} onClick={() => setPage((value) => value + 1)}>
                التالي
              </button>
            </div>
          </div>
        )}
      </div>

      {selected && (
        <div className="card">
          <div className="card__header">
            <div>
              <h3 style={{ fontSize: 16 }}>فاتورة {selected.invoiceNo}</h3>
              <div className="muted" style={{ fontSize: 12 }}>
                {new Date(selected.invoiceDate).toLocaleString('ar-EG')} — {selected.cashierName} — {selected.paymentTypeLabel}
              </div>
            </div>
            <button className="btn btn--ghost" type="button" onClick={() => setSelected(null)}>
              إغلاق
            </button>
          </div>

          <div className="table-wrap">
            <table>
              <thead>
                <tr>
                  <th>الصنف</th>
                  <th>الوحدة</th>
                  <th>الكمية</th>
                  <th>السعر</th>
                  <th>خصم</th>
                  <th>الإجمالي</th>
                  <th>الدفعات (FEFO)</th>
                </tr>
              </thead>
              <tbody>
                {selected.lines.map((line) => (
                  <tr key={line.salesInvoiceItemId}>
                    <td>
                      <div style={{ fontWeight: 600 }}>{line.itemNameAr}</div>
                      {line.prescriptionId && (
                        <span className="badge badge--warning" style={{ marginTop: 4 }}>
                          روشتة #{line.prescriptionId}
                        </span>
                      )}
                    </td>
                    <td>{line.selectedUnitLabel}</td>
                    <td>{line.quantity}</td>
                    <td>{line.unitPrice.toFixed(2)}</td>
                    <td>{line.discount.toFixed(2)}</td>
                    <td style={{ fontWeight: 600 }}>{line.subtotal.toFixed(2)}</td>
                    <td className="muted" style={{ fontSize: 12 }}>
                      {line.allocations
                        .map((allocation) => `${allocation.batch ?? '—'} (${allocation.quantity})`)
                        .join('، ')}
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>

          <div style={{ marginTop: 14, display: 'grid', gap: 6, maxWidth: 320 }}>
            <div style={{ display: 'flex', justifyContent: 'space-between' }}>
              <span className="muted">الإجمالي قبل الخصم</span>
              <span>{(selected.subtotal + selected.discount).toFixed(2)}</span>
            </div>
            <div style={{ display: 'flex', justifyContent: 'space-between' }}>
              <span className="muted">الخصم</span>
              <span>{selected.discount.toFixed(2)}</span>
            </div>
            <div style={{ display: 'flex', justifyContent: 'space-between', fontWeight: 800 }}>
              <span>الإجمالي</span>
              <span>{selected.totalAmount.toFixed(2)}</span>
            </div>
          </div>
        </div>
      )}
    </>
  );
}
