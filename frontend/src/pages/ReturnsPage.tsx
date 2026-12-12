import { useCallback, useEffect, useState } from 'react';
import { api, ApiError } from '../api/client';
import type {
  EnumOption,
  GeneralReturnSummary,
  ItemSummary,
  PagedResult,
  Sale,
  SalesReturnSummary
} from '../api/types';

type Tab = 'sale' | 'general' | 'history';

type ReturnDraft = { quantity: string; restock: boolean };

type GeneralDraft = {
  key: number;
  itemId: number;
  unit: string;
  unitOptions: string[];
  quantity: string;
  retailPrice: string;
  discountPercent: string;
  expiryDate: string;
  batch: string;
  addToStock: boolean;
};

const emptyGeneralLine = (key: number): GeneralDraft => ({
  key,
  itemId: 0,
  unit: '',
  unitOptions: [],
  quantity: '1',
  retailPrice: '',
  discountPercent: '0',
  expiryDate: '',
  batch: '',
  addToStock: true
});

export function ReturnsPage() {
  const [tab, setTab] = useState<Tab>('sale');
  const [error, setError] = useState<string | null>(null);
  const [notice, setNotice] = useState<string | null>(null);

  // --- sales return
  const [invoiceSearch, setInvoiceSearch] = useState('');
  const [matches, setMatches] = useState<PagedResult<import('../api/types').SaleSummary> | null>(null);
  const [invoice, setInvoice] = useState<Sale | null>(null);
  const [drafts, setDrafts] = useState<Record<number, ReturnDraft>>({});
  const [saving, setSaving] = useState(false);
  const [fieldErrors, setFieldErrors] = useState<Record<string, string[]>>({});

  // --- general return
  const [items, setItems] = useState<ItemSummary[]>([]);
  const [units, setUnits] = useState<EnumOption[]>([]);
  const [generalLines, setGeneralLines] = useState<GeneralDraft[]>([emptyGeneralLine(1)]);
  const [settled, setSettled] = useState(true);

  // --- history
  const [salesHistory, setSalesHistory] = useState<PagedResult<SalesReturnSummary> | null>(null);
  const [generalHistory, setGeneralHistory] = useState<PagedResult<GeneralReturnSummary> | null>(null);

  const loadHistory = useCallback(async () => {
    try {
      const [sales, general] = await Promise.all([
        api.salesReturns({ pageSize: 10 }),
        api.generalReturns({ pageSize: 10 })
      ]);

      setSalesHistory(sales);
      setGeneralHistory(general);
    } catch (exception) {
      setError(exception instanceof ApiError ? exception.message : 'تعذر تحميل سجل المرتجعات.');
    }
  }, []);

  useEffect(() => {
    void loadHistory();
  }, [loadHistory]);

  useEffect(() => {
    if (tab !== 'general' || items.length > 0) return;

    void (async () => {
      try {
        const [reference, itemPage] = await Promise.all([api.referenceData(), api.items({ pageSize: 200 })]);
        setUnits(reference.units);
        setItems(itemPage.items);
      } catch (exception) {
        setError(exception instanceof ApiError ? exception.message : 'تعذر تحميل الأصناف.');
      }
    })();
  }, [tab, items.length]);

  const searchTimer = invoiceSearch.trim();

  useEffect(() => {
    if (searchTimer.length === 0) {
      setMatches(null);
      return;
    }

    const timer = setTimeout(() => {
      void api
        .sales({ search: searchTimer, pageSize: 5 })
        .then(setMatches)
        .catch(() => setMatches(null));
    }, 300);

    return () => clearTimeout(timer);
  }, [searchTimer]);

  async function openInvoice(id: number) {
    setError(null);
    setNotice(null);
    setFieldErrors({});

    try {
      const sale = await api.sale(id);
      setInvoice(sale);
      setDrafts(
        Object.fromEntries(
          sale.lines.map((line) => [line.salesInvoiceItemId, { quantity: '', restock: true }])
        )
      );
    } catch (exception) {
      setError(exception instanceof ApiError ? exception.message : 'تعذر تحميل الفاتورة.');
    }
  }

  const refundTotal = invoice
    ? invoice.lines.reduce((sum, line) => {
        const draft = drafts[line.salesInvoiceItemId];
        const quantity = Number(draft?.quantity) || 0;
        const unitRefund = line.quantity > 0 ? line.subtotal / line.quantity : 0;
        return sum + quantity * unitRefund;
      }, 0)
    : 0;

  async function submitSalesReturn() {
    if (!invoice) return;

    setSaving(true);
    setError(null);
    setNotice(null);
    setFieldErrors({});

    try {
      const lines = invoice.lines
        .map((line) => ({
          salesInvoiceItemId: line.salesInvoiceItemId,
          quantity: Number(drafts[line.salesInvoiceItemId]?.quantity) || 0,
          restock: drafts[line.salesInvoiceItemId]?.restock ?? true
        }))
        .filter((line) => line.quantity > 0);

      const created = await api.createSalesReturn({ invoiceId: invoice.id, lines });

      setNotice(
        `تم تسجيل المرتجع رقم ${created.id} على الفاتورة ${created.invoiceNo} — المبلغ المردود ${created.refundAmount.toFixed(2)} ج.م (${created.refundMethodLabel})`
      );
      setInvoice(null);
      setDrafts({});
      setInvoiceSearch('');
      await loadHistory();
    } catch (exception) {
      if (exception instanceof ApiError) {
        setFieldErrors(exception.fieldErrors);
        setError(exception.message);
      } else {
        setError('تعذر تسجيل المرتجع.');
      }
    } finally {
      setSaving(false);
    }
  }

  const generalTotal = generalLines.reduce((sum, line) => {
    const quantity = Number(line.quantity) || 0;
    const retail = Number(line.retailPrice) || 0;
    const discount = Number(line.discountPercent) || 0;
    return sum + quantity * retail * (1 - discount / 100);
  }, 0);

  async function pickGeneralItem(key: number, itemId: number) {
    setGeneralLines((current) =>
      current.map((line) => (line.key === key ? { ...line, itemId } : line))
    );

    if (!itemId) return;

    try {
      const detail = await api.item(itemId);
      setGeneralLines((current) =>
        current.map((line) =>
          line.key === key
            ? {
                ...line,
                unit: line.unit || detail.minUnit,
                unitOptions: [detail.maxUnit, detail.midUnit, detail.minUnit].filter(
                  (code, index, all) => Boolean(code) && all.indexOf(code) === index
                )
              }
            : line
        )
      );
    } catch {
      // The unit list is a convenience; the receiver can still submit.
    }
  }

  async function submitGeneralReturn() {
    setSaving(true);
    setError(null);
    setNotice(null);
    setFieldErrors({});

    try {
      const created = await api.createGeneralReturn({
        lines: generalLines
          .filter((line) => line.itemId > 0)
          .map((line) => ({
            itemId: line.itemId,
            unit: line.unit,
            quantity: Number(line.quantity),
            retailPrice: Number(line.retailPrice),
            discountPercent: Number(line.discountPercent),
            expiryDate: line.expiryDate,
            addToStock: line.addToStock,
            batch: line.batch || null
          })),
        exchangeInvoiceId: null,
        settled
      });

      setNotice(
        created.netBalance >= 0
          ? `تم تسجيل المرتجع العام رقم ${created.id} — المستحق للمريض ${created.netBalance.toFixed(2)} ج.م`
          : `تم تسجيل المرتجع العام رقم ${created.id} — المستحق على المريض ${Math.abs(created.netBalance).toFixed(2)} ج.م`
      );
      setGeneralLines([emptyGeneralLine(1)]);
      await loadHistory();
    } catch (exception) {
      if (exception instanceof ApiError) {
        setFieldErrors(exception.fieldErrors);
        setError(exception.message);
      } else {
        setError('تعذر تسجيل المرتجع العام.');
      }
    } finally {
      setSaving(false);
    }
  }

  return (
    <>
      <div className="card__header" style={{ marginBottom: 0 }}>
        <div>
          <h2 className="page-title">المرتجعات</h2>
          <div className="page-subtitle">
            مرتجع على فاتورة، أو مرتجع بدون فاتورة — كلاهما يحدّث المخزون والدرج
          </div>
        </div>
      </div>

      <div className="card">
        <div style={{ display: 'flex', gap: 8, flexWrap: 'wrap' }}>
          <button
            type="button"
            className={`btn ${tab === 'sale' ? 'btn--primary' : 'btn--ghost'}`}
            onClick={() => setTab('sale')}
          >
            مرتجع بيع
          </button>
          <button
            type="button"
            className={`btn ${tab === 'general' ? 'btn--primary' : 'btn--ghost'}`}
            onClick={() => setTab('general')}
          >
            مرتجع بدون فاتورة
          </button>
          <button
            type="button"
            className={`btn ${tab === 'history' ? 'btn--primary' : 'btn--ghost'}`}
            onClick={() => setTab('history')}
          >
            سجل المرتجعات
          </button>
        </div>
      </div>

      {error && <div className="alert alert--error">{error}</div>}
      {notice && <div className="alert alert--success">{notice}</div>}

      {tab === 'sale' && (
        <>
          <div className="card">
            <div className="toolbar">
              <div className="field field--plain">
                <label htmlFor="invoiceSearch">رقم الفاتورة أو اسم العميل</label>
                <input
                  id="invoiceSearch"
                  value={invoiceSearch}
                  onChange={(event) => setInvoiceSearch(event.target.value)}
                  placeholder="INV-20261212-0001"
                />
              </div>
            </div>

            {matches && matches.items.length > 0 && (
              <div className="table-wrap" style={{ marginTop: 12 }}>
                <table>
                  <thead>
                    <tr>
                      <th>الفاتورة</th>
                      <th>التاريخ</th>
                      <th>العميل</th>
                      <th>الإجمالي</th>
                      <th />
                    </tr>
                  </thead>
                  <tbody>
                    {matches.items.map((sale) => (
                      <tr key={sale.id}>
                        <td style={{ fontWeight: 600 }}>{sale.invoiceNo}</td>
                        <td>{new Date(sale.invoiceDate).toLocaleString('ar-EG')}</td>
                        <td>{sale.customerName ?? 'زائر'}</td>
                        <td>{sale.totalAmount.toFixed(2)} ج.م</td>
                        <td style={{ textAlign: 'left' }}>
                          <button type="button" className="link-button" onClick={() => void openInvoice(sale.id)}>
                            اختيار
                          </button>
                        </td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
            )}
          </div>

          {invoice && (
            <div className="card">
              <div className="card__header">
                <div>
                  <h3 style={{ fontSize: 16 }}>فاتورة {invoice.invoiceNo}</h3>
                  <div className="muted" style={{ fontSize: 12 }}>
                    {new Date(invoice.invoiceDate).toLocaleString('ar-EG')} — {invoice.customerName ?? 'زائر'} —{' '}
                    {invoice.paymentTypeLabel}
                  </div>
                </div>
                <div className="muted">المبلغ المردود {refundTotal.toFixed(2)} ج.م</div>
              </div>

              <div className="table-wrap">
                <table>
                  <thead>
                    <tr>
                      <th>الصنف</th>
                      <th>الوحدة</th>
                      <th>المباع</th>
                      <th>مرتجع سابقاً</th>
                      <th>المتبقي</th>
                      <th>سعر الوحدة</th>
                      <th>الكمية المرتجعة</th>
                      <th>يعود للمخزون</th>
                    </tr>
                  </thead>
                  <tbody>
                    {invoice.lines.map((line) => {
                      const draft = drafts[line.salesInvoiceItemId] ?? { quantity: '', restock: true };

                      return (
                        <tr key={line.salesInvoiceItemId}>
                          <td style={{ fontWeight: 600 }}>{line.itemNameAr}</td>
                          <td>{line.selectedUnitLabel}</td>
                          <td>{line.quantity}</td>
                          <td>{line.returnedQuantity}</td>
                          <td>{line.remainingQuantity}</td>
                          <td>{(line.quantity > 0 ? line.subtotal / line.quantity : 0).toFixed(2)}</td>
                          <td>
                            <input
                              value={draft.quantity}
                              onChange={(event) =>
                                setDrafts((current) => ({
                                  ...current,
                                  [line.salesInvoiceItemId]: { ...draft, quantity: event.target.value }
                                }))
                              }
                              inputMode="decimal"
                              style={{ width: 90 }}
                              placeholder="0"
                            />
                          </td>
                          <td>
                            <input
                              type="checkbox"
                              checked={draft.restock}
                              onChange={(event) =>
                                setDrafts((current) => ({
                                  ...current,
                                  [line.salesInvoiceItemId]: { ...draft, restock: event.target.checked }
                                }))
                              }
                            />
                          </td>
                        </tr>
                      );
                    })}
                  </tbody>
                </table>
              </div>

              {Object.keys(fieldErrors).length > 0 && (
                <div className="alert alert--error" style={{ marginTop: 12 }}>
                  {Object.entries(fieldErrors).map(([field, messages]) => (
                    <div key={field}>
                      {field}: {messages[0]}
                    </div>
                  ))}
                </div>
              )}

              <div className="form-actions">
                <button
                  type="button"
                  className="btn btn--primary"
                  onClick={() => void submitSalesReturn()}
                  disabled={saving || refundTotal <= 0}
                >
                  {saving ? 'جارٍ الحفظ…' : `تسجيل المرتجع (${refundTotal.toFixed(2)} ج.م)`}
                </button>
                <button type="button" className="btn btn--ghost" onClick={() => setInvoice(null)}>
                  إلغاء
                </button>
              </div>
            </div>
          )}
        </>
      )}

      {tab === 'general' && (
        <div className="card">
          <div className="card__header">
            <div>
              <h3 style={{ fontSize: 16 }}>مرتجع بدون فاتورة</h3>
              <div className="muted" style={{ fontSize: 12 }}>
                اقرأ تاريخ الانتهاء من العلبة — الخصم على سعر البيع هو ما يحدد تكلفة الصنف
              </div>
            </div>
            <div className="muted">القيمة {generalTotal.toFixed(2)} ج.م</div>
          </div>

          <div className="table-wrap">
            <table>
              <thead>
                <tr>
                  <th>الصنف</th>
                  <th>الوحدة</th>
                  <th>الكمية</th>
                  <th>سعر البيع</th>
                  <th>خصم %</th>
                  <th>الانتهاء</th>
                  <th>الدفعة</th>
                  <th>للمخزون</th>
                  <th />
                </tr>
              </thead>
              <tbody>
                {generalLines.map((line) => (
                  <tr key={line.key}>
                    <td style={{ minWidth: 220 }}>
                      <select value={line.itemId} onChange={(event) => void pickGeneralItem(line.key, Number(event.target.value))}>
                        <option value={0}>اختر صنفاً</option>
                        {items.map((item) => (
                          <option key={item.id} value={item.id}>
                            {item.nameAr}
                          </option>
                        ))}
                      </select>
                    </td>
                    <td>
                      <select
                        value={line.unit}
                        onChange={(event) =>
                          setGeneralLines((current) =>
                            current.map((candidate) =>
                              candidate.key === line.key ? { ...candidate, unit: event.target.value } : candidate
                            )
                          )
                        }
                      >
                        <option value="">—</option>
                        {line.unitOptions.map((code) => (
                          <option key={code} value={code}>
                            {units.find((unit) => unit.code === code)?.label ?? code}
                          </option>
                        ))}
                      </select>
                    </td>
                    {(['quantity', 'retailPrice', 'discountPercent'] as const).map((field) => (
                      <td key={field}>
                        <input
                          value={line[field]}
                          onChange={(event) =>
                            setGeneralLines((current) =>
                              current.map((candidate) =>
                                candidate.key === line.key ? { ...candidate, [field]: event.target.value } : candidate
                              )
                            )
                          }
                          inputMode="decimal"
                          style={{ width: 85 }}
                        />
                      </td>
                    ))}
                    <td>
                      <input
                        type="date"
                        value={line.expiryDate}
                        onChange={(event) =>
                          setGeneralLines((current) =>
                            current.map((candidate) =>
                              candidate.key === line.key ? { ...candidate, expiryDate: event.target.value } : candidate
                            )
                          )
                        }
                      />
                    </td>
                    <td>
                      <input
                        value={line.batch}
                        onChange={(event) =>
                          setGeneralLines((current) =>
                            current.map((candidate) =>
                              candidate.key === line.key ? { ...candidate, batch: event.target.value } : candidate
                            )
                          )
                        }
                        style={{ width: 90 }}
                      />
                    </td>
                    <td>
                      <input
                        type="checkbox"
                        checked={line.addToStock}
                        onChange={(event) =>
                          setGeneralLines((current) =>
                            current.map((candidate) =>
                              candidate.key === line.key ? { ...candidate, addToStock: event.target.checked } : candidate
                            )
                          )
                        }
                      />
                    </td>
                    <td>
                      <button
                        type="button"
                        className="link-button"
                        disabled={generalLines.length === 1}
                        onClick={() => setGeneralLines(generalLines.filter((candidate) => candidate.key !== line.key))}
                      >
                        حذف
                      </button>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>

          {Object.keys(fieldErrors).length > 0 && (
            <div className="alert alert--error" style={{ marginTop: 12 }}>
              {Object.entries(fieldErrors).map(([field, messages]) => (
                <div key={field}>
                  {field}: {messages[0]}
                </div>
              ))}
            </div>
          )}

          <div className="form-actions">
            <button
              type="button"
              className="btn btn--ghost"
              onClick={() => setGeneralLines([...generalLines, emptyGeneralLine(Date.now())])}
            >
              + سطر
            </button>
            <label style={{ display: 'flex', alignItems: 'center', gap: 8, fontSize: 14 }}>
              <input type="checkbox" checked={settled} onChange={(event) => setSettled(event.target.checked)} />
              تسوية نقدية من الدرج
            </label>
            <button
              type="button"
              className="btn btn--primary"
              onClick={() => void submitGeneralReturn()}
              disabled={saving || generalTotal <= 0}
            >
              {saving ? 'جارٍ الحفظ…' : 'تسجيل المرتجع'}
            </button>
          </div>
        </div>
      )}

      {tab === 'history' && (
        <div className="split">
          <div className="card">
            <div className="card__header">
              <h3 style={{ fontSize: 16 }}>مرتجعات على فواتير</h3>
            </div>
            {salesHistory && salesHistory.items.length === 0 ? (
              <div className="empty">لا توجد مرتجعات بعد.</div>
            ) : (
              <div className="table-wrap">
                <table>
                  <thead>
                    <tr>
                      <th>#</th>
                      <th>الفاتورة</th>
                      <th>العميل</th>
                      <th>المبلغ</th>
                      <th>التاريخ</th>
                    </tr>
                  </thead>
                  <tbody>
                    {salesHistory?.items.map((row) => (
                      <tr key={row.id}>
                        <td className="muted">{row.id}</td>
                        <td style={{ fontWeight: 600 }}>{row.invoiceNo}</td>
                        <td>{row.customerName ?? 'زائر'}</td>
                        <td>{row.refundAmount.toFixed(2)} ج.م</td>
                        <td className="muted">{new Date(row.date).toLocaleDateString('ar-EG')}</td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
            )}
          </div>

          <div className="card">
            <div className="card__header">
              <h3 style={{ fontSize: 16 }}>مرتجعات بدون فاتورة</h3>
            </div>
            {generalHistory && generalHistory.items.length === 0 ? (
              <div className="empty">لا توجد مرتجعات بعد.</div>
            ) : (
              <div className="table-wrap">
                <table>
                  <thead>
                    <tr>
                      <th>#</th>
                      <th>القيمة</th>
                      <th>الصافي</th>
                      <th>التسوية</th>
                      <th>التاريخ</th>
                    </tr>
                  </thead>
                  <tbody>
                    {generalHistory?.items.map((row) => (
                      <tr key={row.id}>
                        <td className="muted">{row.id}</td>
                        <td>{row.totalValue.toFixed(2)}</td>
                        <td style={{ fontWeight: 600 }}>{row.netBalance.toFixed(2)}</td>
                        <td>
                          {row.settled ? (
                            <span className="badge badge--success">تمت</span>
                          ) : (
                            <span className="badge badge--warning">معلّقة</span>
                          )}
                        </td>
                        <td className="muted">{new Date(row.date).toLocaleDateString('ar-EG')}</td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
            )}
          </div>
        </div>
      )}
    </>
  );
}
