import { useCallback, useEffect, useState } from 'react';
import { api, ApiError } from '../api/client';
function toDateInput(date) {
    return date.toISOString().slice(0, 10);
}
const today = new Date();
const presets = [
    { label: 'اليوم', from: toDateInput(today), to: toDateInput(today) },
    { label: 'آخر 7 أيام', from: toDateInput(new Date(today.getTime() - 6 * 86400000)), to: toDateInput(today) },
    { label: 'آخر 30 يوم', from: toDateInput(new Date(today.getTime() - 29 * 86400000)), to: toDateInput(today) },
    { label: 'هذا الشهر', from: toDateInput(new Date(today.getFullYear(), today.getMonth(), 1)), to: toDateInput(today) }
];
export function ReportsPage() {
    const [tab, setTab] = useState('sales');
    const [from, setFrom] = useState(presets[2].from);
    const [to, setTo] = useState(presets[2].to);
    const [report, setReport] = useState(null);
    const [purchases, setPurchases] = useState(null);
    const [share, setShare] = useState(null);
    const [sharing, setSharing] = useState(false);
    const [stock, setStock] = useState(null);
    const [debts, setDebts] = useState(null);
    const [error, setError] = useState(null);
    const [loading, setLoading] = useState(true);
    const load = useCallback(async () => {
        setLoading(true);
        setError(null);
        try {
            if (tab === 'sales') {
                setReport(await api.salesReport({ from, to }));
            }
            else if (tab === 'purchases') {
                setPurchases(await api.purchasesReport({ from, to }));
            }
            else if (tab === 'stock') {
                setStock(await api.stockReport());
            }
            else {
                setDebts(await api.debtReport());
            }
        }
        catch (exception) {
            setError(exception instanceof ApiError ? exception.message : 'تعذر تحميل التقرير.');
        }
        finally {
            setLoading(false);
        }
    }, [tab, from, to]);
    useEffect(() => {
        const timer = setTimeout(load, 200);
        return () => clearTimeout(timer);
    }, [load]);
    async function shareOnline() {
        setSharing(true);
        setShare(null);
        try {
            const result = await api.shareFinancialReport();
            setShare({ ok: true, message: result.message, ownerUrl: result.ownerUrl, at: result.generatedAtUtc });
        } catch (exception) {
            setShare({ ok: false, message: exception instanceof ApiError ? exception.message : 'تعذر رفع التقارير أونلاين.' });
        } finally {
            setSharing(false);
        }
    }
    const peak = Math.max(1, ...(report?.byDay.map((day) => day.total) ?? [1]));
    const purchasesPeak = Math.max(1, ...(purchases?.byDay.map((day) => day.total) ?? [1]));
    return (<>
      <div className="card__header" style={{ marginBottom: 0 }}>
        <div>
          <h2 className="page-title">التقارير</h2>
          <div className="page-subtitle">المبيعات والمرتجعات على فترة، وقيمة المخزون وتوزيعه، ومديونية المرضى</div>
        </div>
      </div>

      <div className="card">
        <div style={{ display: 'flex', gap: 8, flexWrap: 'wrap' }}>
          <button type="button" className={`btn ${tab === 'sales' ? 'btn--primary' : 'btn--ghost'}`} onClick={() => setTab('sales')}>
            تقرير المبيعات
          </button>
          <button type="button" className={`btn ${tab === 'purchases' ? 'btn--primary' : 'btn--ghost'}`} onClick={() => setTab('purchases')}>
            تقرير المشتريات
          </button>
          <button type="button" className={`btn ${tab === 'stock' ? 'btn--primary' : 'btn--ghost'}`} onClick={() => setTab('stock')}>
            تقرير المخزون
          </button>
          <button type="button" className={`btn ${tab === 'debts' ? 'btn--primary' : 'btn--ghost'}`} onClick={() => setTab('debts')}>
            مديونية المرضى
          </button>
        </div>

        {(tab === 'sales' || tab === 'purchases') && (<>
            <div style={{ display: 'flex', gap: 8, flexWrap: 'wrap', margin: '14px 0' }}>
              {presets.map((preset) => (<button key={preset.label} type="button" className={`btn ${from === preset.from && to === preset.to ? 'btn--primary' : 'btn--ghost'}`} onClick={() => {
                    setFrom(preset.from);
                    setTo(preset.to);
                }}>
                  {preset.label}
                </button>))}
            </div>

            <div className="toolbar">
              <div className="field field--plain">
                <label htmlFor="from">من تاريخ</label>
                <input id="from" type="date" value={from} onChange={(event) => setFrom(event.target.value)}/>
              </div>
              <div className="field field--plain">
                <label htmlFor="to">إلى تاريخ</label>
                <input id="to" type="date" value={to} onChange={(event) => setTo(event.target.value)}/>
              </div>
            </div>
          </>)}
      </div>

      {error && <div className="alert alert--error">{error}</div>}

      <div className="card">
        <div className="card__header">
          <div>
            <h3 style={{ fontSize: 16 }}>نسخة أونلاين لصاحب الصيدلية</h3>
            <span className="muted" style={{ fontSize: 12 }}>
              بترفع صورة من الأرقام دي على خدمة الواتساب، وصاحب الصيدلية يفتحها من الموبايل بعد تسجيل دخوله
            </span>
          </div>
          <button type="button" className="btn btn--primary" disabled={sharing} onClick={() => void shareOnline()}>
            {sharing ? 'جارٍ الرفع…' : 'رفع التقارير أونلاين'}
          </button>
        </div>
        {share && (share.ok ? (<div className="alert alert--success" role="status">
            {share.message}
            {share.ownerUrl && (<> — <a href={share.ownerUrl} target="_blank" rel="noreferrer">افتح صفحة صاحب الصيدلية</a></>)}
          </div>) : (<div className="alert alert--error" role="alert">{share.message}</div>))}
      </div>

      {loading && !report && !stock && !purchases ? (<div className="card">
          <div className="empty">جارٍ التحميل…</div>
        </div>) : tab === 'sales' && report ? (<>
          <div className="kpi-grid">
            <div className="kpi">
              <span className="muted">إجمالي المبيعات</span>
              <span className="kpi__value">{report.totals.salesTotal.toFixed(2)} ج.م</span>
              <span className="muted" style={{ fontSize: 12 }}>
                {report.totals.salesCount} فاتورة — متوسط {report.totals.averageSale.toFixed(2)} ج.م
              </span>
            </div>
            <div className="kpi">
              <span className="muted">المرتجعات</span>
              <span className="kpi__value">{report.totals.returnsTotal.toFixed(2)} ج.م</span>
              <span className="muted" style={{ fontSize: 12 }}>
                {report.totals.returnsCount} مرتجع — الصافي {report.totals.netTotal.toFixed(2)} ج.م
              </span>
            </div>
            <div className="kpi">
              <span className="muted">الخصومات</span>
              <span className="kpi__value">{report.totals.discountTotal.toFixed(2)} ج.م</span>
              <span className="muted" style={{ fontSize: 12 }}>
                كاش {report.totals.cashTotal.toFixed(0)} — فيزا {report.totals.cardTotal.toFixed(0)} — آجل{' '}
                {report.totals.creditTotal.toFixed(0)}
              </span>
            </div>
          </div>

          <div className="card">
            <div className="card__header">
              <h3 style={{ fontSize: 16 }}>المبيعات يوم بيوم</h3>
            </div>
            <div className="bars" style={{ gridTemplateColumns: `repeat(${Math.min(report.byDay.length, 14)}, minmax(0, 1fr))` }}>
              {report.byDay.slice(-14).map((day) => (<div key={day.date} className="bar">
                  <div className="bar__track">
                    <div className="bar__fill" style={{ height: `${Math.max(3, (day.total / peak) * 100)}%` }} title={`${day.total.toFixed(2)} ج.م`}/>
                  </div>
                  <span className="bar__label">{day.date.slice(5)}</span>
                  <span className="bar__value">{day.total.toFixed(0)}</span>
                </div>))}
            </div>
          </div>

          <div className="split">
            <div className="card">
              <div className="card__header">
                <h3 style={{ fontSize: 16 }}>حسب الكاشير</h3>
              </div>
              <div className="table-wrap">
                <table>
                  <thead>
                    <tr>
                      <th>الموظف</th>
                      <th>فواتير</th>
                      <th>الإجمالي</th>
                    </tr>
                  </thead>
                  <tbody>
                    {report.byCashier.map((row) => (<tr key={row.name}>
                        <td style={{ fontWeight: 600 }}>{row.name}</td>
                        <td>{row.count}</td>
                        <td>{row.total.toFixed(2)} ج.م</td>
                      </tr>))}
                  </tbody>
                </table>
              </div>
            </div>

            <div className="card">
              <div className="card__header">
                <h3 style={{ fontSize: 16 }}>حسب طريقة الدفع</h3>
              </div>
              <div className="table-wrap">
                <table>
                  <thead>
                    <tr>
                      <th>الطريقة</th>
                      <th>فواتير</th>
                      <th>الإجمالي</th>
                    </tr>
                  </thead>
                  <tbody>
                    {report.byPayment.map((row) => (<tr key={row.code}>
                        <td>
                          <span className="badge badge--neutral">{row.label}</span>
                        </td>
                        <td>{row.count}</td>
                        <td>{row.total.toFixed(2)} ج.م</td>
                      </tr>))}
                  </tbody>
                </table>
              </div>
            </div>
          </div>

          <div className="card">
            <div className="card__header">
              <h3 style={{ fontSize: 16 }}>أعلى 10 أصناف</h3>
            </div>
            <div className="table-wrap">
              <table>
                <thead>
                  <tr>
                    <th>الصنف</th>
                    <th>الكمية</th>
                    <th>القيمة</th>
                  </tr>
                </thead>
                <tbody>
                  {report.topItems.map((row) => (<tr key={row.itemNameAr}>
                      <td>{row.itemNameAr}</td>
                      <td>{row.quantity}</td>
                      <td style={{ fontWeight: 600 }}>{row.total.toFixed(2)} ج.م</td>
                    </tr>))}
                </tbody>
              </table>
            </div>
          </div>
        </>) : tab === 'purchases' && purchases ? (<>
          <div className="kpi-grid">
            <div className="kpi">
              <span className="muted">إجمالي المشتريات</span>
              <span className="kpi__value">{purchases.totals.totalCost.toFixed(2)} ج.م</span>
              <span className="muted" style={{ fontSize: 12 }}>
                {purchases.totals.invoiceCount} فاتورة — متوسط {purchases.totals.averageInvoice.toFixed(2)} ج.م
              </span>
            </div>
            <div className="kpi">
              <span className="muted">قبل الخصم والمصاريف</span>
              <span className="kpi__value">{purchases.totals.subTotal.toFixed(2)} ج.م</span>
              <span className="muted" style={{ fontSize: 12 }}>
                خصم {purchases.totals.discountTotal.toFixed(2)} — مصاريف {purchases.totals.expensesTotal.toFixed(2)} — ضريبة{' '}
                {purchases.totals.taxTotal.toFixed(2)}
              </span>
            </div>
            <div className="kpi">
              <span className="muted">البونص والأصناف</span>
              <span className="kpi__value">{purchases.totals.bonusQuantity}</span>
              <span className="muted" style={{ fontSize: 12 }}>
                وحدة بونص — {purchases.totals.itemsCount} صنف اتشرى
              </span>
            </div>
          </div>

          <div className="card">
            <div className="card__header">
              <h3 style={{ fontSize: 16 }}>المشتريات يوم بيوم</h3>
              <span className="muted" style={{ fontSize: 12 }}>الفواتير المكتملة فقط</span>
            </div>
            <div className="bars" style={{ gridTemplateColumns: `repeat(${Math.min(purchases.byDay.length, 14)}, minmax(0, 1fr))` }}>
              {purchases.byDay.slice(-14).map((day) => (<div key={day.date} className="bar">
                  <div className="bar__track">
                    <div className="bar__fill" style={{ height: `${Math.max(3, (day.total / purchasesPeak) * 100)}%` }} title={`${day.total.toFixed(2)} ج.م`}/>
                  </div>
                  <span className="bar__label">{day.date.slice(5)}</span>
                  <span className="bar__value">{day.total.toFixed(0)}</span>
                </div>))}
            </div>
          </div>

          <div className="split">
            <div className="card">
              <div className="card__header">
                <h3 style={{ fontSize: 16 }}>حسب المورد</h3>
              </div>
              {purchases.bySupplier.length === 0 ? (<div className="empty">
                  <strong>لا توجد مشتريات</strong>
                  <span className="muted">مفيش فواتير مكتملة في الفترة دي.</span>
                </div>) : (<div className="table-wrap">
                  <table>
                    <thead>
                      <tr>
                        <th>المورد</th>
                        <th>فواتير</th>
                        <th>الإجمالي</th>
                        <th>النسبة</th>
                      </tr>
                    </thead>
                    <tbody>
                      {purchases.bySupplier.map((row) => (<tr key={row.name}>
                          <td style={{ fontWeight: 600 }}>{row.name}</td>
                          <td>{row.count}</td>
                          <td>{row.total.toFixed(2)} ج.م</td>
                          <td className="muted">{row.share.toFixed(1)}%</td>
                        </tr>))}
                    </tbody>
                  </table>
                </div>)}
            </div>

            <div className="card">
              <div className="card__header">
                <h3 style={{ fontSize: 16 }}>أعلى 10 أصناف بالتكلفة</h3>
              </div>
              <div className="table-wrap">
                <table>
                  <thead>
                    <tr>
                      <th>الصنف</th>
                      <th>الكمية</th>
                      <th>التكلفة</th>
                    </tr>
                  </thead>
                  <tbody>
                    {purchases.topItems.map((row) => (<tr key={row.itemNameAr}>
                        <td>{row.itemNameAr}</td>
                        <td>{row.quantity}</td>
                        <td style={{ fontWeight: 600 }}>{row.total.toFixed(2)} ج.م</td>
                      </tr>))}
                  </tbody>
                </table>
              </div>
            </div>
          </div>
        </>) : tab === 'stock' && stock ? (<>
          <div className="kpi-grid">
            <div className="kpi">
              <span className="muted">قيمة المخزون بالتكلفة</span>
              <span className="kpi__value">{stock.stockValue.toFixed(0)} ج.م</span>
              <span className="muted" style={{ fontSize: 12 }}>
                {stock.itemsCount} صنف — {stock.batchesCount} دفعة
              </span>
            </div>
            <div className="kpi">
              <span className="muted">تحت الحد الأدنى</span>
              <span className="kpi__value">{stock.lowStockCount}</span>
              <span className="muted" style={{ fontSize: 12 }}>
                تحتاج إعادة طلب
              </span>
            </div>
            <div className="kpi">
              <span className="muted">منتهية الصلاحية</span>
              <span className="kpi__value" style={{ color: stock.expiredCount > 0 ? 'var(--danger)' : undefined }}>
                {stock.expiredCount}
              </span>
              <span className="muted" style={{ fontSize: 12 }}>
                قيمتها {stock.expiredValue.toFixed(2)} ج.م — تنتهي خلال {stock.expiryAlertDays} يوم: {stock.expiringSoonCount}
              </span>
            </div>
          </div>

          <div className="card">
            <div className="card__header">
              <h3 style={{ fontSize: 16 }}>قيمة المخزون حسب التصنيف</h3>
            </div>
            <div className="table-wrap">
              <table>
                <thead>
                  <tr>
                    <th>التصنيف</th>
                    <th>الكمية (وحدة أساسية)</th>
                    <th>القيمة</th>
                  </tr>
                </thead>
                <tbody>
                  {stock.byCategory.map((row) => (<tr key={row.label}>
                      <td style={{ fontWeight: 600 }}>{row.label}</td>
                      <td>{row.quantity}</td>
                      <td>{row.value.toFixed(2)} ج.م</td>
                    </tr>))}
                </tbody>
              </table>
            </div>
          </div>
        </>) : tab === 'debts' && debts ? (<>
          <div className="kpi-grid">
            <div className="kpi">
              <span className="muted">إجمالي المديونية على المرضى</span>
              <span className="kpi__value">{debts.totalReceivables.toFixed(2)} ج.م</span>
              <span className="muted" style={{ fontSize: 12 }}>
                {debts.customersWithDebt} مريض عليهم رصيد
              </span>
            </div>
            <div className="kpi">
              <span className="muted">تجاوزوا حد الائتمان</span>
              <span className="kpi__value" style={{ color: debts.overLimitCount > 0 ? 'var(--danger)' : undefined }}>
                {debts.overLimitCount}
              </span>
              <span className="muted" style={{ fontSize: 12 }}>
                بإجمالي {debts.overLimitTotal.toFixed(2)} ج.م
              </span>
            </div>
          </div>

          <div className="card">
            <div className="card__header">
              <h3 style={{ fontSize: 16 }}>أرصدة المرضى</h3>
              <span className="muted" style={{ fontSize: 12 }}>الأكبر مديونية أولاً</span>
            </div>

            {debts.customers.length === 0 ? (<div className="empty">
                <strong>لا توجد مديونيات</strong>
                <span className="muted">كل حسابات المرضى مسدّدة.</span>
              </div>) : (<div className="table-wrap">
                <table>
                  <thead>
                    <tr>
                      <th>الكود</th>
                      <th>المريض</th>
                      <th>الموبايل</th>
                      <th>المستحق</th>
                      <th>حد الائتمان</th>
                      <th>المتاح</th>
                      <th>آخر حركة</th>
                    </tr>
                  </thead>
                  <tbody>
                    {debts.customers.map((customer) => (<tr key={customer.customerId}>
                        <td className="muted">{customer.code}</td>
                        <td style={{ fontWeight: 600 }}>{customer.fullName}</td>
                        <td>{customer.phone ?? '—'}</td>
                        <td style={{ fontWeight: 600, color: 'var(--danger)' }}>{customer.balance.toFixed(2)} ج.م</td>
                        <td className="muted">{`${customer.creditLimit.toFixed(2)} ج.م`}</td>
                        <td style={{ color: customer.overLimit ? 'var(--danger)' : undefined }}>
                          {customer.availableCredit === null ? '—' : `${customer.availableCredit.toFixed(2)} ج.م`}
                          {customer.overLimit ? ' (تجاوز)' : ''}
                        </td>
                        <td className="muted">
                          {customer.lastEntryDate
                    ? new Date(customer.lastEntryDate).toLocaleDateString('ar-EG')
                    : '—'}
                        </td>
                      </tr>))}
                  </tbody>
                </table>
              </div>)}
          </div>
        </>) : null}
    </>);
}
