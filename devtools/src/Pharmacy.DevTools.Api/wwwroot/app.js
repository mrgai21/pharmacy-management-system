const keyInput = document.getElementById('key');
const connectButton = document.getElementById('connect');
const statusText = document.getElementById('status');
const statusGrid = document.getElementById('statusGrid');
const fileInput = document.getElementById('file');
const previewButton = document.getElementById('preview');
const importButton = document.getElementById('import');
const message = document.getElementById('message');
const previewCard = document.getElementById('previewCard');
const previewVerdict = document.getElementById('previewVerdict');
const countsGrid = document.getElementById('counts');
const problemsBox = document.getElementById('problems');
const rowsBox = document.getElementById('rows');

const statusLabels = {
  database: 'قاعدة البيانات',
  diseases: 'الأمراض',
  monographs: 'بطاقات الأعشاب',
  herbItems: 'أصناف الأعشاب',
  branches: 'الفروع',
  schemaVersion: 'إصدار الملف المدعوم'
};

const countLabels = {
  diseases: 'أمراض في الملف',
  newDiseases: 'أمراض جديدة',
  herbs: 'أعشاب في الملف',
  newHerbs: 'أعشاب جديدة',
  uses: 'استخدامات',
  items: 'أصناف مطلوبة',
  newItems: 'أصناف جديدة'
};

let selectedFile = null;
let previewOk = false;

keyInput.value = sessionStorage.getItem('devToolsKey') ?? '';

function key() {
  return keyInput.value.trim();
}

function show(text, kind) {
  message.textContent = text;
  message.className = `message message--${kind}`;
  message.hidden = false;
}

function hide() {
  message.hidden = true;
}

function renderGrid(container, labels, data) {
  container.innerHTML = Object.entries(labels)
    .filter(([field]) => data[field] !== undefined)
    .map(([field, label]) => {
      const value = data[field];
      const kind = typeof value === 'number' ? 'stat__value' : 'stat__value stat__value--text';
      return `<div class="stat"><div class="stat__label">${label}</div><div class="${kind}">${value}</div></div>`;
    })
    .join('');
}

async function loadStatus() {
  statusText.textContent = 'جارٍ الاتصال…';
  const response = await fetch('/api/status', { headers: { 'X-Dev-Tools-Key': key() } });

  if (!response.ok) {
    statusText.textContent = 'تعذر الاتصال: تحقق من مفتاح الأداة.';
    statusGrid.innerHTML = '';
    return false;
  }

  const data = await response.json();
  statusText.textContent = 'متصل';
  renderGrid(statusGrid, statusLabels, data);
  return true;
}

connectButton.addEventListener('click', async () => {
  sessionStorage.setItem('devToolsKey', key());
  hide();
  const ok = await loadStatus();

  if (!ok) {
    show('مفتاح الأداة غير صحيح.', 'error');
  }
});

fileInput.addEventListener('change', () => {
  selectedFile = fileInput.files?.[0] ?? null;
  previewOk = false;
  previewCard.hidden = true;
  importButton.disabled = true;
  previewButton.disabled = !selectedFile;
  hide();
});

previewButton.addEventListener('click', async () => {
  if (!selectedFile) return;

  previewButton.disabled = true;
  hide();

  const body = new FormData();
  body.append('file', selectedFile);

  try {
    const response = await fetch('/api/preview', { method: 'POST', headers: { 'X-Dev-Tools-Key': key() }, body });

    if (response.status === 401) {
      show('مفتاح الأداة غير صحيح.', 'error');
      return;
    }

    const preview = await response.json();

    if (!response.ok) {
      show(preview.error ?? 'تعذر قراءة الملف.', 'error');
      return;
    }

    renderPreview(preview);
  } catch (error) {
    show(`تعذر قراءة الملف: ${error.message}`, 'error');
  } finally {
    previewButton.disabled = false;
  }
});

function renderPreview(preview) {
  previewCard.hidden = false;
  renderGrid(countsGrid, countLabels, preview);

  const problems = preview.problems ?? [];
  problemsBox.innerHTML = problems
    .map((problem) => `<div class="problem">سطر <code>${problem.line}</code> — <code>${problem.path}</code>: ${problem.message}</div>`)
    .join('');

  rowsBox.innerHTML = `
    <table>
      <thead>
        <tr><th>سطر</th><th>العشب</th><th>الاسم العلمي</th><th>الحالة</th><th>الاستخدامات</th><th>الصنف</th></tr>
      </thead>
      <tbody>
        ${(preview.rows ?? [])
          .map(
            (row) => `<tr>
              <td>${row.line}</td>
              <td>${row.nameAr}</td>
              <td class="muted">${row.scientificName}</td>
              <td>${row.exists ? '<span class="badge badge--exists">موجود — سيُحدَّث</span>' : '<span class="badge badge--new">جديد</span>'}</td>
              <td>${row.uses}</td>
              <td>${row.createsItem ? '<span class="badge badge--new">سيُنشأ</span>' : '<span class="muted">—</span>'}</td>
            </tr>`
          )
          .join('')}
      </tbody>
    </table>`;

  previewOk = preview.canImport === true;
  importButton.disabled = !previewOk;
  previewVerdict.textContent = previewOk
    ? 'الملف صالح للتحميل.'
    : `${problems.length} مشكلة يجب إصلاحها قبل التحميل.`;
}

importButton.addEventListener('click', async () => {
  if (!selectedFile || !previewOk) return;

  importButton.disabled = true;
  hide();

  const body = new FormData();
  body.append('file', selectedFile);

  try {
    const response = await fetch('/api/import', { method: 'POST', headers: { 'X-Dev-Tools-Key': key() }, body });
    const payload = await response.json();

    if (!response.ok) {
      show('لم يتم التحميل: الملف يحتوي على مشاكل.', 'error');
      renderPreview(payload);
      return;
    }

    const result = payload.result;
    const notes = (result.notes ?? []).map((note) => `<div class="muted">${note}</div>`).join('');

    show(
      `تم التحميل: ${result.diseasesWritten} مرض، ${result.herbsWritten} بطاقة عشب، ${result.usesWritten} استخدام، ${result.itemsWritten} صنف.`,
      'ok'
    );
    previewOk = false;
    importButton.disabled = true;
    rowsBox.innerHTML += notes;
    await loadStatus();
  } catch (error) {
    show(`تعذر التحميل: ${error.message}`, 'error');
  }
});

if (key()) {
  void loadStatus();
}
