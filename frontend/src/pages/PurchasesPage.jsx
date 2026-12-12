import { useCallback, useEffect, useState } from 'react';
import { Link, useSearchParams } from 'react-router-dom';
import { useAuth } from '../auth/AuthContext';
import { api, ApiError } from '../api/client';
const emptyLine = (key) => ({
    key,
    itemId: 0,
    unit: '',
    quantity: '1',
    costUnit: '',
    sellPrice: '',
    batch: '',
    expDate: '',
    unitOptions: []
});
export function PurchasesPage() {
    const {user} = useAuth();
    const [params] = useSearchParams();
    const supplierFilter = Number(params.get('supplierId')) || null;
    const [search, setSearch] = useState('');
    const [page, setPage] = useState(1);
    const [result, setResult] = useState(null);
    const [selected, setSelected] = useState(null);
    const [error, setError] = useState(null);
    const [loading, setLoading] = useState(true);
    const [formOpen, setFormOpen] = useState(false);
    const [suppliers, setSuppliers] = useState([]);
    const [items, setItems] = useState([]);
    const [units, setUnits] = useState([]);
    const [branches, setBranches] = useState([]);
    const [supplierId, setSupplierId] = useState(0);
    const [branchId, setBranchId] = useState(0);
    const [invoiceNo, setInvoiceNo] = useState('');
    const [notes, setNotes] = useState('');
    const [discount, setDiscount] = useState('0');
    const [expenses, setExpenses] = useState('0');
    const [tax, setTax] = useState('0');
    const [lines, setLines] = useState([emptyLine(1)]);
    const [saving, setSaving] = useState(false);
    const [fieldErrors, setFieldErrors] = useState({});
    const [priceDraft, setPriceDraft] = useState({});
    const [priceSaving, setPriceSaving] = useState(false);
    const [priceError, setPriceError] = useState(null);
    const [priceSaved, setPriceSaved] = useState(false);
    const load = useCallback(async () => {
        setLoading(true);
        setError(null);
        try {
            setResult(await api.purchases({ search, page, pageSize: 10, supplierId: supplierFilter }));
        }
        catch (exception) {
            setError(exception instanceof ApiError ? exception.message : 'تعذر تحميل فواتير المشتريات.');
        }
        finally {
            setLoading(false);
        }
    }, [search, page, supplierFilter]);
    useEffect(() => {
        const timer = setTimeout(load, 250);
        return () => clearTimeout(timer);
    }, [load]);
    async function openForm() {
        setFormOpen(true);
        setFieldErrors({});
        if (suppliers.length === 0) {
            try {
                const [supplierList, reference, itemPage] = await Promise.all([
                    api.suppliers(),
                    api.referenceData(),
                    api.items({ pageSize: 200 })
                ]);
                setSuppliers(supplierList);
                setUnits(reference.units);
                setBranches(reference.branches);
                setItems(itemPage.items);
                setSupplierId(supplierList[0]?.id ?? 0);
                setBranchId(reference.branches[0]?.id ?? 0);
            }
            catch (exception) {
                setError(exception instanceof ApiError ? exception.message : 'تعذر تحميل بيانات الفاتورة.');
            }
        }
    }
    const subTotal = lines.reduce((sum, line) => {
        const quantity = Number(line.quantity) || 0;
        const cost = Number(line.costUnit) || 0;
        return sum + quantity * cost;
    }, 0);
    const total = subTotal - (Number(discount) || 0) + (Number(expenses) || 0) + (Number(tax) || 0);
    function updateLine(key, patch) {
        setLines((current) => current.map((line) => (line.key === key ? { ...line, ...patch } : line)));
    }
    async function pickItem(key, itemId) {
        updateLine(key, { itemId });
        if (!itemId)
            return;
        try {
            const [price, detail] = await Promise.all([api.salePrice(itemId), api.item(itemId)]);
            const unit = price.prices.at(-1);
            updateLine(key, {
                unit: unit?.unit ?? detail.minUnit,
                sellPrice: unit ? unit.unitPrice.toFixed(2) : '',
                unitOptions: [detail.maxUnit, detail.midUnit, detail.minUnit].filter((code, index, all) => Boolean(code) && all.indexOf(code) === index)
            });
        }
        catch {
            // The price is only a suggestion; the receiver can type it.
        }
    }
    async function postDraft(id) {
        setError(null);
        try {
            await api.postPurchase(id);
            await load();
        }
        catch (exception) {
            setError(exception instanceof ApiError ? exception.message : 'تعذر ترحيل المسودة.');
        }
    }
    async function deleteDraft(id) {
        setError(null);
        try {
            await api.deletePurchaseDraft(id);
            await load();
        }
        catch (exception) {
            setError(exception instanceof ApiError ? exception.message : 'تعذر حذف المسودة.');
        }
    }
    async function save(asDraft) {
        setSaving(true);
        setError(null);
        setFieldErrors({});
        try {
            const created = await api.createPurchase({
                supplierId,
                branchId,
                supplierInvoiceNo: invoiceNo || null,
                invoiceDate: null,
                notes: notes || null,
                saveAsDraft: Boolean(asDraft),
                discount: Number(discount) || 0,
                expenses: Number(expenses) || 0,
                tax: Number(tax) || 0,
                lines: lines
                    .filter((line) => line.itemId > 0)
                    .map((line) => ({
                    itemId: line.itemId,
                    unit: line.unit,
                    quantity: Number(line.quantity),
                    costUnit: Number(line.costUnit),
                    sellPrice: Number(line.sellPrice),
                    bonusQuantity: Number(line.bonusQuantity) || 0,
                    batch: line.batch || null,
                    expDate: line.expDate
                }))
            });
            setFormOpen(false);
            setLines([emptyLine(1)]);
            setInvoiceNo('');
            setNotes('');
            setSelected(created);
            await load();
        }
        catch (exception) {
            if (exception instanceof ApiError) {
                setFieldErrors(exception.fieldErrors);
                setError(exception.message);
            }
            else {
                setError('تعذر حفظ فاتورة المشتريات.');
            }
        }
        finally {
            setSaving(false);
        }
    }
    function editPrice(lineId, value) {
        setPriceSaved(false);
        setPriceError(null);
        setPriceDraft((current) => ({ ...current, [lineId]: value }));
    }

    async function savePrices() {
        if (!selected) {
            return;
        }
        const lines = Object.entries(priceDraft)
            .filter(([, value]) => value !== '')
            .map(([lineId, value]) => ({ lineId: Number(lineId), sellPrice: Number(value) }));
        if (lines.length === 0) {
            setPriceError('لم تغيّر أي سعر.');
            return;
        }
        setPriceSaving(true);
        setPriceError(null);
        setPriceSaved(false);
        try {
            const updated = await api.updatePurchasePrices(selected.id, lines);
            setSelected(updated);
            setPriceDraft({});
            setPriceSaved(true);
        }
        catch (exception) {
            setPriceError(exception instanceof ApiError ? exception.message : 'تعذر حفظ الأسعار.');
        }
        finally {
            setPriceSaving(false);
        }
    }

    async function openPurchase(id) {
        try {
            setSelected(await api.purchase(id));
            setPriceDraft({});
            setPriceError(null);
            setPriceSaved(false);
        }
        catch (exception) {
            setError(exception instanceof ApiError ? exception.message : 'تعذر تحميل الفاتورة.');
        }
    }
    return (<>
      <div className="card__header" style={{ marginBottom: 0 }}>
        <div>
          <h2 className="page-title">المشتريات</h2>
          <div className="page-subtitle">
            {result ? `${result.totalCount} فاتورة مشتريات` : 'جارٍ التحميل…'} — كل سطر يستقبل دفعة بصلاحية وتدخل المخزون فوراً
          </div>
        </div>
        <div style={{ display: 'flex', gap: 8, flexWrap: 'wrap' }}>
          {supplierFilter && <Link className="btn btn--ghost" to="/purchases">عرض كل الفواتير</Link>}
          {user?.role === 'Administrator' && <Link className="btn btn--ghost" to="/suppliers">إدارة الموردين</Link>}
          <button type="button" className="btn btn--primary" onClick={() => void openForm()}>+ فاتورة مشتريات</button>
        </div>
      </div>

      {error && <div className="alert alert--error">{error}</div>}

      <div className="card">
        <div className="toolbar">
          <div className="field field--plain">
            <label htmlFor="search">بحث</label>
            <input id="search" value={search} onChange={(event) => {
            setPage(1);
            setSearch(event.target.value);
        }} placeholder="اسم المورد أو رقم فاتورته"/>
          </div>
        </div>
      </div>

      <div className="card">
        {loading && !result ? (<div className="empty">جارٍ التحميل…</div>) : result && result.items.length === 0 ? (<div className="empty">
            <strong>لا توجد فواتير مشتريات</strong>
            <span className="muted">سجّل فاتورة من زر «فاتورة مشتريات» لتظهر هنا.</span>
          </div>) : (<div className="table-wrap">
            <table>
              <thead>
                <tr>
                  <th>رقم الفاتورة</th>
                  <th>المورد</th>
                  <th>التاريخ</th>
                  <th>الفرع</th>
                  <th>المستلم</th>
                  <th>الأسطر</th>
                  <th>الإجمالي</th>
                  <th>الحالة</th>
                </tr>
              </thead>
              <tbody>
                {result?.items.map((purchase) => (<tr key={purchase.id} style={{ cursor: 'pointer' }} onClick={() => void openPurchase(purchase.id)}>
                    <td style={{ fontWeight: 600 }}>{purchase.supplierInvoiceNo ?? `#${purchase.id}`}</td>
                    <td>{purchase.supplierName}</td>
                    <td>{new Date(purchase.invoiceDate).toLocaleDateString('ar-EG')}</td>
                    <td className="muted">{purchase.branchName}</td>
                    <td className="muted">{purchase.userName}</td>
                    <td>{purchase.lineCount}</td>
                    <td style={{ fontWeight: 600 }}>{purchase.totalCost.toFixed(2)} ج.م</td>
                    <td>
                      <span className={`badge ${purchase.status === 'Draft' ? 'badge--warning' : 'badge--success'}`}>{purchase.statusLabel}</span>
                      {purchase.status === 'Draft' && (<div style={{ display: 'flex', gap: 6, marginTop: 6 }}>
                          <button type="button" className="btn btn--ghost" onClick={(event) => { event.stopPropagation(); void postDraft(purchase.id); }}>ترحيل</button>
                          <button type="button" className="btn btn--ghost" onClick={(event) => { event.stopPropagation(); void deleteDraft(purchase.id); }}>حذف</button>
                        </div>)}
                    </td>
                  </tr>))}
              </tbody>
            </table>
          </div>)}

        {result && result.totalCount > 0 && (<div className="pagination">
            <span>
              عرض {(result.page - 1) * result.pageSize + 1}-{Math.min(result.page * result.pageSize, result.totalCount)} من{' '}
              {result.totalCount} فاتورة
            </span>
            <div style={{ display: 'flex', gap: 8 }}>
              <button className="btn btn--ghost" disabled={!result.hasPreviousPage} onClick={() => setPage((value) => value - 1)}>
                السابق
              </button>
              <button className="btn btn--ghost" disabled={!result.hasNextPage} onClick={() => setPage((value) => value + 1)}>
                التالي
              </button>
            </div>
          </div>)}
      </div>

      {formOpen && (<div className="modal-backdrop">
          <div className="modal modal--wide">
            <div className="card__header">
              <div>
                <h3 style={{ fontSize: 16 }}>فاتورة مشتريات جديدة</h3>
                <div className="muted" style={{ fontSize: 12 }}>
                  البنود {subTotal.toFixed(2)} − خصم {(Number(discount) || 0).toFixed(2)} + مصاريف {(Number(expenses) || 0).toFixed(2)} + ضريبة {(Number(tax) || 0).toFixed(2)} = {total.toFixed(2)} ج.م — {lines.filter((line) => line.itemId > 0).length} سطر
                </div>
              </div>
              <button type="button" className="btn btn--ghost" onClick={() => setFormOpen(false)}>
                إغلاق
              </button>
            </div>

            <div className="form-grid">
              <div className="field field--plain">
                <label htmlFor="supplier">المورد</label>
                <select id="supplier" value={supplierId} onChange={(event) => setSupplierId(Number(event.target.value))}>
                  {suppliers.map((supplier) => (<option key={supplier.id} value={supplier.id}>
                      {supplier.name}
                    </option>))}
                </select>
              </div>

              <div className="field field--plain">
                <label htmlFor="branch">الفرع</label>
                <select id="branch" value={branchId} onChange={(event) => setBranchId(Number(event.target.value))}>
                  {branches.map((branch) => (<option key={branch.id} value={branch.id}>
                      {branch.name}
                    </option>))}
                </select>
              </div>

              <div className="field field--plain">
                <label htmlFor="invoiceNo">رقم فاتورة المورد (اختياري)</label>
                <input id="invoiceNo" value={invoiceNo} onChange={(event) => setInvoiceNo(event.target.value)}/>
              </div>

              <div className="field field--plain">
                <label htmlFor="notes">ملاحظات</label>
                <input id="notes" value={notes} onChange={(event) => setNotes(event.target.value)}/>
              </div>

              <div className="field field--plain">
                <label htmlFor="discount">خصم الفاتورة</label>
                <input id="discount" value={discount} onChange={(event) => setDiscount(event.target.value)} inputMode="decimal"/>
              </div>

              <div className="field field--plain">
                <label htmlFor="expenses">مصاريف الفاتورة</label>
                <input id="expenses" value={expenses} onChange={(event) => setExpenses(event.target.value)} inputMode="decimal"/>
              </div>

              <div className="field field--plain">
                <label htmlFor="tax">ضريبة الفاتورة</label>
                <input id="tax" value={tax} onChange={(event) => setTax(event.target.value)} inputMode="decimal"/>
              </div>
            </div>

            <div className="section-title">
              <h3 style={{ fontSize: 15 }}>الأسطر</h3>
              <button type="button" className="btn btn--ghost" onClick={() => setLines([...lines, emptyLine(Date.now())])}>
                + سطر
              </button>
            </div>

            <div className="table-wrap">
              <table>
                <thead>
                  <tr>
                    <th>الصنف</th>
                    <th>الوحدة</th>
                    <th>الكمية</th>
                    <th>بونص</th>
                    <th>سعر التكلفة</th>
                    <th>سعر البيع</th>
                    <th>الدفعة</th>
                    <th>الصلاحية</th>
                    <th />
                  </tr>
                </thead>
                <tbody>
                  {lines.map((line) => {
                return (<tr key={line.key}>
                        <td style={{ minWidth: 220 }}>
                          <select value={line.itemId} onChange={(event) => void pickItem(line.key, Number(event.target.value))}>
                            <option value={0}>اختر صنفاً</option>
                            {items.map((candidate) => (<option key={candidate.id} value={candidate.id}>
                                {candidate.nameAr}
                              </option>))}
                          </select>
                          {fieldErrors[`lines[${lines.indexOf(line)}].itemId`] && (<span className="field__error">{fieldErrors[`lines[${lines.indexOf(line)}].itemId`][0]}</span>)}
                        </td>
                        <td>
                          <select value={line.unit} onChange={(event) => updateLine(line.key, { unit: event.target.value })}>
                            <option value="">—</option>
                            {line.unitOptions
                        .map((code) => (<option key={code} value={code}>
                                  {units.find((unit) => unit.code === code)?.label ?? code}
                                </option>))}
                          </select>
                        </td>
                        <td>
                          <input value={line.quantity} onChange={(event) => updateLine(line.key, { quantity: event.target.value })} inputMode="decimal" style={{ width: 80 }}/>
                        </td>
                        <td>
                          <input value={line.bonusQuantity ?? '0'} onChange={(event) => updateLine(line.key, { bonusQuantity: event.target.value })} inputMode="decimal" style={{ width: 70 }}/>
                        </td>
                        <td>
                          <input value={line.costUnit} onChange={(event) => updateLine(line.key, { costUnit: event.target.value })} inputMode="decimal" style={{ width: 90 }}/>
                        </td>
                        <td>
                          <input value={line.sellPrice} onChange={(event) => updateLine(line.key, { sellPrice: event.target.value })} inputMode="decimal" style={{ width: 90 }}/>
                        </td>
                        <td>
                          <input value={line.batch} onChange={(event) => updateLine(line.key, { batch: event.target.value })} style={{ width: 100 }}/>
                        </td>
                        <td>
                          <input type="date" value={line.expDate} onChange={(event) => updateLine(line.key, { expDate: event.target.value })}/>
                        </td>
                        <td>
                          <button type="button" className="link-button" onClick={() => setLines(lines.filter((candidate) => candidate.key !== line.key))} disabled={lines.length === 1}>
                            حذف
                          </button>
                        </td>
                      </tr>);
            })}
                </tbody>
              </table>
            </div>

            <div className="form-actions">
              <button type="button" className="btn btn--primary" onClick={() => void save(false)} disabled={saving}>
                {saving ? 'جارٍ الحفظ…' : 'حفظ الفاتورة وإدخال المخزون'}
              </button>
              <button type="button" className="btn btn--ghost" onClick={() => void save(true)} disabled={saving}>
                حفظ كمسودة
              </button>
              <button type="button" className="btn btn--ghost" onClick={() => setFormOpen(false)}>
                إلغاء
              </button>
            </div>
          </div>
        </div>)}

      {selected && (<div className="card">
          <div className="card__header">
            <div>
              <h3 style={{ fontSize: 16 }}>فاتورة {selected.supplierInvoiceNo ?? `#${selected.id}`}</h3>
              <div className="muted" style={{ fontSize: 12 }}>
                {selected.supplierName} — {new Date(selected.invoiceDate).toLocaleDateString('ar-EG')} — {selected.branchName}
              </div>
            </div>
            <button type="button" className="btn btn--ghost" onClick={() => setSelected(null)}>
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
                  <th>سعر التكلفة</th>
                  <th>سعر البيع</th>
                  <th>الدفعة</th>
                  <th>الصلاحية</th>
                  <th>الإجمالي</th>
                </tr>
              </thead>
              <tbody>
                {selected.lines.map((line) => (<tr key={line.id}>
                    <td>
                      <div style={{ fontWeight: 600 }}>{line.itemNameAr}</div>
                      <div className="muted" style={{ fontSize: 12 }}>
                        {line.itemCode}
                      </div>
                    </td>
                    <td>{line.unitLabel}</td>
                    <td>{line.quantity}</td>
                    <td>{line.costUnit.toFixed(2)}</td>
                    <td>
                      <input value={priceDraft[line.id] ?? line.sellPrice.toFixed(2)} onChange={(event) => editPrice(line.id, event.target.value)} inputMode="decimal" style={{ width: 90 }} aria-label={`سعر البيع ${line.itemNameAr}`}/>
                      {line.sellPrice < line.costUnit && (<span className="badge badge--warning" style={{ marginInlineStart: 6 }}>
                          أقل من التكلفة
                        </span>)}
                    </td>
                    <td>{line.batch ?? '—'}</td>
                    <td>
                      {new Date(line.expDate).toLocaleDateString('ar-EG')}
                      {line.isExpired && (<span className="badge badge--danger" style={{ marginInlineStart: 6 }}>
                          منتهية
                        </span>)}
                    </td>
                    <td style={{ fontWeight: 600 }}>{line.totalCost.toFixed(2)}</td>
                  </tr>))}
              </tbody>
            </table>
          </div>

          <div style={{ marginTop: 14, display: 'flex', justifyContent: 'space-between', fontWeight: 800, maxWidth: 320 }}>
            <span>الإجمالي</span>
            <span>{selected.totalCost.toFixed(2)} ج.م</span>
          </div>

          {priceError && <div className="alert alert--error" style={{ marginTop: 12 }}>{priceError}</div>}
          {priceSaved && (<div className="alert alert--success" style={{ marginTop: 12 }}>
              تم حفظ الأسعار. نقطة البيع تستخدم سعر آخر فاتورة مشتريات للصنف.
            </div>)}

          <div className="form-actions" style={{ justifyContent: 'flex-start' }}>
            <button type="button" className="btn btn--primary" onClick={() => void savePrices()} disabled={priceSaving}>
              {priceSaving ? 'جارٍ الحفظ…' : 'حفظ أسعار البيع'}
            </button>
            <span className="muted" style={{ fontSize: 12 }}>
              عدّل السعر في العمود ثم احفظ. السعر الأقل من التكلفة مسموح ويظهر بعلامة.
            </span>
          </div>
        </div>)}
    </>);
}
