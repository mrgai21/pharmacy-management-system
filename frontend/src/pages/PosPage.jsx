import { useEffect, useMemo, useRef, useState } from 'react';
import { api, ApiError } from '../api/client';
import { useBarcodeScanner } from '../hooks/useBarcodeScanner';
import { useShift } from '../components/ShiftContext';
const emptyPayment = { paymentType: 'Cash', paidAmount: '', invoiceDiscount: '0' };
const paymentMethods = [
    { value: 'Cash', label: 'كاش' },
    { value: 'Visa', label: 'فيزا' },
    { value: 'HomeDelivery', label: 'توصيل' },
    { value: 'Credit', label: 'آجل' }
];
const money = (value) => `${value.toFixed(2)} ج.م`;
export function PosPage() {
    const { shift, ready: shiftReady, openShift: openShiftShared, closeShift: closeShiftShared } = useShift();
    const [openingCash, setOpeningCash] = useState('200');
    const [closing, setClosing] = useState(null);
    const [countedCash, setCountedCash] = useState('');
    const [search, setSearch] = useState('');
    const [results, setResults] = useState([]);
    const [lines, setLines] = useState([]);
    const [payment, setPayment] = useState(emptyPayment);
    const [error, setError] = useState(null);
    const [fieldErrors, setFieldErrors] = useState({});
    const [busy, setBusy] = useState(false);
    const [receipt, setReceipt] = useState(null);
    const [confirming, setConfirming] = useState(false);
    const [customer, setCustomer] = useState(null);
    const [customerSearch, setCustomerSearch] = useState('');
    const [customerResults, setCustomerResults] = useState([]);
    const [customerAccount, setCustomerAccount] = useState(null);
    const searchRef = useRef(null);
    useEffect(() => {
        if (!search.trim()) {
            setResults([]);
            return;
        }
        const timer = setTimeout(() => {
            api
                .items({ search, pageSize: 8 })
                .then((page) => setResults(page.items))
                .catch(() => setResults([]));
        }, 250);
        return () => clearTimeout(timer);
    }, [search]);
    // On a credit sale the till has to know whose account the rest of the invoice goes on.
    useEffect(() => {
        if (!customerSearch.trim()) {
            setCustomerResults([]);
            return;
        }
        const timer = setTimeout(() => {
            api
                .customers({ search: customerSearch, pageSize: 6 })
                .then((page) => setCustomerResults(page.items))
                .catch(() => setCustomerResults([]));
        }, 250);
        return () => clearTimeout(timer);
    }, [customerSearch]);

    // A scan goes straight into the cart; typing by hand keeps the search list below.
    const { onScanChange, onScanKeyDown } = useBarcodeScanner(addItem);
    const gross = useMemo(() => lines.reduce((total, line) => total + line.quantity * line.unitPrice, 0), [lines]);
    const lineDiscounts = useMemo(() => lines.reduce((total, line) => total + line.discount, 0), [lines]);
    const invoiceDiscount = Number(payment.invoiceDiscount) || 0;
    const total = Math.max(0, gross - lineDiscounts - invoiceDiscount);
    const paidNow = payment.paymentType === 'Credit' ? Number(payment.paidAmount) || 0 : 0;
    const onAccount = payment.paymentType === 'Credit' ? Math.max(0, total - paidNow) : 0;
    async function addItem(item) {
        setError(null);
        try {
            const price = await api.salePrice(item.id);
            const preferred = price.prices.find((option) => option.factor === 1) ?? price.prices[0];
            if (!preferred) {
                setError('لا يوجد سعر شراء مسجل لهذا الصنف بعد.');
                return;
            }
            setLines((current) => {
                // The same item in the same unit is one line with a bigger quantity: scanning the same box
                // twice, or clicking the same search result twice, is two of that item, not two lines.
                const existing = current.find((line) => line.itemId === item.id && line.unit === preferred.unit);
                if (existing) {
                    return current.map((line) => line.key === existing.key
                        ? { ...line, quantity: Number(line.quantity || 0) + 1 }
                        : line);
                }
                return [
                    ...current,
                    {
                        key: `${item.id}-${Date.now()}`,
                        itemId: item.id,
                        itemNameAr: item.nameAr,
                        unit: preferred.unit,
                        unitLabel: preferred.unitLabel,
                        units: price.prices,
                        quantity: 1,
                        unitPrice: preferred.unitPrice,
                        discount: 0,
                        prescriptionId: null,
                        requiresPrescription: price.requiresPrescription,
                        available: price.availableQuantity,
                        minUnitLabel: price.minUnitLabel
                    }
                ];
            });
            setSearch('');
            setResults([]);
            searchRef.current?.focus();
        }
        catch (exception) {
            setError(exception instanceof ApiError ? exception.message : 'تعذر جلب سعر الصنف.');
        }
    }
    async function chooseCustomer(picked) {
        setCustomer(picked);
        setCustomerSearch('');
        setCustomerResults([]);
        setCustomerAccount(null);
        try {
            setCustomerAccount(await api.customerAccount(picked.id, {}));
        }
        catch {
            setCustomerAccount(null);
        }
    }

    function clearCustomer() {
        setCustomer(null);
        setCustomerAccount(null);
    }

    function updateLine(key, patch) {
        setLines((current) => current.map((line) => {
            if (line.key !== key)
                return line;
            const next = { ...line, ...patch };
            if (patch.unit) {
                const option = next.units.find((candidate) => candidate.unit === patch.unit);
                if (option) {
                    next.unitLabel = option.unitLabel;
                    next.unitPrice = option.unitPrice;
                }
            }
            return next;
        }));
    }
    function removeLine(key) {
        setLines((current) => current.filter((line) => line.key !== key));
    }
    async function submitSale() {
        setBusy(true);
        setError(null);
        setFieldErrors({});
        try {
            const sale = await api.createSale({
                customerId: payment.paymentType === 'Credit' ? customer?.id ?? null : null,
                paymentType: payment.paymentType,
                invoiceDiscount,
                paidAmount: payment.paymentType === 'Cash' || payment.paymentType === 'Credit'
                    ? Number(payment.paidAmount) || 0
                    : null,
                lines: lines.map((line) => ({
                    itemId: line.itemId,
                    unit: line.unit,
                    quantity: line.quantity,
                    unitPrice: line.unitPrice,
                    discount: line.discount,
                    prescriptionId: line.prescriptionId
                }))
            });
            setReceipt(sale);
            setLines([]);
            setPayment(emptyPayment);
            setCustomer(null);
            setCustomerAccount(null);
            setCustomerSearch('');
            setCustomerResults([]);
        }
        catch (exception) {
            if (exception instanceof ApiError) {
                setError(exception.message);
                setFieldErrors(exception.fieldErrors);
            }
            else {
                setError('تعذر إتمام البيع.');
            }
        }
        finally {
            setBusy(false);
        }
    }
    async function openShift() {
        setBusy(true);
        setError(null);
        try {
            await openShiftShared(Number(openingCash) || 0);
            setClosing(null);
        }
        catch (exception) {
            setError(exception instanceof ApiError ? exception.message : 'تعذر فتح الوردية.');
        }
        finally {
            setBusy(false);
        }
    }
    async function closeShift() {
        if (!shift)
            return;
        setBusy(true);
        setError(null);
        try {
            setClosing(await closeShiftShared(Number(countedCash) || 0));
            setCountedCash('');
        }
        catch (exception) {
            setError(exception instanceof ApiError ? exception.message : 'تعذر إغلاق الوردية.');
        }
        finally {
            setBusy(false);
        }
    }
    const errorFor = (key) => fieldErrors[key]?.[0];
    if (!shiftReady) {
        return <div className="card empty">جارٍ التحقق من الوردية…</div>;
    }
    if (!shift) {
        return (<>
        <div className="card__header" style={{ marginBottom: 0 }}>
          <div>
            <h2 className="page-title">نقطة البيع</h2>
            <div className="page-subtitle">افتح وردية بالرصيد الموجود فعلياً في الدرج قبل أول عملية بيع</div>
          </div>
        </div>

        {error && <div className="alert alert--error">{error}</div>}

        {closing ? (<div className="card">
            <h3 style={{ fontSize: 16, marginBottom: 14 }}>تقرير إغلاق الوردية</h3>
            <div className="form-grid form-grid--three">
              <div>
                <div className="muted">النقدية الافتتاحية</div>
                <div style={{ fontWeight: 700 }}>{closing.shift.openingCash.toFixed(2)}</div>
              </div>
              <div>
                <div className="muted">المتوقع في الدرج</div>
                <div style={{ fontWeight: 700 }}>{closing.expectedCash.toFixed(2)}</div>
              </div>
              <div>
                <div className="muted">المعدود</div>
                <div style={{ fontWeight: 700 }}>{closing.countedCash.toFixed(2)}</div>
              </div>
              <div>
                <div className="muted">الفرق</div>
                <div style={{ fontWeight: 700, color: closing.difference === 0 ? 'var(--success)' : 'var(--danger)' }}>
                  {closing.difference.toFixed(2)}
                </div>
              </div>
              <div>
                <div className="muted">عدد الفواتير</div>
                <div style={{ fontWeight: 700 }}>{closing.salesCount}</div>
              </div>
              <div>
                <div className="muted">إجمالي المبيعات</div>
                <div style={{ fontWeight: 700 }}>{closing.salesTotal.toFixed(2)}</div>
              </div>
            </div>
          </div>) : null}

        <form className="card" onSubmit={(event) => {
                event.preventDefault();
                void openShift();
            }}>
          <div className="form-grid">
            <div className="field field--plain">
              <label htmlFor="openingCash">النقدية الافتتاحية (الدرج)</label>
              <input id="openingCash" type="number" min={0} step="0.01" value={openingCash} onChange={(event) => setOpeningCash(event.target.value)}/>
            </div>
          </div>
          <div className="form-actions">
            <button className="btn btn--primary" type="submit" disabled={busy}>
              {busy ? 'جارٍ الفتح…' : 'فتح وردية'}
            </button>
          </div>
        </form>
      </>);
    }
    if (receipt) {
        return (<>
        <div className="card__header" style={{ marginBottom: 0 }}>
          <div>
            <h2 className="page-title">تم إتمام البيع</h2>
            <div className="page-subtitle">فاتورة {receipt.invoiceNo}</div>
          </div>
          <div style={{ display: 'flex', gap: 8 }}>
            <button className="btn btn--ghost" type="button" onClick={() => window.print()}>
              طباعة الإيصال
            </button>
            <button className="btn btn--primary" type="button" onClick={() => setReceipt(null)}>
              بيع جديد
            </button>
          </div>
        </div>

        <div className="card receipt" id="receipt">
          <div style={{ textAlign: 'center', marginBottom: 12 }}>
            <div style={{ fontWeight: 800, fontSize: 18 }}>{receipt.receipt.pharmacyName}</div>
            <div className="muted">{receipt.receipt.branchName}</div>
            {receipt.receipt.pharmacyAddress && <div className="muted">{receipt.receipt.pharmacyAddress}</div>}
            {receipt.receipt.pharmacyPhone && <div className="muted" dir="ltr">{receipt.receipt.pharmacyPhone}</div>}
            <div className="muted" style={{ fontSize: 12 }}>
              فاتورة {receipt.receipt.invoiceNo} — {new Date(receipt.receipt.issuedAt).toLocaleString('ar-EG')}
            </div>
            <div className="muted" style={{ fontSize: 12 }}>الكاشير: {receipt.receipt.cashierName}</div>
          </div>

          <table>
            <thead>
              <tr>
                <th>الصنف</th>
                <th>الكمية</th>
                <th>السعر</th>
                <th>الإجمالي</th>
              </tr>
            </thead>
            <tbody>
              {receipt.receipt.lines.map((line, index) => (<tr key={index}>
                  <td>{line.itemName}</td>
                  <td>
                    {line.quantity} {line.unitLabel}
                  </td>
                  <td>{line.unitPrice.toFixed(2)}</td>
                  <td>{line.lineTotal.toFixed(2)}</td>
                </tr>))}
            </tbody>
          </table>

          <div style={{ marginTop: 14, display: 'grid', gap: 6 }}>
            <div style={{ display: 'flex', justifyContent: 'space-between' }}>
              <span className="muted">الإجمالي قبل الخصم</span>
              <span>{(receipt.receipt.subtotal + receipt.receipt.discount).toFixed(2)}</span>
            </div>
            <div style={{ display: 'flex', justifyContent: 'space-between' }}>
              <span className="muted">الخصم</span>
              <span>{receipt.receipt.discount.toFixed(2)}</span>
            </div>
            <div style={{ display: 'flex', justifyContent: 'space-between', fontWeight: 800, fontSize: 16 }}>
              <span>المطلوب</span>
              <span>{receipt.receipt.total.toFixed(2)}</span>
            </div>
            {receipt.receipt.customerName && (<div style={{ display: 'flex', justifyContent: 'space-between' }}>
                <span className="muted">المريض</span>
                <span>{receipt.receipt.customerName}</span>
              </div>)}
            <div style={{ display: 'flex', justifyContent: 'space-between' }}>
              <span className="muted">{receipt.receipt.paymentTypeLabel}</span>
              <span>{receipt.receipt.paidAmount?.toFixed(2) ?? '—'}</span>
            </div>
            {receipt.receipt.onAccount > 0 && (<div style={{ display: 'flex', justifyContent: 'space-between' }}>
                <span className="muted">على الحساب</span>
                <span>{receipt.receipt.onAccount.toFixed(2)}</span>
              </div>)}
            {receipt.receipt.change !== null && (<div style={{ display: 'flex', justifyContent: 'space-between' }}>
                <span className="muted">الباقي</span>
                <span>{receipt.receipt.change.toFixed(2)}</span>
              </div>)}
          </div>
          {receipt.receipt.footer && <p style={{ textAlign: 'center', marginTop: 14 }}>{receipt.receipt.footer}</p>}
        </div>
      </>);
    }
    return (<>
      <div className="card__header" style={{ marginBottom: 0 }}>
        <div>
          <h2 className="page-title">نقطة البيع</h2>
          <div className="page-subtitle">امسح الباركود أو ابحث بالاسم لإضافة صنف</div>
        </div>
        <div style={{ display: 'flex', gap: 8, alignItems: 'center' }}>
          <input className="field--plain" style={{ padding: '10px 14px', border: '1px solid var(--border)', borderRadius: 999 }} placeholder="النقدية المعدودة" value={countedCash} onChange={(event) => setCountedCash(event.target.value)} type="number" min={0}/>
          <button className="btn btn--ghost" type="button" onClick={() => void closeShift()} disabled={busy}>
            إغلاق الوردية
          </button>
        </div>
      </div>

      {error && (<div className="alert alert--error" role="alert">
          <div>
            <strong>{error}</strong>
            {Object.entries(fieldErrors).length > 0 && (<ul style={{ margin: '6px 0 0', paddingInlineStart: 18 }}>
                {Object.entries(fieldErrors).map(([key, messages]) => (<li key={key}>{messages.join(' ')}</li>))}
              </ul>)}
          </div>
        </div>)}

      <div style={{ display: 'grid', gridTemplateColumns: 'minmax(0, 1.35fr) minmax(0, 1fr)', gap: 20, alignItems: 'start' }}>
        <div className="card">
          <div className="field field--plain">
            <label htmlFor="pos-search">بحث عن صنف</label>
            <input id="pos-search" ref={searchRef} value={search} onChange={(event) => {
                setSearch(event.target.value);
                onScanChange(event);
            }} onKeyDown={onScanKeyDown} placeholder="اسم الصنف أو الباركود — امسح الباركود أو اكتب للبحث" autoFocus/>
          </div>

          {results.length > 0 && (<div style={{ marginTop: 14, display: 'grid', gap: 8 }}>
              {results.map((item) => (<button key={item.id} type="button" className="btn btn--ghost" style={{ justifyContent: 'space-between', width: '100%' }} onClick={() => void addItem(item)}>
                  <span>
                    {item.nameAr}
                    {item.requiresPrescription && <span className="badge badge--warning" style={{ marginInlineStart: 8 }}>روشتة</span>}
                  </span>
                  <span className="muted" style={{ fontSize: 12 }}>
                    {item.totalQuantity} {item.minUnitLabel}
                  </span>
                </button>))}
            </div>)}

          <div className="table-wrap" style={{ marginTop: 16 }}>
            <table>
              <thead>
                <tr>
                  <th>الصنف</th>
                  <th>الوحدة</th>
                  <th>الكمية</th>
                  <th>السعر</th>
                  <th>خصم</th>
                  <th>الإجمالي</th>
                  <th />
                </tr>
              </thead>
              <tbody>
                {lines.length === 0 ? (<tr>
                    <td colSpan={7}>
                      <div className="empty">السلة فارغة. ابحث عن صنف لإضافته.</div>
                    </td>
                  </tr>) : (lines.map((line) => (<tr key={line.key}>
                      <td>
                        <div style={{ fontWeight: 600 }}>{line.itemNameAr}</div>
                        {line.requiresPrescription && (<div style={{ marginTop: 6, display: 'flex', gap: 6, alignItems: 'center' }}>
                            <span className="badge badge--warning">روشتة</span>
                            <input type="number" placeholder="رقم الروشتة" value={line.prescriptionId ?? ''} onChange={(event) => updateLine(line.key, {
                    prescriptionId: event.target.value ? Number(event.target.value) : null
                })} style={{
                    width: 110,
                    padding: '6px 10px',
                    border: '1px solid var(--border)',
                    borderRadius: 999
                }}/>
                          </div>)}
                        {errorFor(`lines[${lines.indexOf(line)}].prescriptionId`) && (<div className="muted" style={{ fontSize: 11, color: 'var(--danger)' }}>
                            {errorFor(`lines[${lines.indexOf(line)}].prescriptionId`)}
                          </div>)}
                      </td>
                      <td>
                        <select value={line.unit} onChange={(event) => updateLine(line.key, { unit: event.target.value })} style={{ padding: '6px 8px', borderRadius: 10, border: '1px solid var(--border)' }}>
                          {line.units.map((option) => (<option key={option.unit} value={option.unit}>
                              {option.unitLabel}
                            </option>))}
                        </select>
                      </td>
                      <td>
                        <input type="number" min={0} step="0.001" value={line.quantity} onChange={(event) => updateLine(line.key, { quantity: Number(event.target.value) })} style={{ width: 80, padding: '6px 8px', borderRadius: 10, border: '1px solid var(--border)' }}/>
                      </td>
                      <td>
                        <input type="number" min={0} step="0.01" value={line.unitPrice} onChange={(event) => updateLine(line.key, { unitPrice: Number(event.target.value) })} style={{ width: 90, padding: '6px 8px', borderRadius: 10, border: '1px solid var(--border)' }}/>
                      </td>
                      <td>
                        <input type="number" min={0} step="0.01" value={line.discount} onChange={(event) => updateLine(line.key, { discount: Number(event.target.value) })} style={{ width: 80, padding: '6px 8px', borderRadius: 10, border: '1px solid var(--border)' }}/>
                      </td>
                      <td style={{ fontWeight: 600 }}>{(line.quantity * line.unitPrice - line.discount).toFixed(2)}</td>
                      <td>
                        <button className="link-button" type="button" onClick={() => removeLine(line.key)}>
                          حذف
                        </button>
                      </td>
                    </tr>)))}
              </tbody>
            </table>
          </div>
        </div>

        <div className="card">
          <h3 style={{ fontSize: 16, marginBottom: 14 }}>الدفع</h3>

          <div style={{ display: 'grid', gap: 12 }}>
            <div>
              <label className="muted" style={{ fontSize: 13, display: 'block', marginBottom: 6 }}>
                طريقة الدفع
              </label>
              <div style={{ display: 'grid', gridTemplateColumns: 'repeat(4, 1fr)', gap: 6 }}>
                {paymentMethods.map((method) => (<button key={method.value} type="button" className={`btn ${payment.paymentType === method.value ? 'btn--primary' : 'btn--ghost'}`} style={{ padding: '9px 6px', fontSize: 13 }} onClick={() => setPayment({ ...payment, paymentType: method.value })}>
                    {method.label}
                  </button>))}
              </div>
            </div>

            {payment.paymentType === 'Credit' && (<div>
                <label className="muted" style={{ fontSize: 13, display: 'block', marginBottom: 6 }}>
                  المريض صاحب الحساب
                </label>

                {customer ? (<div style={{
                    display: 'flex',
                    alignItems: 'center',
                    justifyContent: 'space-between',
                    gap: 8,
                    border: '1px solid var(--border)',
                    borderRadius: 12,
                    padding: '10px 12px'
                }}>
                    <div>
                      <div style={{ fontWeight: 700 }}>{customer.fullName}</div>
                      <div className="muted" style={{ fontSize: 12 }}>
                        {customer.code}
                        {customer.phone ? ` — ${customer.phone}` : ''}
                        {customerAccount ? ` — مستحق ${money(customerAccount.balance)}` : ''}
                        {customerAccount && customerAccount.availableCredit !== null
                        ? ` — متاح ${money(customerAccount.availableCredit)}`
                        : ''}
                      </div>
                    </div>
                    <button className="link-button" type="button" onClick={clearCustomer}>
                      تغيير
                    </button>
                  </div>) : (<>
                    <input value={customerSearch} onChange={(event) => setCustomerSearch(event.target.value)} placeholder="ابحث بالاسم أو الكود أو الموبايل" style={{ width: '100%', padding: '9px 12px', borderRadius: 10, border: '1px solid var(--border)' }}/>
                    {customerResults.length > 0 && (<div style={{ display: 'grid', gap: 4, marginTop: 6 }}>
                        {customerResults.map((option) => (<button key={option.id} type="button" className="btn btn--ghost" style={{ justifyContent: 'space-between', display: 'flex' }} onClick={() => void chooseCustomer(option)}>
                            <span>{option.fullName}</span>
                            <span className="muted" style={{ fontSize: 12 }}>
                              {option.code}
                              {option.balance > 0 ? ` — مستحق ${money(option.balance)}` : ''}
                            </span>
                          </button>))}
                      </div>)}
                    {customerSearch.trim() && customerResults.length === 0 && (<div className="muted" style={{ fontSize: 12, marginTop: 6 }}>
                        لا يوجد مريض بهذا البحث — سجّله من صفحة المرضى أولاً.
                      </div>)}
                  </>)}
                {fieldErrors.customerId && <span className="field__error">{fieldErrors.customerId[0]}</span>}
              </div>)}

            <div className="field field--plain">
              <label htmlFor="invoiceDiscount">خصم على الفاتورة</label>
              <input id="invoiceDiscount" type="number" min={0} step="0.01" value={payment.invoiceDiscount} onChange={(event) => setPayment({ ...payment, invoiceDiscount: event.target.value })}/>
            </div>

            {(payment.paymentType === 'Cash' || payment.paymentType === 'Credit') && (<div className="field field--plain">
                <label htmlFor="paidAmount">
                  {payment.paymentType === 'Credit' ? 'مدفوع الآن (اختياري)' : 'المبلغ المدفوع'}
                </label>
                <input id="paidAmount" type="number" min={0} step="0.01" value={payment.paidAmount} onChange={(event) => setPayment({ ...payment, paidAmount: event.target.value })}/>
              </div>)}

            {payment.paymentType === 'Credit' && onAccount > 0 && (<div className="muted" style={{ fontSize: 12 }}>
                {money(onAccount)} تُضاف على حساب المريض.
              </div>)}
          </div>

          <div style={{
            marginTop: 16,
            background: 'var(--page-bg)',
            borderRadius: 14,
            padding: '14px 16px',
            display: 'grid',
            gap: 8
        }}>
            <div style={{ display: 'flex', justifyContent: 'space-between' }}>
              <span className="muted">عدد الأصناف</span>
              <span>{lines.length}</span>
            </div>
            <div style={{ display: 'flex', justifyContent: 'space-between' }}>
              <span className="muted">إجمالي الكمية</span>
              <span>{lines.reduce((sum, line) => sum + line.quantity, 0)}</span>
            </div>
            <div style={{ display: 'flex', justifyContent: 'space-between' }}>
              <span className="muted">إجمالي الخصم</span>
              <span>{money(lineDiscounts + invoiceDiscount)}</span>
            </div>
            <div style={{ display: 'flex', justifyContent: 'space-between', fontWeight: 800, fontSize: 18 }}>
              <span>الإجمالي النهائي</span>
              <span>{money(total)}</span>
            </div>
            {payment.paymentType === 'Cash' && Number(payment.paidAmount) > 0 && (<div style={{ display: 'flex', justifyContent: 'space-between' }}>
                <span className="muted">الباقي</span>
                <span>{money(Number(payment.paidAmount) - total)}</span>
              </div>)}
            {payment.paymentType === 'Credit' && onAccount > 0 && (<div style={{ display: 'flex', justifyContent: 'space-between' }}>
                <span className="muted">على حساب المريض</span>
                <span>{money(onAccount)}</span>
              </div>)}
          </div>

          <button className="btn btn--primary btn--block" style={{ marginTop: 16 }} type="button" disabled={busy || lines.length === 0 || (payment.paymentType === 'Credit' && !customer)} onClick={() => setConfirming(true)}>
            إتمام البيع
          </button>
        </div>
      </div>

      {confirming && (<div className="modal-backdrop" role="dialog" aria-modal="true">
          <div className="modal">
            <h3 style={{ fontSize: 18, marginBottom: 8 }}>تأكيد البيع</h3>
            <p className="muted" style={{ marginTop: 0 }}>
              هل أنت متأكد من إتمام عملية البيع؟ المبلغ الإجمالي {money(total)}.
              {payment.paymentType === 'Credit' && customer
            ? ` — ${money(onAccount)} على حساب ${customer.fullName}.`
            : ''}
            </p>
            <div style={{ display: 'flex', gap: 10, justifyContent: 'flex-start', marginTop: 16 }}>
              <button className="btn btn--primary" type="button" disabled={busy} onClick={() => {
                setConfirming(false);
                void submitSale();
            }}>
                {busy ? 'جارٍ الحفظ…' : 'تأكيد البيع'}
              </button>
              <button className="btn btn--ghost" type="button" onClick={() => setConfirming(false)}>
                إلغاء
              </button>
            </div>
          </div>
        </div>)}
    </>);
}
