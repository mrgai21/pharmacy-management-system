import { useCallback, useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { api, ApiError } from '../api/client';
export function ItemsPage() {
    const [search, setSearch] = useState('');
    const [category, setCategory] = useState('');
    const [categories, setCategories] = useState([]);
    const [page, setPage] = useState(1);
    const [result, setResult] = useState(null);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState(null);
    const [label, setLabel] = useState(null);
    const [copies, setCopies] = useState(6);

    async function openLabel(item) {
        setError(null);
        try {
            const svg = await api.itemBarcode(item.id);
            setLabel({ item, svg });
        }
        catch (exception) {
            setError(exception instanceof ApiError ? exception.message : 'تعذر تحميل باركود الصنف.');
        }
    }
    useEffect(() => {
        api
            .referenceData()
            .then((data) => setCategories(data.categories))
            .catch(() => setCategories([]));
    }, []);
    const load = useCallback(async () => {
        setLoading(true);
        setError(null);
        try {
            setResult(await api.items({ search, category, page, pageSize: 10 }));
        }
        catch (exception) {
            setError(exception instanceof ApiError ? exception.message : 'تعذر تحميل الأصناف.');
        }
        finally {
            setLoading(false);
        }
    }, [search, category, page]);
    useEffect(() => {
        const timer = setTimeout(load, 250);
        return () => clearTimeout(timer);
    }, [load]);
    return (<>
      <div className="card__header" style={{ marginBottom: 0 }}>
        <div>
          <h2 className="page-title">الأصناف</h2>
          <div className="page-subtitle">
            {result ? `${result.totalCount} صنف مسجل` : 'جارٍ التحميل…'} — ابحث بالاسم أو الكود أو الباركود
          </div>
        </div>
        <Link className="btn btn--primary" to="/items/new">
          + صنف جديد
        </Link>
      </div>

      <div className="card">
        <div className="toolbar">
          <div className="field field--plain">
            <label htmlFor="search">بحث</label>
            <input id="search" value={search} onChange={(event) => {
            setPage(1);
            setSearch(event.target.value);
        }} placeholder="اسم الصنف، الكود، الباركود"/>
          </div>
          <div className="field field--plain">
            <label htmlFor="category">التصنيف</label>
            <select id="category" value={category} onChange={(event) => {
            setPage(1);
            setCategory(event.target.value);
        }}>
              <option value="">كل التصنيفات</option>
              {categories.map((option) => (<option key={option.code} value={option.code}>
                  {option.label}
                </option>))}
            </select>
          </div>
        </div>
      </div>

      {error && (<div className="alert alert--error" role="alert">
          {error}
        </div>)}

      <div className="card">
        {loading && !result ? (<div className="empty">جارٍ تحميل الأصناف…</div>) : result && result.items.length === 0 ? (<div className="empty">
            <strong>لا توجد أصناف مطابقة</strong>
            <span className="muted">جرّب كلمة بحث أخرى أو أضف صنفاً جديداً.</span>
          </div>) : (<div className="table-wrap">
            <table>
              <thead>
                <tr>
                  <th>الكود</th>
                  <th>اسم الصنف</th>
                  <th>التصنيف</th>
                  <th>الوحدة</th>
                  <th>الرصيد</th>
                  <th>الحالة</th>
                  <th />
                </tr>
              </thead>
              <tbody>
                {result?.items.map((item) => (<tr key={item.id}>
                    <td className="muted">{item.code}</td>
                    <td>
                      <div style={{ fontWeight: 600 }}>{item.nameAr}</div>
                      <div className="muted" style={{ fontSize: 12 }}>
                        {item.nameEn ?? '—'}
                      </div>
                    </td>
                    <td>{item.categoryLabel}</td>
                    <td>{item.minUnitLabel}</td>
                    <td style={{ fontWeight: 600 }}>
                      {item.totalQuantity.toLocaleString('ar-EG')}
                      {item.isBelowMinStock && (<>
                          {' '}
                          <span className="badge badge--warning" title={`الحد الأدنى ${item.minStockLevel}`}>
                            منخفض
                          </span>
                        </>)}
                    </td>
                    <td>
                      {item.requiresPrescription && <span className="badge badge--warning">روشتة</span>}{' '}
                      {item.isSellingSuspended ? (<span className="badge badge--danger">البيع موقوف</span>) : (<span className="badge badge--success">متاح</span>)}
                    </td>
                    <td>
                      <div className="row-actions">
                        <Link className="link-button" to={`/items/${item.id}/stock`}>
                          الدفعات
                        </Link>
                        <Link className="link-button" to={`/items/${item.id}/edit`}>
                          تعديل
                        </Link>
                        <button type="button" className="link-button" onClick={() => void openLabel(item)}>
                          باركود
                        </button>
                      </div>
                    </td>
                  </tr>))}
              </tbody>
            </table>
          </div>)}

        {label && (<div className="card label-card" style={{ marginTop: 16 }}>
            <div className="card__header">
              <h3 style={{ fontSize: 16 }}>ملصقات {label.item.nameAr}</h3>
              <button type="button" className="btn btn--ghost" onClick={() => setLabel(null)}>إغلاق</button>
            </div>
            <div className="toolbar" style={{ alignItems: 'flex-end' }}>
              <div className="field field--plain">
                <label htmlFor="copies">عدد الملصقات</label>
                <input id="copies" type="number" min={1} max={60} value={copies} onChange={(event) => setCopies(Number(event.target.value))}/>
              </div>
              <button type="button" className="btn btn--primary" onClick={() => window.print()}>طباعة</button>
            </div>
            <div className="label-sheet">
              {Array.from({ length: Math.min(Math.max(copies, 1), 60) }, (_, index) => (<div key={index} className="label">
                  <div className="label__name">{label.item.nameAr}</div>
                  <div className="label__barcode" dangerouslySetInnerHTML={{ __html: label.svg }}/>
                  <div className="label__code">{(label.item.barcode && label.item.barcode.trim()) || label.item.code}</div>
                </div>))}
            </div>
          </div>)}

        {result && result.totalCount > 0 && (<div className="pagination">
            <span>
              صفحة {result.page} من {Math.max(result.totalPages, 1)}
            </span>
            <div style={{ display: 'flex', gap: 8 }}>
              <button className="btn btn--ghost" onClick={() => setPage((value) => Math.max(1, value - 1))} disabled={!result.hasPreviousPage}>
                السابق
              </button>
              <button className="btn btn--ghost" onClick={() => setPage((value) => value + 1)} disabled={!result.hasNextPage}>
                التالي
              </button>
            </div>
          </div>)}
      </div>
    </>);
}
