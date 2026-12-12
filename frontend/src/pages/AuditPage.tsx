import { useCallback, useEffect, useState } from 'react';
import { api, ApiError } from '../api/client';
import type { AuditEntry, PagedResult } from '../api/types';

function toDateInput(date: Date) {
  return date.toISOString().slice(0, 10);
}

const today = new Date();

const presets = [
  { label: 'اليوم', from: toDateInput(today), to: toDateInput(today) },
  { label: 'آخر 7 أيام', from: toDateInput(new Date(today.getTime() - 6 * 86400000)), to: toDateInput(today) },
  { label: 'آخر 30 يوم', from: toDateInput(new Date(today.getTime() - 29 * 86400000)), to: toDateInput(today) }
];

export function AuditPage() {
  const [from, setFrom] = useState(presets[1].from);
  const [to, setTo] = useState(presets[1].to);
  const [search, setSearch] = useState('');
  const [page, setPage] = useState(1);
  const [result, setResult] = useState<PagedResult<AuditEntry> | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [loading, setLoading] = useState(true);

  const load = useCallback(async () => {
    setLoading(true);
    setError(null);

    try {
      setResult(await api.audit({ from, to, search, page, pageSize: 25 }));
    } catch (exception) {
      setError(exception instanceof ApiError ? exception.message : 'تعذر تحميل سجل النشاط.');
    } finally {
      setLoading(false);
    }
  }, [from, to, search, page]);

  useEffect(() => {
    const timer = setTimeout(load, 250);
    return () => clearTimeout(timer);
  }, [load]);

  return (
    <>
      <div className="card__header" style={{ marginBottom: 0 }}>
        <div>
          <h2 className="page-title">سجل النشاط</h2>
          <div className="page-subtitle">
            {result ? `${result.totalCount} حركة` : 'جارٍ التحميل…'} — كل عملية تُسجَّل باسم من قام بها ووقتها
          </div>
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
            <label htmlFor="search">بحث</label>
            <input
              id="search"
              value={search}
              onChange={(event) => {
                setPage(1);
                setSearch(event.target.value);
              }}
              placeholder="اسم الموظف أو نوع الحركة"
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
            <strong>لا توجد حركات في هذه الفترة</strong>
            <span className="muted">جرّب توسيع نطاق التاريخ.</span>
          </div>
        ) : (
          <div className="table-wrap">
            <table>
              <thead>
                <tr>
                  <th>الوقت</th>
                  <th>الموظف</th>
                  <th>الحركة</th>
                  <th>السجل</th>
                  <th>المرجع</th>
                </tr>
              </thead>
              <tbody>
                {result?.items.map((entry) => (
                  <tr key={entry.id}>
                    <td className="muted">{new Date(entry.occurredAt).toLocaleString('ar-EG')}</td>
                    <td style={{ fontWeight: 600 }}>{entry.userName}</td>
                    <td>{entry.summary}</td>
                    <td className="muted">{entry.entityType ?? '—'}</td>
                    <td className="muted">{entry.entityId ?? '—'}</td>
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
              {result.totalCount} حركة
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
    </>
  );
}
