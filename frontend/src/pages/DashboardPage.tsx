import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { api, ApiError } from '../api/client';
import type { Dashboard } from '../api/types';
import { useAuth } from '../auth/AuthContext';

export function DashboardPage() {
  const { user } = useAuth();
  const [data, setData] = useState<Dashboard | null>(null);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    let alive = true;

    api
      .dashboard()
      .then((result) => {
        if (alive) setData(result);
      })
      .catch((exception) => {
        if (alive) setError(exception instanceof ApiError ? exception.message : 'تعذر تحميل لوحة التحكم.');
      });

    return () => {
      alive = false;
    };
  }, []);

  const peak = Math.max(1, ...(data?.lastSevenDays.map((day) => day.total) ?? [1]));

  return (
    <>
      <div className="card__header" style={{ marginBottom: 0 }}>
        <div>
          <h2 className="page-title">أهلاً {user?.displayName?.split(' ')[0] ?? ''}</h2>
          <div className="page-subtitle">ملخص اليوم وآخر أسبوع في نظرة واحدة</div>
        </div>
        <div style={{ display: 'flex', gap: 8 }}>
          <Link to="/pos" className="btn btn--primary">
            بيع جديد
          </Link>
          <Link to="/customers/new" className="btn btn--ghost">
            تسجيل مريض
          </Link>
        </div>
      </div>

      {error && <div className="alert alert--error">{error}</div>}

      {!data ? (
        <div className="card">
          <div className="empty">جارٍ التحميل…</div>
        </div>
      ) : (
        <>
          <div className="kpi-grid">
            <div className="kpi">
              <span className="muted">مبيعات اليوم</span>
              <span className="kpi__value">{data.todayTotal.toFixed(2)} ج.م</span>
              <span className="muted" style={{ fontSize: 12 }}>
                {data.todaySalesCount} عملية بيع
              </span>
            </div>
            <div className="kpi">
              <span className="muted">مبيعات الشهر</span>
              <span className="kpi__value">{data.monthTotal.toFixed(2)} ج.م</span>
              <span className="muted" style={{ fontSize: 12 }}>
                {data.monthSalesCount} فاتورة — متوسط {data.monthAverage.toFixed(2)} ج.م
              </span>
            </div>
            <div className="kpi">
              <span className="muted">قيمة المخزون</span>
              <span className="kpi__value">{data.stockValue.toFixed(0)} ج.م</span>
              <span className="muted" style={{ fontSize: 12 }}>
                {data.itemsCount} صنف — {data.customersCount} مريض
              </span>
            </div>
          </div>

          <div className="kpi-grid">
            <Link to="/inventory?filter=low" className="kpi kpi--link">
              <span className="muted">أصناف تحت الحد الأدنى</span>
              <span className="kpi__value">{data.lowStockCount}</span>
              <span className="muted" style={{ fontSize: 12 }}>
                تحتاج إعادة طلب
              </span>
            </Link>
            <Link to="/inventory?filter=expiring" className="kpi kpi--link">
              <span className="muted">دفعات تنتهي خلال 90 يوم</span>
              <span className="kpi__value">{data.expiringSoonCount}</span>
              <span className="muted" style={{ fontSize: 12 }}>
                رتّب البيع عليها أولاً (FEFO)
              </span>
            </Link>
            <div className="kpi">
              <span className="muted">دفعات منتهية الصلاحية</span>
              <span className="kpi__value" style={{ color: data.expiredCount > 0 ? 'var(--danger)' : undefined }}>
                {data.expiredCount}
              </span>
              <span className="muted" style={{ fontSize: 12 }}>
                لا تُصرف للمرضى
              </span>
            </div>
          </div>

          <div className="split">
            <div className="card">
              <div className="card__header">
                <div>
                  <h3 style={{ fontSize: 16 }}>مبيعات آخر 7 أيام</h3>
                  <div className="muted" style={{ fontSize: 12 }}>
                    إجمالي {data.lastSevenDays.reduce((sum, day) => sum + day.total, 0).toFixed(2)} ج.م
                  </div>
                </div>
              </div>

              <div className="bars">
                {data.lastSevenDays.map((day) => (
                  <div key={day.date} className="bar">
                    <div className="bar__track">
                      <div
                        className="bar__fill"
                        style={{ height: `${Math.max(4, (day.total / peak) * 100)}%` }}
                        title={`${day.total.toFixed(2)} ج.م`}
                      />
                    </div>
                    <span className="bar__label">{day.dayLabel}</span>
                    <span className="bar__value">{day.total.toFixed(0)}</span>
                  </div>
                ))}
              </div>
            </div>

            <div className="card">
              <div className="card__header">
                <div>
                  <h3 style={{ fontSize: 16 }}>الوردية الحالية</h3>
                  <div className="muted" style={{ fontSize: 12 }}>
                    {data.openShift ? 'مفتوحة الآن' : 'لا توجد وردية مفتوحة'}
                  </div>
                </div>
              </div>

              {data.openShift ? (
                <div className="stack">
                  <div className="row">
                    <span className="muted">الكاشير</span>
                    <span>{data.openShift.openedByName}</span>
                  </div>
                  <div className="row">
                    <span className="muted">بدأت</span>
                    <span>{new Date(data.openShift.openedAt).toLocaleString('ar-EG')}</span>
                  </div>
                  <div className="row">
                    <span className="muted">عهدة البداية</span>
                    <span>{data.openShift.openingCash.toFixed(2)} ج.م</span>
                  </div>
                  <div className="row">
                    <span className="muted">مبيعات نقدية</span>
                    <span>{data.openShift.cashSales.toFixed(2)} ج.م</span>
                  </div>
                  <div className="row" style={{ fontWeight: 700 }}>
                    <span>المتوقع في الدرج</span>
                    <span>{(data.openShift.openingCash + data.openShift.cashSales).toFixed(2)} ج.م</span>
                  </div>
                </div>
              ) : (
                <div className="empty">
                  <strong>لم تُفتح وردية بعد</strong>
                  <span className="muted">افتح وردية من شريط الأعلى قبل أول عملية بيع.</span>
                </div>
              )}
            </div>
          </div>

          <div className="split">
            <div className="card">
              <div className="card__header">
                <div>
                  <h3 style={{ fontSize: 16 }}>الأصناف الأكثر بيعاً هذا الشهر</h3>
                </div>
              </div>
              {data.topItems.length === 0 ? (
                <div className="empty">لا توجد مبيعات هذا الشهر بعد.</div>
              ) : (
                <div className="table-wrap">
                  <table>
                    <thead>
                      <tr>
                        <th>الصنف</th>
                        <th>الكمية</th>
                        <th>القيمة</th>
                      </tr>
                    </thead>
                    <tbody>
                      {data.topItems.map((item) => (
                        <tr key={item.itemNameAr}>
                          <td>{item.itemNameAr}</td>
                          <td>{item.quantity}</td>
                          <td style={{ fontWeight: 600 }}>{item.total.toFixed(2)} ج.م</td>
                        </tr>
                      ))}
                    </tbody>
                  </table>
                </div>
              )}
            </div>

            <div className="card">
              <div className="card__header">
                <div>
                  <h3 style={{ fontSize: 16 }}>آخر الفواتير</h3>
                </div>
                <Link to="/sales" className="link-button">
                  السجل الكامل
                </Link>
              </div>
              <div className="table-wrap">
                <table>
                  <thead>
                    <tr>
                      <th>الفاتورة</th>
                      <th>العميل</th>
                      <th>الدفع</th>
                      <th>الإجمالي</th>
                    </tr>
                  </thead>
                  <tbody>
                    {data.recentSales.map((sale) => (
                      <tr key={sale.id}>
                        <td style={{ fontWeight: 600 }}>{sale.invoiceNo}</td>
                        <td>{sale.customerName ?? 'زائر'}</td>
                        <td>
                          <span className="badge badge--neutral">{sale.paymentTypeLabel}</span>
                        </td>
                        <td>{sale.total.toFixed(2)} ج.م</td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
            </div>
          </div>
        </>
      )}
    </>
  );
}
