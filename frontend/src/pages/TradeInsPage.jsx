import { useEffect, useMemo, useState } from 'react';
import { api, ApiError } from '../api/client';
import { useBarcodeScanner } from '../hooks/useBarcodeScanner';

let nextKey = 1;

function emptyIncoming() {
    return { key: nextKey++, itemId: '', unit: '', quantity: 1, expDate: '', batch: '', agreedUnitPrice: '', shelfPrice: null };
}

export function TradeInsPage() {
    const [customers, setCustomers] = useState([]);
    const [items, setItems] = useState([]);
    const [customerId, setCustomerId] = useState('');
    const [notes, setNotes] = useState('');
    const [incoming, setIncoming] = useState([emptyIncoming()]);
    const [outgoing, setOutgoing] = useState([]);
    const [search, setSearch] = useState('');
    const [results, setResults] = useState([]);
    const [error, setError] = useState(null);
    const [saving, setSaving] = useState(false);
    const [slip, setSlip] = useState(null);

    useEffect(() => {
        api.customers({ page: 1, pageSize: 100 }).then((page) => setCustomers(page.items ?? [])).catch(() => setCustomers([]));
        api.items({ page: 1, pageSize: 100 }).then((page) => setItems(page.items ?? [])).catch(() => setItems([]));
    }, []);

    useEffect(() => {
        if (!search.trim()) {
            setResults([]);
            return;
        }
        const timer = setTimeout(() => {
            api.items({ search, pageSize: 8 }).then((page) => setResults(page.items)).catch(() => setResults([]));
        }, 250);
        return () => clearTimeout(timer);
    }, [search]);

    const incomingTotal = useMemo(
        () => incoming.reduce((total, line) => total + (Number(line.quantity) || 0) * (Number(line.agreedUnitPrice) || 0), 0),
        [incoming]);
    const outgoingTotal = useMemo(
        () => outgoing.reduce((total, line) => total + (Number(line.quantity) || 0) * (Number(line.unitPrice) || 0), 0),
        [outgoing]);
    const net = Math.round((incomingTotal - outgoingTotal) * 100) / 100;
    const balanceLabel = net > 0 ? 'مستحق للعميل' : net < 0 ? 'مستحق على العميل' : 'متعادل';

    function updateIncoming(key, patch) {
        setIncoming((current) => current.map((line) => (line.key === key ? { ...line, ...patch } : line)));
    }

    async function pickIncomingItem(key, itemId) {
        updateIncoming(key, { itemId });
        if (!itemId) {
            updateIncoming(key, { shelfPrice: null });
            return;
        }
        try {
            const price = await api.salePrice(Number(itemId));
            const shelf = price.prices.find((option) => option.factor === 1) ?? price.prices[0];
            updateIncoming(key, { unit: shelf?.unit ?? '', shelfPrice: shelf?.unitPrice ?? null });
        }
        catch {
            updateIncoming(key, { shelfPrice: null });
        }
    }

    async function addOutgoing(item) {
        try {
            const price = await api.salePrice(item.id);
            const preferred = price.prices.find((option) => option.factor === 1) ?? price.prices[0];
            if (!preferred) {
                setError('لا يوجد سعر مسجل لهذا الصنف بعد.');
                return;
            }
            setOutgoing((current) => {
                const existing = current.find((line) => line.itemId === item.id && line.unit === preferred.unit);
                if (existing) {
                    return current.map((line) => (line.key === existing.key ? { ...line, quantity: Number(line.quantity || 0) + 1 } : line));
                }
                return [...current, {
                    key: `${item.id}-${Date.now()}`,
                    itemId: item.id,
                    itemNameAr: item.nameAr,
                    unit: preferred.unit,
                    unitLabel: preferred.unitLabel,
                    quantity: 1,
                    unitPrice: preferred.unitPrice
                }];
            });
            setSearch('');
            setResults([]);
        }
        catch (exception) {
            setError(exception instanceof ApiError ? exception.message : 'تعذر جلب سعر الصنف.');
        }
    }

    const { onScanChange, onScanKeyDown } = useBarcodeScanner(addOutgoing);

    async function save() {
        setSaving(true);
        setError(null);
        try {
            const created = await api.createTradeIn({
                customerId: customerId ? Number(customerId) : null,
                notes,
                incoming: incoming
                    .filter((line) => line.itemId && Number(line.quantity) > 0 && Number(line.agreedUnitPrice) > 0 && line.expDate)
                    .map((line) => ({
                        itemId: Number(line.itemId),
                        unit: line.unit,
                        quantity: Number(line.quantity),
                        expDate: line.expDate,
                        batch: line.batch || null,
                        agreedUnitPrice: Number(line.agreedUnitPrice)
                    })),
                outgoing: outgoing.map((line) => ({
                    itemId: line.itemId,
                    unit: line.unit,
                    quantity: Number(line.quantity),
                    unitPrice: Number(line.unitPrice)
                }))
            });
            setSlip(created);
            setIncoming([emptyIncoming()]);
            setOutgoing([]);
            setNotes('');
            setCustomerId('');
        }
        catch (exception) {
            setError(exception instanceof ApiError ? exception.message : 'تعذر حفظ الاستبدال.');
        }
        finally {
            setSaving(false);
        }
    }

    if (slip) {
        return (<>
          <div className="card__header" style={{ marginBottom: 0 }}>
            <div>
              <h2 className="page-title">تم الاستبدال</h2>
              <div className="page-subtitle">
                {slip.date ? new Date(slip.date).toLocaleString('ar-EG') : ''} — {slip.branchName}
              </div>
            </div>
            <div style={{ display: 'flex', gap: 8 }}>
              <button type="button" className="btn btn--ghost" onClick={() => window.print()}>
                طباعة الإيصال
              </button>
              <button type="button" className="btn btn--primary" onClick={() => setSlip(null)}>
                استبدال جديد
              </button>
            </div>
          </div>

          <div className="card">
            <div className="card__header">
              <h3 style={{ fontSize: 16 }}>إيصال استبدال #{slip.id}</h3>
              <span className="muted">{slip.customerName ?? 'عميل نقدي'}</span>
            </div>
            <div className="two-tables">
              <div>
                <div className="section-title">وارد من العميل</div>
                <table>
                  <thead><tr><th>الصنف</th><th>الكمية</th><th>الصلاحية</th><th>السعر المتفق عليه</th><th>الإجمالي</th></tr></thead>
                  <tbody>
                    {slip.incoming.map((line, index) => (<tr key={index}>
                        <td>{line.itemName}</td>
                        <td>{line.quantity} {line.unitLabel}</td>
                        <td>{new Date(line.expDate).toLocaleDateString('ar-EG')}</td>
                        <td>{line.agreedUnitPrice.toFixed(2)}</td>
                        <td style={{ fontWeight: 700 }}>{line.lineTotal.toFixed(2)}</td>
                      </tr>))}
                  </tbody>
                </table>
              </div>
              <div>
                <div className="section-title">صادر من الرف</div>
                <table>
                  <thead><tr><th>الصنف</th><th>الكمية</th><th>السعر</th><th>الإجمالي</th></tr></thead>
                  <tbody>
                    {slip.outgoing.map((line, index) => (<tr key={index}>
                        <td>{line.itemName}</td>
                        <td>{line.quantity} {line.unitLabel}</td>
                        <td>{line.agreedUnitPrice.toFixed(2)}</td>
                        <td style={{ fontWeight: 700 }}>{line.lineTotal.toFixed(2)}</td>
                      </tr>))}
                  </tbody>
                </table>
              </div>
            </div>
            <div className="balance">
              <span className="muted">قيمة الوارد</span><span style={{ fontWeight: 700 }}>{slip.incomingTotal.toFixed(2)} ج.م</span>
              <span className="muted">قيمة الصادر</span><span style={{ fontWeight: 700 }}>{slip.outgoingTotal.toFixed(2)} ج.م</span>
              <span className="balance__net">{slip.balanceLabel}</span>
              <span className="balance__net" style={{ color: slip.isDueToCustomer ? 'var(--success)' : 'var(--danger)' }}>
                {Math.abs(slip.netAmount).toFixed(2)} ج.م
              </span>
            </div>
            {slip.salesInvoiceNo && (<div className="muted" style={{ fontSize: 12, marginTop: 10 }}>
                الصادر مسجل كفاتورة بيع رقم {slip.salesInvoiceNo}
              </div>)}
          </div>
        </>);
    }

    return (<>
      <div className="card__header" style={{ marginBottom: 0 }}>
        <div>
          <h2 className="page-title">استبدال أدوية</h2>
          <div className="page-subtitle">العميل يسلّم أدوية ويأخذ غيرها من الرف في عملية واحدة</div>
        </div>
        <button type="button" className="btn btn--primary" onClick={() => void save()} disabled={saving}>
          {saving ? 'جارٍ الحفظ…' : 'حفظ الاستبدال وطباعة إيصال'}
        </button>
      </div>

      {error && <div className="alert alert--error">{error}</div>}

      <div className="card">
        <div className="toolbar" style={{ marginBottom: 0 }}>
          <div className="field field--plain" style={{ flex: 1 }}>
            <label htmlFor="tradeInCustomer">العميل (اختياري)</label>
            <select id="tradeInCustomer" value={customerId} onChange={(event) => setCustomerId(event.target.value)}>
              <option value="">عميل نقدي بلا حساب</option>
              {customers.map((customer) => (<option key={customer.id} value={customer.id}>
                  {customer.fullName} — {customer.phone ?? 'بلا هاتف'}
                </option>))}
            </select>
          </div>
          <div className="field field--plain" style={{ flex: 1 }}>
            <label htmlFor="tradeInNotes">ملاحظات</label>
            <input id="tradeInNotes" value={notes} onChange={(event) => setNotes(event.target.value)} placeholder="سبب الاستبدال"/>
          </div>
        </div>
      </div>

      <div className="two-tables">
        <div className="card">
          <div className="card__header">
            <div>
              <h3 style={{ fontSize: 16 }}>أدوية يستلمها من العميل</h3>
              <div className="muted" style={{ fontSize: 12 }}>تُدخل المخزون كدفعة بصلاحيتها، وتُدمج مع الدفعة نفسها إن وُجدت</div>
            </div>
            <span className="badge badge--neutral">{incoming.length} سطر</span>
          </div>
          <div className="table-wrap">
            <table>
              <thead>
                <tr><th>الصنف</th><th>الكمية</th><th>الصلاحية</th><th>الدفعة</th><th>السعر المتفق عليه</th><th>الإجمالي</th><th/></tr>
              </thead>
              <tbody>
                {incoming.map((line) => (<tr key={line.key}>
                    <td style={{ minWidth: 200 }}>
                      <select value={line.itemId} onChange={(event) => void pickIncomingItem(line.key, event.target.value)} aria-label="الصنف">
                        <option value="">اختر الصنف</option>
                        {items.map((item) => (<option key={item.id} value={item.id}>{item.nameAr}</option>))}
                      </select>
                    </td>
                    <td><input type="number" min="1" step="1" value={line.quantity} onChange={(event) => updateIncoming(line.key, { quantity: event.target.value })} style={{ width: 70 }} aria-label="الكمية"/></td>
                    <td><input type="date" value={line.expDate} onChange={(event) => updateIncoming(line.key, { expDate: event.target.value })} aria-label="الصلاحية"/></td>
                    <td><input value={line.batch} onChange={(event) => updateIncoming(line.key, { batch: event.target.value })} placeholder="تلقائي" style={{ width: 90 }} aria-label="الدفعة"/></td>
                    <td>
                      <input type="number" min="0" step="0.01" value={line.agreedUnitPrice} onChange={(event) => updateIncoming(line.key, { agreedUnitPrice: event.target.value })} style={{ width: 90 }} aria-label="السعر المتفق عليه"/>
                      <div className="muted" style={{ fontSize: 11 }}>
                        سعر الرف: {line.shelfPrice === null ? '—' : line.shelfPrice.toFixed(2)}
                      </div>
                    </td>
                    <td style={{ fontWeight: 700 }}>{((Number(line.quantity) || 0) * (Number(line.agreedUnitPrice) || 0)).toFixed(2)}</td>
                    <td>
                      <button type="button" className="link-button" onClick={() => setIncoming((current) => current.filter((row) => row.key !== line.key))}>
                        حذف
                      </button>
                    </td>
                  </tr>))}
                <tr className="total-row"><td colSpan={5}>قيمة الوارد</td><td>{incomingTotal.toFixed(2)} ج.م</td><td/></tr>
              </tbody>
            </table>
          </div>
          <div className="form-actions" style={{ justifyContent: 'flex-start' }}>
            <button type="button" className="btn btn--ghost" onClick={() => setIncoming((current) => [...current, emptyIncoming()])}>
              + سطر وارد
            </button>
          </div>
        </div>

        <div className="card">
          <div className="card__header">
            <div>
              <h3 style={{ fontSize: 16 }}>أدوية يأخذها من الرف</h3>
              <div className="muted" style={{ fontSize: 12 }}>امسح الباركود أو اكتب للبحث — تُخصم بأقرب صلاحية أولاً</div>
            </div>
            <span className="badge badge--neutral">{outgoing.length} سطر</span>
          </div>
          <div className="field field--plain">
            <label htmlFor="tradeInSearch">بحث عن صنف</label>
            <input id="tradeInSearch" value={search} onChange={(event) => {
                setSearch(event.target.value);
                onScanChange(event);
            }} onKeyDown={onScanKeyDown} placeholder="اسم الصنف أو الباركود"/>
          </div>
          {results.length > 0 && (<div style={{ marginTop: 10, display: 'grid', gap: 6 }}>
              {results.map((item) => (<button key={item.id} type="button" className="btn btn--ghost" style={{ justifyContent: 'space-between', width: '100%' }} onClick={() => void addOutgoing(item)}>
                  <span>{item.nameAr}</span>
                  <span className="muted">{item.code}</span>
                </button>))}
            </div>)}
          <div className="table-wrap">
            <table>
              <thead>
                <tr><th>الصنف</th><th>الكمية</th><th>الوحدة</th><th>السعر</th><th>الإجمالي</th><th/></tr>
              </thead>
              <tbody>
                {outgoing.map((line) => (<tr key={line.key}>
                    <td>{line.itemNameAr}</td>
                    <td><input type="number" min="1" value={line.quantity} onChange={(event) => setOutgoing((current) => current.map((row) => (row.key === line.key ? { ...row, quantity: event.target.value } : row)))} style={{ width: 70 }} aria-label="الكمية"/></td>
                    <td>{line.unitLabel}</td>
                    <td>{line.unitPrice.toFixed(2)}</td>
                    <td style={{ fontWeight: 700 }}>{((Number(line.quantity) || 0) * line.unitPrice).toFixed(2)}</td>
                    <td>
                      <button type="button" className="link-button" onClick={() => setOutgoing((current) => current.filter((row) => row.key !== line.key))}>
                        حذف
                      </button>
                    </td>
                  </tr>))}
                <tr className="total-row"><td colSpan={4}>قيمة الصادر</td><td>{outgoingTotal.toFixed(2)} ج.م</td><td/></tr>
              </tbody>
            </table>
          </div>
        </div>
      </div>

      <div className="card">
        <div className="card__header">
          <h3 style={{ fontSize: 16 }}>الرصيد</h3>
          <span className="muted" style={{ fontSize: 12 }}>الفرق بين قيمة الوارد وقيمة الصادر</span>
        </div>
        <div className="balance">
          <span className="muted">قيمة الوارد</span><span style={{ fontWeight: 700 }}>{incomingTotal.toFixed(2)} ج.م</span>
          <span className="muted">قيمة الصادر</span><span style={{ fontWeight: 700 }}>{outgoingTotal.toFixed(2)} ج.م</span>
          <span className="balance__net">{balanceLabel}</span>
          <span className="balance__net" style={{ color: net < 0 ? 'var(--danger)' : 'var(--success)' }}>
            {Math.abs(net).toFixed(2)} ج.م
          </span>
        </div>
      </div>
    </>);
}
