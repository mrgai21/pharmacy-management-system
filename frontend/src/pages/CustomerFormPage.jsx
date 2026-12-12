import { useEffect, useState } from 'react';
import { Link, useNavigate, useParams } from 'react-router-dom';
import { api, ApiError } from '../api/client';
const emptyForm = {
    fullName: '',
    phone: '',
    phone2: '',
    address: '',
    isActive: true,
    creditLimit: '5000',
    diseases: []
};
export function CustomerFormPage() {
    const { id } = useParams();
    const customerId = id ? Number(id) : null;
    const navigate = useNavigate();
    const [form, setForm] = useState(emptyForm);
    const [options, setOptions] = useState([]);
    const [code, setCode] = useState(null);
    const [diagnosed, setDiagnosed] = useState({});
    const [fieldErrors, setFieldErrors] = useState({});
    const [error, setError] = useState(null);
    const [loading, setLoading] = useState(true);
    const [saving, setSaving] = useState(false);
    useEffect(() => {
        let alive = true;
        async function load() {
            try {
                const reference = await api.referenceData();
                if (!alive)
                    return;
                setOptions(reference.chronicDiseases);
                if (customerId) {
                    const customer = await api.customer(customerId);
                    if (!alive)
                        return;
                    setCode(customer.code);
                    setForm({
                        fullName: customer.fullName,
                        phone: customer.phone ?? '',
                        phone2: customer.phone2 ?? '',
                        address: customer.address ?? '',
                        isActive: customer.isActive,
                        creditLimit: String(customer.creditLimit),
                        diseases: customer.chronicDiseases.map((item) => item.disease)
                    });
                    setDiagnosed(Object.fromEntries(customer.chronicDiseases.map((item) => [item.disease, item.diagnosedDate])));
                }
            }
            catch (exception) {
                if (alive)
                    setError(exception instanceof ApiError ? exception.message : 'تعذر تحميل البيانات.');
            }
            finally {
                if (alive)
                    setLoading(false);
            }
        }
        void load();
        return () => {
            alive = false;
        };
    }, [customerId]);
    function toggleDisease(code) {
        setForm((current) => ({
            ...current,
            diseases: current.diseases.includes(code)
                ? current.diseases.filter((item) => item !== code)
                : [...current.diseases, code]
        }));
    }
    async function submit(event) {
        event.preventDefault();
        setSaving(true);
        setError(null);
        setFieldErrors({});
        const payload = {
            fullName: form.fullName,
            phone: form.phone || null,
            phone2: form.phone2 || null,
            address: form.address || null,
            chronicDiseases: form.diseases,
            creditLimit: Number(form.creditLimit)
        };
        try {
            if (customerId) {
                await api.updateCustomer(customerId, { ...payload, isActive: form.isActive });
            }
            else {
                await api.registerCustomer(payload);
            }
            navigate('/customers');
        }
        catch (exception) {
            if (exception instanceof ApiError) {
                setFieldErrors(exception.fieldErrors);
                setError(exception.message);
            }
            else {
                setError('تعذر حفظ بيانات المريض.');
            }
        }
        finally {
            setSaving(false);
        }
    }
    if (loading) {
        return (<div className="card">
        <div className="empty">جارٍ التحميل…</div>
      </div>);
    }
    return (<>
      <div className="card__header" style={{ marginBottom: 0 }}>
        <div>
          <h2 className="page-title">{customerId ? 'تعديل بيانات مريض' : 'تسجيل مريض جديد'}</h2>
          <div className="page-subtitle">
            {code ? `كود المريض ${code} — ` : ''}
            يملأ الصيدلي هذه البيانات في الصيدلية، والمريض لا يسجّل بنفسه
          </div>
        </div>
        <Link to="/customers" className="btn btn--ghost">
          رجوع للقائمة
        </Link>
      </div>

      {error && <div className="alert alert--error">{error}</div>}

      <form className="card" onSubmit={submit}>
        <div className="form-grid">
          <div className="field field--plain">
            <label htmlFor="fullName">اسم المريض</label>
            <input id="fullName" value={form.fullName} onChange={(event) => setForm({ ...form, fullName: event.target.value })} placeholder="الاسم كما يظهر في الروشتة" required/>
            {fieldErrors.fullName && <span className="field__error">{fieldErrors.fullName[0]}</span>}
          </div>

          <div className="field field--plain">
            <label htmlFor="phone">رقم الموبايل</label>
            <input id="phone" value={form.phone} onChange={(event) => setForm({ ...form, phone: event.target.value })} placeholder="01xxxxxxxxx" inputMode="tel"/>
          </div>

          <div className="field field--plain">
            <label htmlFor="phone2">رقم آخر (اختياري)</label>
            <input id="phone2" value={form.phone2} onChange={(event) => setForm({ ...form, phone2: event.target.value })} inputMode="tel"/>
          </div>

          <div className="field field--plain">
            <label htmlFor="address">العنوان</label>
            <input id="address" value={form.address} onChange={(event) => setForm({ ...form, address: event.target.value })} placeholder="المدينة أو الشارع"/>
          </div>
        </div>

        <div className="field field--plain" style={{ marginTop: 16, maxWidth: 320 }}>
          <label htmlFor="creditLimit">حد الائتمان (آجل)</label>
          <input id="creditLimit" type="number" min="0.01" step="0.01" required value={form.creditLimit} onChange={(event) => setForm({ ...form, creditLimit: event.target.value })}/>
          <span className="muted" style={{ fontSize: 12 }}>
            أقصى مبلغ يُسمح للمريض بأخذه على حسابه. الحد الافتراضي للمريض الجديد 5000 ج.م.
          </span>
          {fieldErrors.creditLimit && <span className="field__error">{fieldErrors.creditLimit[0]}</span>}
        </div>

        {customerId && (<div className="field field--plain" style={{ marginTop: 16, maxWidth: 240 }}>
            <label htmlFor="active">حالة الملف</label>
            <select id="active" value={form.isActive ? 'active' : 'inactive'} onChange={(event) => setForm({ ...form, isActive: event.target.value === 'active' })}>
              <option value="active">نشط</option>
              <option value="inactive">موقوف</option>
            </select>
          </div>)}

        <div className="section-title">
          <h3 style={{ fontSize: 16 }}>الأمراض المزمنة</h3>
          <span className="muted" style={{ fontSize: 12 }}>
            اختر كل ما ينطبق على المريض — {form.diseases.length} محدد
          </span>
        </div>

        {fieldErrors.chronicDiseases && <span className="field__error">{fieldErrors.chronicDiseases[0]}</span>}

        <div className="chips chips--selectable">
          {options.map((option) => {
            const selected = form.diseases.includes(option.code);
            return (<button key={option.code} type="button" className={`chip${selected ? ' chip--on' : ''}`} onClick={() => toggleDisease(option.code)} aria-pressed={selected}>
                {option.label}
                {selected && diagnosed[option.code] && (<span className="chip__meta">
                    مُسجّل {new Date(diagnosed[option.code]).toLocaleDateString('ar-EG')}
                  </span>)}
              </button>);
        })}
        </div>

        <div className="form-actions">
          <button type="submit" className="btn btn--primary" disabled={saving}>
            {saving ? 'جارٍ الحفظ…' : customerId ? 'حفظ التعديلات' : 'تسجيل المريض'}
          </button>
          <Link to="/customers" className="btn btn--ghost">
            إلغاء
          </Link>
        </div>
      </form>
    </>);
}
