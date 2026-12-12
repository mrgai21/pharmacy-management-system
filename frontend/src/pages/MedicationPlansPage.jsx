import { useCallback, useEffect, useMemo, useState } from 'react';
import { api, ApiError } from '../api/client';
function timeInput(value) {
    return value ? value.slice(0, 5) : '08:00';
}
export function MedicationPlansPage() {
    const [plans, setPlans] = useState([]);
    const [customers, setCustomers] = useState([]);
    const [items, setItems] = useState([]);
    const [doseUnits, setDoseUnits] = useState([]);
    const [error, setError] = useState(null);
    const [loading, setLoading] = useState(true);
    const [formOpen, setFormOpen] = useState(false);
    const [saving, setSaving] = useState(false);
    const [sendingId, setSendingId] = useState(null);
    const [results, setResults] = useState({});
    const [form, setForm] = useState({
        customerId: '',
        itemId: '',
        startDate: new Date().toISOString().slice(0, 10),
        endDate: new Date(Date.now() + 6 * 86400000).toISOString().slice(0, 10),
        firstDoseTime: '08:00',
        dosesPerDay: 2,
        doseAmount: 1,
        doseUnit: '',
        notes: ''
    });
    const load = useCallback(async () => {
        setLoading(true);
        setError(null);
        try {
            setPlans(await api.medicationPlans());
        }
        catch (exception) {
            setError(exception instanceof ApiError ? exception.message : 'تعذر تحميل خطط الدواء.');
        }
        finally {
            setLoading(false);
        }
    }, []);
    useEffect(() => {
        void load();
    }, [load]);
    useEffect(() => {
        api.referenceData()
            .then((reference) => {
            setDoseUnits(reference.doseUnits ?? []);
            setForm((current) => ({ ...current, doseUnit: current.doseUnit || (reference.doseUnits?.[0]?.code ?? '') }));
        })
            .catch(() => setDoseUnits([]));
        api.customers({ page: 1, pageSize: 100 })
            .then((result) => setCustomers(result.items ?? []))
            .catch(() => setCustomers([]));
        api.items({ page: 1, pageSize: 100 })
            .then((result) => setItems(result.items ?? []))
            .catch(() => setItems([]));
    }, []);
    const patientOptions = useMemo(() => customers.filter((customer) => Boolean(customer.phone)), [customers]);
    async function save() {
        setSaving(true);
        setError(null);
        try {
            await api.createMedicationPlan({
                customerId: Number(form.customerId),
                itemId: Number(form.itemId),
                startDate: form.startDate,
                endDate: form.endDate,
                firstDoseTime: `${form.firstDoseTime}:00`,
                dosesPerDay: Number(form.dosesPerDay),
                intervalHours: null,
                doseAmount: Number(form.doseAmount),
                doseUnit: form.doseUnit,
                notes: form.notes
            });
            setFormOpen(false);
            await load();
        }
        catch (exception) {
            setError(exception instanceof ApiError ? exception.message : 'تعذر حفظ الخطة.');
        }
        finally {
            setSaving(false);
        }
    }
    async function sendReminders(plan) {
        setSendingId(plan.id);
        setError(null);
        try {
            const result = await api.sendPlanReminders(plan.id);
            setResults((current) => ({ ...current, [plan.id]: result }));
        }
        catch (exception) {
            setError(exception instanceof ApiError ? exception.message : 'تعذر إرسال التذكيرات.');
        }
        finally {
            setSendingId(null);
        }
    }
    return (<>
      <div className="card__header" style={{ marginBottom: 0 }}>
        <div>
          <h2 className="page-title">خطط الدواء</h2>
          <div className="page-subtitle">جدول دواء المريض، وإرسال مواعيد الجرعات إلى خدمة الواتساب</div>
        </div>
        <button type="button" className="btn btn--primary" onClick={() => setFormOpen(true)}>
          + خطة جديدة
        </button>
      </div>

      {error && <div className="alert alert--error">{error}</div>}

      {formOpen && (<div className="card">
          <div className="card__header">
            <h3 style={{ fontSize: 16 }}>خطة دواء جديدة</h3>
            <button type="button" className="btn btn--ghost" onClick={() => setFormOpen(false)}>
              إلغاء
            </button>
          </div>

          <div className="form-grid">
            <div className="field">
              <label htmlFor="planCustomer">المريض</label>
              <select id="planCustomer" value={form.customerId} onChange={(event) => setForm({ ...form, customerId: event.target.value })}>
                <option value="">اختر المريض</option>
                {patientOptions.map((customer) => (<option key={customer.id} value={customer.id}>
                    {customer.fullName} — {customer.phone}
                  </option>))}
              </select>
            </div>
            <div className="field">
              <label htmlFor="planItem">الدواء</label>
              <select id="planItem" value={form.itemId} onChange={(event) => setForm({ ...form, itemId: event.target.value })}>
                <option value="">اختر الصنف</option>
                {items.map((item) => (<option key={item.id} value={item.id}>
                    {item.nameAr}
                  </option>))}
              </select>
            </div>
            <div className="field">
              <label htmlFor="planStart">من تاريخ</label>
              <input id="planStart" type="date" value={form.startDate} onChange={(event) => setForm({ ...form, startDate: event.target.value })}/>
            </div>
            <div className="field">
              <label htmlFor="planEnd">إلى تاريخ</label>
              <input id="planEnd" type="date" value={form.endDate} onChange={(event) => setForm({ ...form, endDate: event.target.value })}/>
            </div>
            <div className="field">
              <label htmlFor="planFirst">أول جرعة</label>
              <input id="planFirst" type="time" value={form.firstDoseTime} onChange={(event) => setForm({ ...form, firstDoseTime: event.target.value })}/>
            </div>
            <div className="field">
              <label htmlFor="planDoses">عدد الجرعات في اليوم</label>
              <input id="planDoses" type="number" min="1" max="12" value={form.dosesPerDay} onChange={(event) => setForm({ ...form, dosesPerDay: event.target.value })}/>
            </div>
            <div className="field">
              <label htmlFor="planAmount">كمية الجرعة</label>
              <input id="planAmount" type="number" min="0.25" step="0.25" value={form.doseAmount} onChange={(event) => setForm({ ...form, doseAmount: event.target.value })}/>
            </div>
            <div className="field">
              <label htmlFor="planUnit">الوحدة</label>
              <select id="planUnit" value={form.doseUnit} onChange={(event) => setForm({ ...form, doseUnit: event.target.value })}>
                {doseUnits.map((unit) => (<option key={unit.code} value={unit.code}>
                    {unit.label}
                  </option>))}
              </select>
            </div>
            <div className="field">
              <label htmlFor="planNotes">ملاحظات</label>
              <input id="planNotes" value={form.notes} onChange={(event) => setForm({ ...form, notes: event.target.value })} placeholder="بعد الأكل"/>
            </div>
          </div>

          <div className="form-actions">
            <button type="button" className="btn btn--primary" onClick={() => void save()} disabled={saving || !form.customerId || !form.itemId}>
              {saving ? 'جارٍ الحفظ…' : 'حفظ الخطة'}
            </button>
            <span className="muted" style={{ fontSize: 12 }}>
              المريض بلا رقم هاتف لا يظهر هنا، لأن التذكير يحتاج رقماً.
            </span>
          </div>
        </div>)}

      <div className="card">
        {loading ? (<div className="spinner">جارٍ التحميل…</div>) : plans.length === 0 ? (<div className="empty">لا توجد خطط دواء بعد.</div>) : (<div className="table-wrap">
            <table>
              <thead>
                <tr>
                  <th>المريض</th>
                  <th>الدواء</th>
                  <th>الجرعة</th>
                  <th>التكرار</th>
                  <th>الفترة</th>
                  <th>عدد التذكيرات</th>
                  <th>الواتساب</th>
                </tr>
              </thead>
              <tbody>
                {plans.map((plan) => (<tr key={plan.id}>
                    <td>
                      <div style={{ fontWeight: 600 }}>{plan.customerName}</div>
                      <div className="muted" style={{ fontSize: 12 }}>{plan.customerPhone}</div>
                    </td>
                    <td>{plan.itemName}</td>
                    <td>{plan.doseLabel}</td>
                    <td>
                      {plan.dosesPerDay > 0 ? `${plan.dosesPerDay} في اليوم من ${timeInput(plan.firstDoseTime)}` : `كل ${plan.intervalHours} ساعة`}
                    </td>
                    <td className="muted">
                      {new Date(plan.startDate).toLocaleDateString('ar-EG')} — {new Date(plan.endDate).toLocaleDateString('ar-EG')}
                    </td>
                    <td>{plan.reminderCount}</td>
                    <td>
                      <button type="button" className="btn btn--ghost" onClick={() => void sendReminders(plan)} disabled={sendingId === plan.id}>
                        {sendingId === plan.id ? 'جارٍ الإرسال…' : 'إرسال التذكيرات'}
                      </button>
                      {results[plan.id] && (<div className="muted" style={{ fontSize: 12, marginTop: 4 }}>
                          أُرسل {results[plan.id].sent} من {results[plan.id].planned}
                          {results[plan.id].failed > 0 ? ` — فشل ${results[plan.id].failed}` : ''}
                        </div>)}
                    </td>
                  </tr>))}
              </tbody>
            </table>
          </div>)}
      </div>
    </>);
}
