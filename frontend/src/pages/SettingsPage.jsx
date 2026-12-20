import { useEffect, useState } from 'react';
import { api, ApiError } from '../api/client';
export function SettingsPage() {
    const [form, setForm] = useState(null);
    const [error, setError] = useState(null);
    const [notice, setNotice] = useState(null);
    const [fieldErrors, setFieldErrors] = useState({});
    const [loading, setLoading] = useState(true);
    const [saving, setSaving] = useState(false);
    const [owner, setOwner] = useState({ userName: '', password: '' });
    const [ownerError, setOwnerError] = useState(null);
    const [ownerNotice, setOwnerNotice] = useState(null);
    const [ownerBusy, setOwnerBusy] = useState(false);
    useEffect(() => {
        let alive = true;
        api
            .settings()
            .then((settings) => {
                if (alive)
                    setForm(settings);
            })
            .catch((exception) => {
                if (alive)
                    setError(exception instanceof ApiError ? exception.message : 'تعذر تحميل الإعدادات.');
            })
            .finally(() => {
                if (alive)
                    setLoading(false);
            });
        return () => {
            alive = false;
        };
    }, []);
    async function submit(event) {
        event.preventDefault();
        setSaving(true);
        setError(null);
        setNotice(null);
        setFieldErrors({});
        try {
            const saved = await api.updateSettings({
                pharmacyName: form.pharmacyName,
                pharmacyPhone: form.pharmacyPhone || null,
                pharmacyAddress: form.pharmacyAddress || null,
                receiptFooter: form.receiptFooter || null,
                returnWindowDays: Number(form.returnWindowDays) || 0,
                expiryAlertDays: Number(form.expiryAlertDays) || 0
            });
            setForm(saved);
            setNotice('تم حفظ الإعدادات. الاسم الجديد يظهر على الإيصالات من الآن، وحدود المرتجع والتنبيه تسري على العمليات القادمة.');
        }
        catch (exception) {
            if (exception instanceof ApiError) {
                setError(exception.message);
                setFieldErrors(exception.fieldErrors);
            }
            else {
                setError('تعذر حفظ الإعدادات.');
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
    if (!form) {
        async function createOwnerAccount(event) {
        event.preventDefault();
        setOwnerBusy(true);
        setOwnerError(null);
        setOwnerNotice(null);
        try {
            const result = await api.setOwnerAccount(owner.userName.trim(), owner.password);
            setOwnerNotice(result.message ?? 'تم إنشاء الحساب.');
            setOwner({ userName: owner.userName.trim(), password: '' });
        }
        catch (exception) {
            setOwnerError(Object.values(exception.fieldErrors ?? {}).flat()[0]
                ?? (exception instanceof ApiError ? exception.message : 'تعذر إنشاء حساب صاحب الصيدلية.'));
        }
        finally {
            setOwnerBusy(false);
        }
    }

    return (<>
        {error && <div className="alert alert--error">{error}</div>}
        <div className="card">
          <div className="empty">
            <strong>الإعدادات متاحة للمدير فقط</strong>
            <span className="muted">اسم الصيدلية ومدة المرتجع والتنبيه قبل انتهاء الصلاحية يضبطها مدير النظام.</span>
          </div>
        </div>
      </>);
    }
    return (<>
      <div className="card__header" style={{ marginBottom: 0 }}>
        <div>
          <h2 className="page-title">إعدادات الصيدلية</h2>
          <div className="page-subtitle">
            بيانات الصيدلية التي تُطبع على الإيصال، ومدة قبول المرتجع، ومدى التنبيه قبل انتهاء الصلاحية
          </div>
        </div>
      </div>

      {error && <div className="alert alert--error">{error}</div>}
      {notice && <div className="alert alert--success">{notice}</div>}

      <form className="card" onSubmit={submit}>
        <div className="section-title">
          <h3 style={{ fontSize: 16 }}>بيانات الصيدلية</h3>
          <span className="muted" style={{ fontSize: 12 }}>تظهر على كل إيصال يُطبع من نقطة البيع</span>
        </div>

        <div className="form-grid">
          <div className="field field--plain">
            <label htmlFor="pharmacyName">اسم الصيدلية</label>
            <input id="pharmacyName" value={form.pharmacyName} onChange={(event) => setForm({ ...form, pharmacyName: event.target.value })} required/>
            {fieldErrors.pharmacyName && <span className="field__error">{fieldErrors.pharmacyName[0]}</span>}
          </div>

          <div className="field field--plain">
            <label htmlFor="pharmacyPhone">رقم الهاتف</label>
            <input id="pharmacyPhone" value={form.pharmacyPhone ?? ''} onChange={(event) => setForm({ ...form, pharmacyPhone: event.target.value })} inputMode="tel"/>
            {fieldErrors.pharmacyPhone && <span className="field__error">{fieldErrors.pharmacyPhone[0]}</span>}
          </div>

          <div className="field field--plain">
            <label htmlFor="pharmacyAddress">العنوان</label>
            <input id="pharmacyAddress" value={form.pharmacyAddress ?? ''} onChange={(event) => setForm({ ...form, pharmacyAddress: event.target.value })}/>
            {fieldErrors.pharmacyAddress && <span className="field__error">{fieldErrors.pharmacyAddress[0]}</span>}
          </div>

          <div className="field field--plain">
            <label htmlFor="receiptFooter">تذييل الإيصال</label>
            <input id="receiptFooter" value={form.receiptFooter ?? ''} onChange={(event) => setForm({ ...form, receiptFooter: event.target.value })} placeholder="شكراً لتعاملكم معنا"/>
            {fieldErrors.receiptFooter && <span className="field__error">{fieldErrors.receiptFooter[0]}</span>}
          </div>
        </div>

        <div className="section-title">
          <h3 style={{ fontSize: 16 }}>حدود التشغيل</h3>
          <span className="muted" style={{ fontSize: 12 }}>تسري على العمليات الجديدة</span>
        </div>

        <div className="form-grid">
          <div className="field field--plain">
            <label htmlFor="returnWindowDays">مدة قبول المرتجع (أيام)</label>
            <input id="returnWindowDays" type="number" min={0} max={365} value={form.returnWindowDays} onChange={(event) => setForm({ ...form, returnWindowDays: event.target.value })}/>
            <span className="muted" style={{ fontSize: 12 }}>
              صفر يعني بلا حد: تُقبل الفاتورة في أي وقت. أي رقم يعني أن المرتجع يُرفض بعد انقضاء هذه المدة من تاريخ الفاتورة.
            </span>
            {fieldErrors.returnWindowDays && <span className="field__error">{fieldErrors.returnWindowDays[0]}</span>}
          </div>

          <div className="field field--plain">
            <label htmlFor="expiryAlertDays">التنبيه قبل انتهاء الصلاحية (أيام)</label>
            <input id="expiryAlertDays" type="number" min={1} max={365} value={form.expiryAlertDays} onChange={(event) => setForm({ ...form, expiryAlertDays: event.target.value })}/>
            <span className="muted" style={{ fontSize: 12 }}>
              الدفعات التي تنتهي خلال هذه المدة تُعدّ قريبة الانتهاء في تقرير المخزون.
            </span>
            {fieldErrors.expiryAlertDays && <span className="field__error">{fieldErrors.expiryAlertDays[0]}</span>}
          </div>
        </div>

        <div className="form-actions">
          <button type="submit" className="btn btn--primary" disabled={saving}>
            {saving ? 'جارٍ الحفظ…' : 'حفظ الإعدادات'}
          </button>
        </div>
      </form>

      <form className="card" onSubmit={createOwnerAccount}>
        <div className="card__header">
          <div>
            <h3 style={{ fontSize: 16 }}>حساب صاحب الصيدلية أونلاين</h3>
            <span className="muted" style={{ fontSize: 12 }}>
              حساب واحد لصاحب الصيدلية، بيتعمل مرة واحدة وقت التجهيز، وبيشوف بيه التقارير والعمليات والمخزون من الموبايل — عرض بس، من غير أي تعديل
            </span>
          </div>
        </div>
        {ownerNotice && <div className="alert alert--success" role="status">{ownerNotice}</div>}
        {ownerError && <div className="alert alert--error" role="alert">{ownerError}</div>}
        <div className="form-grid">
          <div className="field field--plain">
            <label htmlFor="owner-user">اسم المستخدم</label>
            <input id="owner-user" value={owner.userName} autoComplete="off" onChange={(event) => setOwner({ ...owner, userName: event.target.value })}/>
          </div>
          <div className="field field--plain">
            <label htmlFor="owner-password">كلمة المرور</label>
            <input id="owner-password" type="password" autoComplete="new-password" value={owner.password} onChange={(event) => setOwner({ ...owner, password: event.target.value })}/>
            <span className="muted" style={{ fontSize: 12 }}>10 حروف على الأقل. الحساب ده مش حساب موظف ومش بيتسجل من صفحة عامة.</span>
          </div>
        </div>
        <div className="form-actions">
          <button type="submit" className="btn btn--primary" disabled={ownerBusy}>
            {ownerBusy ? 'جارٍ الإنشاء…' : 'إنشاء أو تغيير حساب صاحب الصيدلية'}
          </button>
        </div>
      </form>
    </>);
}
