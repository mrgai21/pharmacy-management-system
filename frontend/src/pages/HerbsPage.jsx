import { useCallback, useEffect, useState } from 'react';
import { api, ApiError } from '../api/client';
const quickSearches = ['السعال', 'عسر الهضم', 'الأرق', 'الإمساك', 'انتفاخ البطن', 'التهاب الحلق'];
const monographFields = [
    { key: 'constituents', label: 'المواد الفعالة' },
    { key: 'contraindications', label: 'ممنوع في' },
    { key: 'warnings', label: 'تحذيرات' },
    { key: 'interactions', label: 'التداخلات الدوائية' },
    { key: 'fertilityPregnancyLactation', label: 'الخصوبة والحمل والرضاعة' },
    { key: 'drivingMachines', label: 'القيادة والآلات' },
    { key: 'undesirableEffects', label: 'الآثار غير المرغوبة' },
    { key: 'overdose', label: 'الجرعة الزائدة' }
];
export function HerbsPage() {
    const [term, setTerm] = useState('');
    const [results, setResults] = useState([]);
    const [selectedId, setSelectedId] = useState(null);
    const [herb, setHerb] = useState(null);
    const [error, setError] = useState(null);
    const [loading, setLoading] = useState(true);
    const [detailLoading, setDetailLoading] = useState(false);
    const search = useCallback(async () => {
        setLoading(true);
        setError(null);
        try {
            const list = await api.herbs(term.trim() || null);
            setResults(list);
            setSelectedId((current) => {
                if (current && list.some((item) => item.id === current))
                    return current;
                return list.length > 0 ? list[0].id : null;
            });
        }
        catch (exception) {
            setError(exception instanceof ApiError ? exception.message : 'تعذر تحميل الأعشاب.');
        }
        finally {
            setLoading(false);
        }
    }, [term]);
    useEffect(() => {
        const timer = setTimeout(search, 250);
        return () => clearTimeout(timer);
    }, [search]);
    useEffect(() => {
        if (selectedId === null) {
            setHerb(null);
            return;
        }
        let cancelled = false;
        setDetailLoading(true);
        api.herb(selectedId)
            .then((detail) => {
            if (!cancelled)
                setHerb(detail);
        })
            .catch((exception) => {
            if (!cancelled)
                setError(exception instanceof ApiError ? exception.message : 'تعذر تحميل بطاقة العشب.');
        })
            .finally(() => {
            if (!cancelled)
                setDetailLoading(false);
        });
        return () => {
            cancelled = true;
        };
    }, [selectedId]);
    return (<>
      <div className="card__header" style={{ marginBottom: 0 }}>
        <div>
          <h2 className="page-title">الأعشاب الطبية</h2>
          <div className="page-subtitle">ابحث بالمرض أو بالمادة الفعالة أو باسم العشب، واقرأ بطاقة العشب قبل الإجابة</div>
        </div>
      </div>

      {error && <div className="alert alert--error">{error}</div>}

      <div className="card">
        <div className="toolbar">
          <div className="field field--plain" style={{ flex: 1 }}>
            <label htmlFor="herbSearch">بحث</label>
            <input id="herbSearch" type="search" placeholder="مثال: السعال، نعناع، منتول" value={term} onChange={(event) => setTerm(event.target.value)} autoFocus/>
          </div>
          {term && (<button type="button" className="btn btn--ghost" onClick={() => setTerm('')}>
              مسح
            </button>)}
        </div>

        <div className="chips" style={{ marginBottom: 14 }}>
          {quickSearches.map((item) => (<button key={item} type="button" className={`chip ${term === item ? 'chip--on' : ''}`} onClick={() => setTerm(item)}>
              {item}
            </button>))}
        </div>

        {loading ? (<div className="spinner">جارٍ البحث…</div>) : results.length === 0 ? (<div className="empty">لا يوجد عشب مطابق. جرّب اسم المرض أو المادة الفعالة.</div>) : (<div className="table-wrap">
            <table className="table">
              <thead>
                <tr>
                  <th>العشب</th>
                  <th>الاسم العلمي</th>
                  <th>يُستخدم في</th>
                  <th>المخزون</th>
                </tr>
              </thead>
              <tbody>
                {results.map((item) => (<tr key={item.id} onClick={() => setSelectedId(item.id)} style={{ cursor: 'pointer', background: item.id === selectedId ? 'var(--surface-2, #f3f5f9)' : undefined }}>
                    <td>
                      <div style={{ fontWeight: 700 }}>{item.nameAr}</div>
                      {item.nameEn && <div className="muted" style={{ fontSize: 12 }}>{item.nameEn}</div>}
                    </td>
                    <td className="muted">{item.scientificName}</td>
                    <td>{item.uses.map((use) => use.disease).join('، ')}</td>
                    <td>
                      {item.inStock ? (<span className="badge badge--success">متوفر</span>) : (<span className="badge badge--neutral">غير متوفر</span>)}
                    </td>
                  </tr>))}
              </tbody>
            </table>
          </div>)}
      </div>

      {detailLoading && <div className="spinner">جارٍ تحميل البطاقة…</div>}

      {herb && !detailLoading && (<div className="card">
          <div className="card__header">
            <div>
              <h3 className="section-title" style={{ marginBottom: 2 }}>{herb.nameAr}</h3>
              <div className="muted" style={{ fontSize: 12 }}>
                {[herb.nameEn, herb.scientificName].filter(Boolean).join(' — ')}
              </div>
            </div>
            {herb.stockItems.length > 0 ? (<span className="badge badge--success">متوفر في المخزون</span>) : (<span className="badge badge--neutral">غير متوفر</span>)}
          </div>

          <h4 className="section-title">الاستخدامات</h4>
          {herb.uses.length === 0 ? (<div className="empty">لا توجد استخدامات مسجلة لهذا العشب.</div>) : (<div className="table-wrap">
              <table className="table">
                <thead>
                  <tr>
                    <th>المرض</th>
                    <th>الجرعة</th>
                    <th>طريقة الاستخدام</th>
                  </tr>
                </thead>
                <tbody>
                  {herb.uses.map((use) => (<tr key={use.disease}>
                      <td>{use.disease}</td>
                      <td>{use.dose ?? '—'}</td>
                      <td className="muted">{use.methodOfUse ?? '—'}</td>
                    </tr>))}
                </tbody>
              </table>
            </div>)}

          <h4 className="section-title">بطاقة العشب</h4>
          <div className="stack">
            {monographFields
                .filter((field) => herb[field.key])
                .map((field) => (<div key={field.key} style={{ display: 'grid', gridTemplateColumns: '190px 1fr', gap: 12, fontSize: 14, alignItems: 'start' }}>
                  <div className="muted">{field.label}</div>
                  <div style={{ lineHeight: 1.7 }}>{herb[field.key]}</div>
                </div>))}
          </div>

          {herb.stockItems.length > 0 && (<>
              <h4 className="section-title">أصناف متاحة في المخزون</h4>
              <div className="chips">
                {herb.stockItems.map((name) => (<span key={name} className="chip chip__meta">{name}</span>))}
              </div>
            </>)}

          <div className="muted" style={{ fontSize: 12, marginTop: 12 }}>
            البطاقة مرجع للصيدلي ولا تُغني عن استشارة الطبيب.
          </div>
        </div>)}
    </>);
}
