import { useCallback, useEffect, useState } from 'react';
import { api, ApiError } from '../api/client';
import type { PagedResult, ShiftHandover, ShiftListItem, ShiftReceiver, ShiftTotals } from '../api/types';
import { useAuth } from '../auth/AuthContext';
import { useShift } from '../components/ShiftContext';

export function ShiftPage() {
  const { user } = useAuth();
  // The open shift lives in the shared context, so the top bar's pill and this page never disagree.
  const { shift, refresh } = useShift();
  const [totals, setTotals] = useState<ShiftTotals | null>(null);
  const [receivers, setReceivers] = useState<ShiftReceiver[]>([]);
  const [history, setHistory] = useState<PagedResult<ShiftListItem> | null>(null);
  const [page, setPage] = useState(1);
  const [counted, setCounted] = useState('');
  const [toUserId, setToUserId] = useState(0);
  const [openingCash, setOpeningCash] = useState('200');
  const [result, setResult] = useState<ShiftHandover | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [fieldErrors, setFieldErrors] = useState<Record<string, string[]>>({});
  const [busy, setBusy] = useState(false);

  const load = useCallback(async () => {
    try {
      const [current, page1, people] = await Promise.all([
        api.currentShift(),
        api.shifts({ page, pageSize: 10 }),
        api.shiftReceivers()
      ]);

      setHistory(page1);
      setReceivers(people);

      if (current) {
        setTotals(await api.shiftTotals(current.id));
        const first = people.find((person) => person.id !== current.openedBy);
        setToUserId(first?.id ?? 0);
      }
    } catch (exception) {
      setError(exception instanceof ApiError ? exception.message : 'تعذر تحميل بيانات الوردية.');
    }
  }, [page]);

  useEffect(() => {
    void load();
  }, [load]);

  async function openShift() {
    setBusy(true);
    setError(null);
    setFieldErrors({});

    try {
      await api.openShift(Number(openingCash) || 0);
      await refresh();
      await load();
    } catch (exception) {
      if (exception instanceof ApiError) {
        setFieldErrors(exception.fieldErrors);
        setError(exception.message);
      } else {
        setError('تعذر فتح الوردية.');
      }
    } finally {
      setBusy(false);
    }
  }

  async function handover() {
    if (!shift) return;

    setBusy(true);
    setError(null);
    setFieldErrors({});
    setResult(null);

    try {
      const response = await api.handoverShift(shift.id, Number(counted) || 0, toUserId);
      setResult(response);
      setCounted('');
      await refresh();
      await load();
    } catch (exception) {
      if (exception instanceof ApiError) {
        setFieldErrors(exception.fieldErrors);
        setError(exception.message);
      } else {
        setError('تعذر تسليم الدرج.');
      }
    } finally {
      setBusy(false);
    }
  }

  const countedNumber = Number(counted) || 0;
  const difference = totals ? countedNumber - totals.expectedCash : 0;

  return (
    <>
      <div className="card__header" style={{ marginBottom: 0 }}>
        <div>
          <h2 className="page-title">الوردية والدرج</h2>
          <div className="page-subtitle">تسليم الدرج من موظف لموظف: المعدود يصبح عهدة الوردية التالية</div>
        </div>
      </div>

      {error && <div className="alert alert--error">{error}</div>}

      {!shift ? (
        <div className="card">
          <div className="card__header">
            <div>
              <h3 style={{ fontSize: 16 }}>لا توجد وردية مفتوحة</h3>
              <div className="muted" style={{ fontSize: 12 }}>
                افتح وردية بعهدة بداية قبل أول عملية بيع
              </div>
            </div>
          </div>
          <div className="toolbar">
            <div className="field field--plain">
              <label htmlFor="openingCash">عهدة البداية (ج.م)</label>
              <input id="openingCash" value={openingCash} onChange={(event) => setOpeningCash(event.target.value)} inputMode="decimal" />
              {fieldErrors.openingCash && <span className="field__error">{fieldErrors.openingCash[0]}</span>}
            </div>
            <button type="button" className="btn btn--primary" onClick={() => void openShift()} disabled={busy}>
              {busy ? 'جارٍ الفتح…' : 'فتح وردية'}
            </button>
          </div>
        </div>
      ) : (
        <div className="split">
          <div className="card">
            <div className="card__header">
              <div>
                <h3 style={{ fontSize: 16 }}>الوردية الحالية #{shift.id}</h3>
                <div className="muted" style={{ fontSize: 12 }}>
                  {shift.openedByName} — بدأت {new Date(shift.openedAt).toLocaleString('ar-EG')}
                </div>
              </div>
            </div>

            <div className="stack">
              <div className="row">
                <span className="muted">عهدة البداية</span>
                <span>{shift.openingCash.toFixed(2)} ج.م</span>
              </div>
              <div className="row">
                <span className="muted">عدد عمليات البيع</span>
                <span>{totals?.salesCount ?? 0}</span>
              </div>
              <div className="row">
                <span className="muted">إجمالي المبيعات</span>
                <span>{(totals?.salesTotal ?? 0).toFixed(2)} ج.م</span>
              </div>
              <div className="row">
                <span className="muted">مبيعات نقدية</span>
                <span>{(totals?.cashSales ?? 0).toFixed(2)} ج.م</span>
              </div>
              <div className="row">
                <span className="muted">مبيعات غير نقدية</span>
                <span>{(totals?.nonCashSales ?? 0).toFixed(2)} ج.م</span>
              </div>
              <div className="row">
                <span className="muted">مرتجعات ومصروفات</span>
                <span>{(totals?.drawerNet ?? 0).toFixed(2)} ج.م</span>
              </div>
              <div className="row" style={{ fontWeight: 800 }}>
                <span>المتوقع في الدرج</span>
                <span>{(totals?.expectedCash ?? 0).toFixed(2)} ج.م</span>
              </div>
            </div>
          </div>

          <div className="card">
            <div className="card__header">
              <div>
                <h3 style={{ fontSize: 16 }}>تسليم الدرج</h3>
                <div className="muted" style={{ fontSize: 12 }}>
                  عدّ النقدية ثم سلّمها لموظف آخر؛ يصبح المعدود عهدته
                </div>
              </div>
            </div>

            <div className="form-grid">
              <div className="field field--plain">
                <label htmlFor="counted">النقدية المعدودة</label>
                <input id="counted" value={counted} onChange={(event) => setCounted(event.target.value)} inputMode="decimal" placeholder="0.00" />
                {fieldErrors.countedCash && <span className="field__error">{fieldErrors.countedCash[0]}</span>}
              </div>

              <div className="field field--plain">
                <label htmlFor="receiver">تسليم إلى</label>
                <select id="receiver" value={toUserId} onChange={(event) => setToUserId(Number(event.target.value))}>
                  {receivers
                    .filter((person) => person.id !== shift.openedBy)
                    .map((person) => (
                      <option key={person.id} value={person.id}>
                        {person.displayName} — {person.roleLabel}
                      </option>
                    ))}
                </select>
                {fieldErrors.toUserId && <span className="field__error">{fieldErrors.toUserId[0]}</span>}
              </div>
            </div>

            {counted !== '' && totals && (
              <div className={`alert ${difference === 0 ? 'alert--success' : 'alert--warning'}`} style={{ marginTop: 14 }}>
                {difference === 0
                  ? 'المعدود مطابق للمتوقع.'
                  : difference > 0
                    ? `زيادة ${difference.toFixed(2)} ج.م عن المتوقع.`
                    : `عجز ${Math.abs(difference).toFixed(2)} ج.م عن المتوقع.`}
              </div>
            )}

            <div className="form-actions">
              <button
                type="button"
                className="btn btn--primary"
                onClick={() => void handover()}
                disabled={busy || counted === '' || toUserId === 0}
              >
                {busy ? 'جارٍ التسليم…' : 'تسليم الدرج وإغلاق الوردية'}
              </button>
            </div>

            {result && (
              <div className="alert alert--success" style={{ marginTop: 14 }}>
                أُغلقت الوردية #{result.closed.shift.id} — المتوقع {result.closed.expectedCash.toFixed(2)}، المعدود{' '}
                {result.closed.countedCash.toFixed(2)}، الفرق {result.closed.difference.toFixed(2)} ج.م. فُتحت الوردية #
                {result.opened.id} لـ {result.opened.openedByName} بعهدة {result.opened.openingCash.toFixed(2)} ج.م.
              </div>
            )}
          </div>
        </div>
      )}

      <div className="card">
        <div className="card__header">
          <div>
            <h3 style={{ fontSize: 16 }}>سجل الورديات</h3>
            <div className="muted" style={{ fontSize: 12 }}>
              {user?.displayName} — {history?.totalCount ?? 0} وردية
            </div>
          </div>
        </div>

        <div className="table-wrap">
          <table>
            <thead>
              <tr>
                <th>#</th>
                <th>الموظف</th>
                <th>البداية</th>
                <th>الإغلاق</th>
                <th>عهدة البداية</th>
                <th>المتوقع</th>
                <th>المعدود</th>
                <th>الفرق</th>
                <th>سُلّم إلى</th>
                <th>مبيعات</th>
              </tr>
            </thead>
            <tbody>
              {history?.items.map((row) => (
                <tr key={row.id}>
                  <td className="muted">{row.id}</td>
                  <td style={{ fontWeight: 600 }}>{row.openedByName}</td>
                  <td>{new Date(row.openedAt).toLocaleString('ar-EG')}</td>
                  <td>{row.closedAt ? new Date(row.closedAt).toLocaleString('ar-EG') : <span className="badge badge--success">مفتوحة</span>}</td>
                  <td>{row.openingCash.toFixed(2)}</td>
                  <td>{row.expectedCash?.toFixed(2) ?? '—'}</td>
                  <td>{row.countedCash?.toFixed(2) ?? '—'}</td>
                  <td style={{ color: row.difference && row.difference !== 0 ? 'var(--danger)' : undefined }}>
                    {row.difference?.toFixed(2) ?? '—'}
                  </td>
                  <td className="muted">{row.handedOverToName ?? '—'}</td>
                  <td>{row.salesTotal.toFixed(2)}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>

        {history && history.totalCount > 0 && (
          <div className="pagination">
            <span>
              عرض {(history.page - 1) * history.pageSize + 1}-{Math.min(history.page * history.pageSize, history.totalCount)} من{' '}
              {history.totalCount}
            </span>
            <div style={{ display: 'flex', gap: 8 }}>
              <button className="btn btn--ghost" disabled={!history.hasPreviousPage} onClick={() => setPage((value) => value - 1)}>
                السابق
              </button>
              <button className="btn btn--ghost" disabled={!history.hasNextPage} onClick={() => setPage((value) => value + 1)}>
                التالي
              </button>
            </div>
          </div>
        )}
      </div>
    </>
  );
}
