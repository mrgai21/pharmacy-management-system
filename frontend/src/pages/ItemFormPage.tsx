import { useEffect, useState } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import { api, ApiError } from '../api/client';
import type { ItemInput, ReferenceData } from '../api/types';

const emptyInput: ItemInput = {
  nameAr: '',
  nameEn: '',
  barcode: '',
  category: 'MedicinesSolidForms',
  subCategory: 'Tablets',
  usageMethod: 'Oral',
  origin: 'Local',
  maxUnit: 'Box',
  midUnit: 'Strip',
  minUnit: 'Tablet',
  maxToMidAmount: 10,
  midToMinAmount: 10,
  isSellingSuspended: false,
  isPurchasingSuspended: false,
  requiresPrescription: false,
  minStockLevel: 10,
  companyId: null,
  activeIngredientIds: []
};

export function ItemFormPage() {
  const { id } = useParams();
  const navigate = useNavigate();
  const editing = Boolean(id);

  const [input, setInput] = useState<ItemInput>(emptyInput);
  const [reference, setReference] = useState<ReferenceData | null>(null);
  const [errors, setErrors] = useState<Record<string, string[]>>({});
  const [message, setMessage] = useState<string | null>(null);
  const [saving, setSaving] = useState(false);

  useEffect(() => {
    api.referenceData().then(setReference).catch(() => setReference(null));
  }, []);

  useEffect(() => {
    if (!id) return;

    api
      .item(Number(id))
      .then((item) =>
        setInput({
          nameAr: item.nameAr,
          nameEn: item.nameEn ?? '',
          barcode: item.barcode ?? '',
          category: item.category,
          subCategory: item.subCategory,
          usageMethod: item.usageMethod,
          origin: item.origin,
          maxUnit: item.maxUnit,
          midUnit: item.midUnit,
          minUnit: item.minUnit,
          maxToMidAmount: item.maxToMidAmount,
          midToMinAmount: item.midToMinAmount,
          isSellingSuspended: item.isSellingSuspended,
          isPurchasingSuspended: item.isPurchasingSuspended,
          requiresPrescription: item.requiresPrescription,
          minStockLevel: item.minStockLevel,
          companyId: item.companyId,
          activeIngredientIds: item.activeIngredients.map((ingredient) => ingredient.id)
        })
      )
      .catch((exception) => setMessage(exception instanceof ApiError ? exception.message : 'تعذر تحميل الصنف.'));
  }, [id]);

  function update<K extends keyof ItemInput>(key: K, value: ItemInput[K]) {
    setInput((current) => ({ ...current, [key]: value }));
  }

  async function onSubmit(event: React.FormEvent) {
    event.preventDefault();
    setSaving(true);
    setErrors({});
    setMessage(null);

    const payload: ItemInput = {
      ...input,
      nameEn: input.nameEn?.trim() ? input.nameEn : null,
      barcode: input.barcode?.trim() ? input.barcode : null
    };

    try {
      if (editing) {
        await api.updateItem(Number(id), payload);
        navigate('/items');
      } else {
        const created = await api.createItem(payload);
        navigate(`/items/${created.id}/stock`);
      }
    } catch (exception) {
      if (exception instanceof ApiError) {
        setErrors(exception.fieldErrors);
        setMessage(exception.message);
      } else {
        setMessage('تعذر حفظ الصنف.');
      }
    } finally {
      setSaving(false);
    }
  }

  const options = (list: { code: string; label: string }[] | undefined) =>
    (list ?? []).map((option) => (
      <option key={option.code} value={option.code}>
        {option.label}
      </option>
    ));

  const fieldError = (key: string) => errors[key]?.[0];

  return (
    <>
      <div className="card__header" style={{ marginBottom: 0 }}>
        <div>
          <h2 className="page-title">{editing ? 'تعديل صنف' : 'صنف جديد'}</h2>
          <div className="page-subtitle">الكود يُولَّد تلقائياً بواسطة النظام ولا يمكن تعديله</div>
        </div>
      </div>

      {message && (
        <div className="alert alert--error" role="alert">
          {message}
        </div>
      )}

      <form className="card" onSubmit={onSubmit}>
        <div className="form-grid">
          <div className="field field--plain">
            <label htmlFor="nameAr">الاسم العربي *</label>
            <input id="nameAr" value={input.nameAr} onChange={(event) => update('nameAr', event.target.value)} />
            {fieldError('nameAr') && <span className="muted">{fieldError('nameAr')}</span>}
          </div>
          <div className="field field--plain">
            <label htmlFor="nameEn">الاسم الإنجليزي</label>
            <input id="nameEn" value={input.nameEn ?? ''} onChange={(event) => update('nameEn', event.target.value)} />
          </div>
          <div className="field field--plain">
            <label htmlFor="barcode">الباركود</label>
            <input id="barcode" value={input.barcode ?? ''} onChange={(event) => update('barcode', event.target.value)} />
            {fieldError('barcode') && <span className="muted">{fieldError('barcode')}</span>}
          </div>
          <div className="field field--plain">
            <label htmlFor="category">التصنيف</label>
            <select id="category" value={input.category} onChange={(event) => update('category', event.target.value)}>
              {options(reference?.categories)}
            </select>
          </div>
          <div className="field field--plain">
            <label htmlFor="subCategory">التصنيف الفرعي</label>
            <select
              id="subCategory"
              value={input.subCategory}
              onChange={(event) => update('subCategory', event.target.value)}
            >
              {options(reference?.subCategories)}
            </select>
          </div>
          <div className="field field--plain">
            <label htmlFor="usageMethod">طريقة الاستخدام</label>
            <select
              id="usageMethod"
              value={input.usageMethod}
              onChange={(event) => update('usageMethod', event.target.value)}
            >
              {options(reference?.usageMethods)}
            </select>
          </div>
          <div className="field field--plain">
            <label htmlFor="origin">المصدر</label>
            <select id="origin" value={input.origin} onChange={(event) => update('origin', event.target.value)}>
              {options(reference?.origins)}
            </select>
          </div>
        </div>

        <h3 style={{ margin: '22px 0 12px', fontSize: 15 }}>وحدات التعبئة</h3>
        <div className="form-grid form-grid--three">
          <div className="field field--plain">
            <label htmlFor="maxUnit">الوحدة الكبرى</label>
            <select id="maxUnit" value={input.maxUnit} onChange={(event) => update('maxUnit', event.target.value)}>
              {options(reference?.units)}
            </select>
          </div>
          <div className="field field--plain">
            <label htmlFor="maxToMidAmount">عدد المتوسطة في الكبرى</label>
            <input
              id="maxToMidAmount"
              type="number"
              min={1}
              value={input.maxToMidAmount}
              onChange={(event) => update('maxToMidAmount', Number(event.target.value))}
            />
            {fieldError('maxToMidAmount') && <span className="muted">{fieldError('maxToMidAmount')}</span>}
          </div>
          <div className="field field--plain">
            <label htmlFor="midUnit">الوحدة المتوسطة</label>
            <select id="midUnit" value={input.midUnit} onChange={(event) => update('midUnit', event.target.value)}>
              {options(reference?.units)}
            </select>
          </div>
          <div className="field field--plain">
            <label htmlFor="midToMinAmount">عدد الصغرى في المتوسطة</label>
            <input
              id="midToMinAmount"
              type="number"
              min={1}
              value={input.midToMinAmount}
              onChange={(event) => update('midToMinAmount', Number(event.target.value))}
            />
            {fieldError('midToMinAmount') && <span className="muted">{fieldError('midToMinAmount')}</span>}
          </div>
          <div className="field field--plain">
            <label htmlFor="minUnit">الوحدة الصغرى (وحدة المخزون)</label>
            <select id="minUnit" value={input.minUnit} onChange={(event) => update('minUnit', event.target.value)}>
              {options(reference?.units)}
            </select>
          </div>
        </div>

        <h3 style={{ margin: '22px 0 12px', fontSize: 15 }}>حد التنبيه</h3>
        <div className="form-grid">
          <div className="field field--plain">
            <label htmlFor="minStockLevel">الحد الأدنى للمخزون (تنبيه النقص)</label>
            <input
              id="minStockLevel"
              type="number"
              min={0}
              value={input.minStockLevel}
              onChange={(event) => update('minStockLevel', Number(event.target.value))}
            />
            {fieldError('minStockLevel') && <span className="muted">{fieldError('minStockLevel')}</span>}
          </div>
        </div>

        <h3 style={{ margin: '22px 0 12px', fontSize: 15 }}>القيود</h3>
        <div style={{ display: 'grid', gap: 12 }}>
          <label style={{ display: 'flex', gap: 10, alignItems: 'center' }}>
            <input
              type="checkbox"
              checked={input.requiresPrescription}
              onChange={(event) => update('requiresPrescription', event.target.checked)}
            />
            صنف يُصرف بروشتة فقط (لا يمكن بيعه بدون روشتة)
          </label>
          <label style={{ display: 'flex', gap: 10, alignItems: 'center' }}>
            <input
              type="checkbox"
              checked={input.isSellingSuspended}
              onChange={(event) => update('isSellingSuspended', event.target.checked)}
            />
            إيقاف البيع
          </label>
          <label style={{ display: 'flex', gap: 10, alignItems: 'center' }}>
            <input
              type="checkbox"
              checked={input.isPurchasingSuspended}
              onChange={(event) => update('isPurchasingSuspended', event.target.checked)}
            />
            إيقاف الشراء
          </label>
        </div>

        <div className="form-actions">
          <button className="btn btn--primary" type="submit" disabled={saving}>
            {saving ? 'جارٍ الحفظ…' : editing ? 'حفظ التعديلات' : 'إضافة الصنف'}
          </button>
          <button className="btn btn--ghost" type="button" onClick={() => navigate('/items')}>
            إلغاء
          </button>
        </div>
      </form>
    </>
  );
}
