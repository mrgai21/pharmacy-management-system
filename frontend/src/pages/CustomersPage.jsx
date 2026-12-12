import { useCallback, useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { api, ApiError } from '../api/client';
export function CustomersPage() {
    const [search, setSearch] = useState('');
    const [page, setPage] = useState(1);
    const [result, setResult] = useState(null);
    const [error, setError] = useState(null);
    const [loading, setLoading] = useState(true);
    const load = useCallback(async () => {
        setLoading(true);
        setError(null);
        try {
            setResult(await api.customers({ search, page, pageSize: 10 }));
        }
        catch (exception) {
            setError(exception instanceof ApiError ? exception.message : 'تعذر تحميل المرضى.');
        }
        finally {
            setLoading(false);
        }
    }, [search, page]);
    useEffect(() => {
        const timer = setTimeout(load, 250);
        return () => clearTimeout(timer);
    }, [load]);
    return (<>
      <div className="card__header" style={{ marginBottom: 0 }}>
        <div>
          <h2 className="page-title">المرضى</h2>
          <div className="page-subtitle">
            {result ? `${result.totalCount} مريض مسجّل` : 'جارٍ التحميل…'} — الصيدلي يسجّل بيانات المريض، وحساب الآجل يظهر بجانب اسمه
          </div>
        </div>
        <Link to="/customers/new" className="btn btn--primary">
          + تسجيل مريض
        </Link>
      </div>

      <div className="card">
        <div className="toolbar">
          <div className="field field--plain">
            <label htmlFor="search">بحث</label>
            <input id="search" value={search} onChange={(event) => {
            setPage(1);
            setSearch(event.target.value);
        }} placeholder="الاسم أو الكود أو رقم الموبايل"/>
          </div>
        </div>
      </div>

      {error && <div className="alert alert--error">{error}</div>}

      <div className="card">
        {loading && !result ? (<div className="empty">جارٍ التحميل…</div>) : result && result.items.length === 0 ? (<div className="empty">
            <strong>لا يوجد مرضى مطابقون</strong>
            <span className="muted">جرّب كلمة بحث أخرى أو سجّل مريضاً جديداً.</span>
          </div>) : (<div className="table-wrap">
            <table>
              <thead>
                <tr>
                  <th>الكود</th>
                  <th>الاسم</th>
                  <th>الموبايل</th>
                  <th>الأمراض المزمنة</th>
                  <th>المستحق على الحساب</th>
                  <th>حد الائتمان</th>
                  <th />
                </tr>
              </thead>
              <tbody>
                {result?.items.map((customer) => (<tr key={customer.id}>
                    <td className="muted" style={{ whiteSpace: 'nowrap' }}>{customer.code}</td>
                    <td style={{ fontWeight: 600 }}>{customer.fullName}</td>
                    <td>{customer.phone ?? '—'}</td>
                    <td>
                      {customer.chronicDiseaseLabels.length === 0 ? (<span className="muted">لا يوجد</span>) : (<div className="chips">
                          {customer.chronicDiseaseLabels.map((label) => (<span key={label} className="chip chip--on">
                              {label}
                            </span>))}
                        </div>)}
                    </td>
                    <td style={{ whiteSpace: 'nowrap', fontWeight: customer.balance > 0 ? 600 : 400, color: customer.balance > 0 ? 'var(--danger)' : undefined }}>
                      {customer.balance > 0 ? `${customer.balance.toFixed(2)} ج.م` : '—'}
                    </td>
                    <td className="muted" style={{ whiteSpace: 'nowrap' }}>{customer.creditLimit > 0 ? `${customer.creditLimit.toFixed(2)} ج.م` : 'بلا حد'}</td>
                    <td style={{ textAlign: 'left', whiteSpace: 'nowrap' }}>
                      <Link to={`/customers/${customer.id}/account`} className="link-button">
                        الحساب
                      </Link>
                      <Link to={`/customers/${customer.id}`} className="link-button" style={{ marginInlineStart: 10 }}>
                        تعديل
                      </Link>
                    </td>
                  </tr>))}
              </tbody>
            </table>
          </div>)}

        {result && result.totalCount > 0 && (<div className="pagination">
            <span>
              عرض {(result.page - 1) * result.pageSize + 1}-{Math.min(result.page * result.pageSize, result.totalCount)} من{' '}
              {result.totalCount} مريض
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
    </>);
}
