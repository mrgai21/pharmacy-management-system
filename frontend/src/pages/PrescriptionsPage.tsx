import { useCallback, useEffect, useState } from 'react';
import { api, ApiError } from '../api/client';
import type { PagedResult, PrescriptionListItem } from '../api/types';

export function PrescriptionsPage() {
  const [search, setSearch] = useState('');
  const [page, setPage] = useState(1);
  const [result, setResult] = useState<PagedResult<PrescriptionListItem> | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [loading, setLoading] = useState(true);

  const load = useCallback(async () => {
    setLoading(true);
    setError(null);

    try {
      setResult(await api.prescriptions({ search, page, pageSize: 10 }));
    } catch (exception) {
      setError(exception instanceof ApiError ? exception.message : 'تعذر تحميل الروشتات.');
    } finally {
      setLoading(false);
    }
  }, [search, page]);

  useEffect(() => {
    const timer = setTimeout(load, 250);
    return () => clearTimeout(timer);
  }, [load]);

  return (
    <>
      <div className="card__header" style={{ marginBottom: 0 }}>
        <div>
          <h2 className="page-title">الروشتات</h2>
          <div className="page-subtitle">
            {result ? `${result.totalCount} روشتة مصوّرة` : 'جارٍ التحميل…'} — كل روشتة مرتبطة بصنف وصفها الطبيب
          </div>
        </div>
      </div>

      <div className="card">
        <div className="toolbar">
          <div className="field field--plain">
            <label htmlFor="search">بحث</label>
            <input
              id="search"
              value={search}
              onChange={(event) => {
                setPage(1);
                setSearch(event.target.value);
              }}
              placeholder="اسم المريض أو الموبايل أو الصنف"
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
            <strong>لا توجد روشتات مطابقة</strong>
            <span className="muted">تُسجَّل الروشتة من شاشة نقطة البيع عند صرف دواء يحتاج وصفة.</span>
          </div>
        ) : (
          <div className="table-wrap">
            <table>
              <thead>
                <tr>
                  <th>#</th>
                  <th>المريض</th>
                  <th>الموبايل</th>
                  <th>الصنف المصروف</th>
                  <th>الصيدلي</th>
                  <th>التاريخ</th>
                  <th>الحالة</th>
                </tr>
              </thead>
              <tbody>
                {result?.items.map((item) => (
                  <tr key={item.id}>
                    <td className="muted">{item.id}</td>
                    <td style={{ fontWeight: 600 }}>{item.customerName}</td>
                    <td>{item.customerPhone || '—'}</td>
                    <td>{item.itemNameAr}</td>
                    <td className="muted">{item.dispensedByName}</td>
                    <td>{new Date(item.dispensedAt).toLocaleString('ar-EG')}</td>
                    <td>
                      {item.isAttachedToSale ? (
                        <span className="badge badge--success">مصروفة</span>
                      ) : (
                        <span className="badge badge--warning">غير مصروفة</span>
                      )}
                    </td>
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
              {result.totalCount} روشتة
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
