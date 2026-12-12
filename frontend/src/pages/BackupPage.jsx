import { useEffect, useState } from 'react';
import { api, ApiError } from '../api/client';
export function BackupPage() {
    const [status, setStatus] = useState(null);
    const [fileName, setFileName] = useState(null);
    const [payload, setPayload] = useState(null);
    const [summary, setSummary] = useState(null);
    const [error, setError] = useState(null);
    const [busy, setBusy] = useState(false);
    useEffect(() => {
        void api
            .backupStatus()
            .then(setStatus)
            .catch(() => setStatus(null));
    }, []);
    async function download() {
        setBusy(true);
        setError(null);
        try {
            setFileName(await api.backupDownload());
        }
        catch (exception) {
            setError(exception instanceof ApiError ? exception.message : 'تعذر إنشاء النسخة الاحتياطية.');
        }
        finally {
            setBusy(false);
        }
    }
    async function pickFile(event) {
        const file = event.target.files?.[0];
        if (!file)
            return;
        setError(null);
        setSummary(null);
        try {
            setPayload(JSON.parse(await file.text()));
            setFileName(file.name);
        }
        catch {
            setPayload(null);
            setError('الملف ليس نسخة احتياطية صالحة (JSON).');
        }
    }
    async function restore() {
        if (!payload)
            return;
        setBusy(true);
        setError(null);
        try {
            setSummary(await api.restoreBackup(payload, !status?.hasData));
        }
        catch (exception) {
            setError(exception instanceof ApiError ? exception.message : 'تعذرت الاستعادة.');
        }
        finally {
            setBusy(false);
        }
    }
    return (<>
      <div className="card__header" style={{ marginBottom: 0 }}>
        <div>
          <h2 className="page-title">النسخ الاحتياطي</h2>
          <div className="page-subtitle">
            نسخة كاملة من بيانات الصيدلية في ملف واحد، والاستعادة منها على قاعدة بيانات فارغة
          </div>
        </div>
      </div>

      {error && <div className="alert alert--error">{error}</div>}

      <div className="split">
        <div className="card">
          <div className="card__header">
            <div>
              <h3 style={{ fontSize: 16 }}>تنزيل نسخة</h3>
              <div className="muted" style={{ fontSize: 12 }}>
                تشمل الأصناف والمخزون والمبيعات والمرتجعات والمرضى والورديات وسجل النشاط
              </div>
            </div>
          </div>

          <div className="alert alert--warning">
            الملف يحتوي على حسابات الموظفين (كلمات المرور مشفّرة) — احفظه في مكان آمن ولا تشاركه.
          </div>

          <div className="form-actions">
            <button type="button" className="btn btn--primary" onClick={() => void download()} disabled={busy}>
              {busy ? 'جارٍ التجهيز…' : 'تنزيل النسخة الاحتياطية'}
            </button>
            {fileName && !payload && <span className="muted">تم تنزيل {fileName}</span>}
          </div>
        </div>

        <div className="card">
          <div className="card__header">
            <div>
              <h3 style={{ fontSize: 16 }}>استعادة من ملف</h3>
              <div className="muted" style={{ fontSize: 12 }}>
                تعمل على قاعدة بيانات فارغة فقط — لا تدمج مع بيانات موجودة
              </div>
            </div>
          </div>

          <div className="field field--plain">
            <label htmlFor="backupFile">ملف النسخة الاحتياطية</label>
            <input id="backupFile" type="file" accept="application/json,.json" onChange={(event) => void pickFile(event)}/>
          </div>

          {payload !== null && (<div className="alert alert--success" style={{ marginTop: 12 }}>
              الملف مقروء وجاهز للاستعادة.
            </div>)}

          <div className="form-actions">
            <button type="button" className="btn btn--primary" onClick={() => void restore()} disabled={busy || !payload}>
              {busy ? 'جارٍ الاستعادة…' : 'استعادة البيانات'}
            </button>
          </div>

          {summary && (<div className="alert alert--success" style={{ marginTop: 12 }}>
              تمت الاستعادة: {summary.written.items ?? 0} صنف، {summary.written.salesInvoices ?? 0} فاتورة بيع،{' '}
              {summary.written.customers ?? 0} مريض، {summary.written.users ?? 0} مستخدم.
            </div>)}
        </div>
      </div>
    </>);
}
