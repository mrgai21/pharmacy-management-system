using System.Globalization;
using System.Text;
using System.Text.Json;
using PharmacyBridge.Contracts;
using PharmacyBridge.Models;

namespace PharmacyBridge.Owner;

/// <summary>
/// The owner's pages, rendered on the server so the view needs no build step and works on a phone
/// browser. Arabic, right to left, one column on a phone and more on a wide screen.
/// </summary>
public static class OwnerPages
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private static string Money(decimal value) =>
        value.ToString("N2", CultureInfo.InvariantCulture) + " ج.م";

    private static string Number(decimal value) => value.ToString("N0", CultureInfo.InvariantCulture);

    private static string Stamp(DateTime value) => value.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);

    private static string Html(string value) => System.Net.WebUtility.HtmlEncode(value);

    public static string Layout(string title, string body, bool signedIn)
    {
        var chrome = signedIn
            ? "<form method=\"post\" action=\"/owner/logout\"><button type=\"submit\">خروج</button></form>"
            : string.Empty;

        return Page
            .Replace("__TITLE__", Html(title))
            .Replace("__BODY__", body)
            .Replace("__AUTH__", chrome);
    }

    private const string Page = """
<!doctype html>
<html lang="ar" dir="rtl">
<head>
<meta charset="utf-8" />
<meta name="viewport" content="width=device-width, initial-scale=1" />
<meta name="robots" content="noindex, nofollow" />
<title>__TITLE__</title>
<style>
:root { --navy: #0b2545; --navy-2: #12335c; --page: #f4f6fa; --card: #fff; --text: #1b2a41; --muted: #6b7a90;
  --line: #e3e7ee; --green: #2f7a4d; --red: #c0392b; }
* { box-sizing: border-box; }
body { margin: 0; overflow-x: hidden; font-family: 'Cairo', 'Segoe UI', system-ui, sans-serif; background: var(--page); color: var(--text); }
header { background: var(--navy); color: #fff; padding: 18px 16px; display: flex; align-items: center; justify-content: space-between; gap: 12px; flex-wrap: wrap; }
header h1 { font-size: 17px; margin: 0; font-weight: 700; }
header .sub { font-size: 12px; opacity: .75; }
header form { margin: 0; }
header button { background: rgba(255,255,255,.12); color: #fff; border: 0; border-radius: 999px; padding: 9px 18px; font: inherit; font-size: 13px; cursor: pointer; }
main { max-width: 860px; margin: 0 auto; padding: 16px; display: grid; grid-template-columns: minmax(0, 1fr); gap: 14px; }
.card { background: var(--card); border: 1px solid var(--line); border-radius: 18px; padding: 16px; box-shadow: 0 8px 24px rgba(11,37,69,.05); min-width: 0; }
.card h2 { font-size: 15px; margin: 0 0 12px; color: var(--navy); }
.grid { display: grid; gap: 12px; grid-template-columns: repeat(2, minmax(0, 1fr)); }
.kpi { background: var(--card); border: 1px solid var(--line); border-radius: 16px; padding: 14px; }
.kpi span.label { display: block; color: var(--muted); font-size: 12px; margin-bottom: 6px; }
.kpi strong { font-size: 20px; color: var(--navy); font-weight: 800; display: block; }
.kpi small { color: var(--muted); font-size: 12px; }
.kpi--danger strong { color: var(--red); }
.kpi--ok strong { color: var(--green); }
table { width: 100%; border-collapse: collapse; font-size: 13px; }
th, td { text-align: right; padding: 9px 6px; border-bottom: 1px solid var(--line); }
th { color: var(--muted); font-weight: 600; font-size: 12px; }
td.num { font-weight: 700; white-space: nowrap; }
.scroll { overflow-x: auto; -webkit-overflow-scrolling: touch; max-width: 100%; }
.bars { display: grid; grid-auto-flow: column; gap: 6px; align-items: end; height: 120px; overflow-x: auto; }
.bar { display: grid; grid-template-rows: 1fr auto; justify-items: center; gap: 4px; min-width: 26px; }
.bar__fill { width: 100%; background: linear-gradient(180deg, #1b4a7a, #0b2545); border-radius: 6px 6px 0 0; min-height: 3px; align-self: end; }
.bar__label { font-size: 10px; color: var(--muted); white-space: nowrap; }
.empty { color: var(--muted); font-size: 13px; }
.history a { display: flex; justify-content: space-between; gap: 10px; padding: 10px 0; border-bottom: 1px solid var(--line); color: var(--text); text-decoration: none; font-size: 13px; }
.history a:last-child { border-bottom: 0; }
.muted { color: var(--muted); font-size: 12px; }
.login { max-width: 400px; margin: 10vh auto 0; }
.login .card { display: grid; gap: 14px; }
label { font-size: 13px; color: var(--muted); display: block; margin-bottom: 6px; }
input { width: 100%; padding: 12px 14px; border-radius: 999px; border: 1px solid var(--line); font: inherit; background: #fff; }
input:focus { outline: 2px solid var(--navy-2); outline-offset: 1px; }
button.primary { background: var(--navy); color: #fff; border: 0; border-radius: 999px; padding: 14px 18px; font: inherit; font-weight: 700; cursor: pointer; width: 100%; }
.alert { background: #fdecec; color: var(--red); border-radius: 12px; padding: 10px 14px; font-size: 13px; }
@media (min-width: 700px) { .grid { grid-template-columns: repeat(4, minmax(0, 1fr)); } main { padding: 24px; } }
</style>
</head>
<body>
<header>
  <div>
    <h1>صيدلية النور — التقارير المالية</h1>
    <div class="sub">نسخة أونلاين من أرقام الصيدلية</div>
  </div>
  __AUTH__
</header>
<main>
__BODY__
</main>
</body>
</html>
""";

    public static string LoginPage(string? error) => Layout(
        "دخول صاحب الصيدلية",
        $"""
<div class="login">
  <div class="card">
    <h2>دخول صاحب الصيدلية</h2>
    {(string.IsNullOrEmpty(error) ? "" : $"<div class=\"alert\">{Html(error)}</div>")}
    <form method="post" action="/owner/login">
      <div>
        <label for="userName">اسم المستخدم</label>
        <input id="userName" name="userName" autocomplete="username" required />
      </div>
      <div>
        <label for="password">كلمة المرور</label>
        <input id="password" name="password" type="password" autocomplete="current-password" required />
      </div>
      <button class="primary" type="submit">دخول</button>
    </form>
    <p class="muted">الصفحة دي لصاحب الصيدلية بس. مفيش تقرير بيظهر من غير تسجيل دخول.</p>
  </div>
</div>
""",
        signedIn: false);

    public static string DashboardPage(ReportSnapshot? latest, IReadOnlyList<ReportSnapshot> history)
    {
        if (latest is null)
        {
            return Layout(
                "التقارير المالية",
                """<div class="card"><div class="empty">لسه مفيش تقارير اترفعت. أول ما البرنامج يرفع نسخة هتظهر هنا.</div></div>""",
                signedIn: true);
        }

        var payload = JsonSerializer.Deserialize<ReportSnapshotRequest>(latest.PayloadJson, JsonOptions)
                      ?? new ReportSnapshotRequest();

        var builder = new StringBuilder();

        builder.AppendLine("<section class=\"grid\">");
        builder.AppendLine(Kpi("إجمالي المبيعات", Money(payload.SalesTotal), $"{Number(payload.SalesCount)} فاتورة", ""));
        builder.AppendLine(Kpi("صافي المبيعات", Money(payload.NetSalesTotal), $"مرتجعات {Money(payload.ReturnsTotal)}", ""));
        builder.AppendLine(Kpi("المشتريات", Money(payload.PurchasesTotal), $"{Number(payload.PurchaseCount)} فاتورة", ""));
        builder.AppendLine(Kpi(
            "مستحق للموردين",
            Money(payload.SupplierOwed),
            $"{Number(payload.SuppliersOwedCount)} مورد",
            payload.SupplierOwed > 0 ? "kpi--danger" : "kpi--ok"));
        builder.AppendLine("</section>");

        builder.AppendLine("<section class=\"grid\">");
        builder.AppendLine(Kpi("كاش", Money(payload.CashTotal), "من المبيعات", ""));
        builder.AppendLine(Kpi("فيزا", Money(payload.CardTotal), "من المبيعات", ""));
        builder.AppendLine(Kpi("آجل", Money(payload.CreditTotal), "على المرضى", ""));
        builder.AppendLine(Kpi("خصومات", Money(payload.DiscountTotal), "اتنازل عنها", ""));
        builder.AppendLine("</section>");

        builder.AppendLine("<section class=\"card\">");
        builder.AppendLine("<h2>الدرج والوردية</h2>");
        builder.AppendLine("<div class=\"scroll\"><table><thead><tr><th>البند</th><th>المبلغ</th></tr></thead><tbody>");
        builder.AppendLine(Row("المتوقع في الدرج", Money(payload.DrawerExpected)));
        builder.AppendLine(Row("المعدود", Money(payload.DrawerCounted)));
        builder.AppendLine(Row("الفرق", payload.DrawerDifference == 0 ? "مطابق" : Money(payload.DrawerDifference)));
        builder.AppendLine(Row("عدد الورديات", Number(payload.ShiftCount)));
        builder.AppendLine("</tbody></table></div>");
        builder.AppendLine("</section>");

        if (payload.Operations.Count > 0)
        {
            builder.AppendLine("<section class=\"card\">");
            builder.AppendLine("<h2>آخر العمليات</h2>");
            builder.AppendLine("<div class=\"scroll\"><table><thead><tr><th>التاريخ</th><th>النوع</th><th>البيان</th><th>المبلغ</th></tr></thead><tbody>");

            foreach (var operation in payload.Operations)
            {
                var badge = operation.Kind switch
                {
                    "sale" => "badge--sale",
                    "purchase" => "badge--buy",
                    "return" => "badge--back",
                    _ => "badge--shift"
                };

                var label = string.IsNullOrWhiteSpace(operation.KindLabel) ? operation.Kind : operation.KindLabel;

                builder.AppendLine($"<tr><td class=\"muted\">{Stamp(operation.At)}</td><td><span class=\"badge {badge}\">{Html(label)}</span></td><td>{Html(operation.Description)}</td><td class=\"num\">{Money(operation.Amount)}</td></tr>");
            }

            builder.AppendLine("</tbody></table></div>");
            builder.AppendLine("</section>");
        }

        if (payload.Stock.Count > 0)
        {
            builder.AppendLine("<section class=\"card\">");
            builder.AppendLine("<h2>الأدوية في المخزن</h2>");
            builder.AppendLine("<div class=\"scroll\"><table><thead><tr><th>الصنف</th><th>الكمية</th><th>أقرب صلاحية</th></tr></thead><tbody>");

            foreach (var line in payload.Stock)
            {
                var expiry = line.Expiry is null ? "—" : Stamp(line.Expiry.Value);
                var soon = line.Expiry is not null && line.Expiry.Value <= DateTime.UtcNow.AddDays(60);
                var marks = (line.Low ? "<span class=\"badge badge--low\">قريب يخلص</span>" : string.Empty) +
                            (soon ? " <span class=\"badge badge--soon\">قرب ينتهي</span>" : string.Empty);

                builder.AppendLine($"<tr><td>{Html(line.Name)} {marks}</td><td>{Number(line.Quantity)}</td><td class=\"muted\">{Html(expiry)}</td></tr>");
            }

            builder.AppendLine("</tbody></table></div>");
            builder.AppendLine("</section>");
        }

        if (payload.SalesByDay.Count > 0)
        {
            var peak = payload.SalesByDay.Max(point => point.Amount);
            builder.AppendLine("<section class=\"card\">");
            builder.AppendLine("<h2>المبيعات يوم بيوم</h2>");
            builder.AppendLine("<div class=\"bars\">");

            foreach (var point in payload.SalesByDay)
            {
                var height = peak <= 0 ? 3 : Math.Max(3, (int)Math.Round((double)(point.Amount / peak) * 100));
                builder.AppendLine($"<div class=\"bar\"><div class=\"bar__fill\" style=\"height:{height}%\" title=\"{Money(point.Amount)}\"></div><span class=\"bar__label\">{Html(point.Label)}</span></div>");
            }

            builder.AppendLine("</div>");
            builder.AppendLine("</section>");
        }

        if (payload.TopItems.Count > 0)
        {
            builder.AppendLine("<section class=\"card\">");
            builder.AppendLine("<h2>أعلى الأصناف</h2>");
            builder.AppendLine("<div class=\"scroll\"><table><thead><tr><th>الصنف</th><th>الكمية</th><th>القيمة</th></tr></thead><tbody>");

            foreach (var item in payload.TopItems.Take(10))
            {
                builder.AppendLine($"<tr><td>{Html(item.Label)}</td><td>{Number(item.Quantity)}</td><td class=\"num\">{Money(item.Amount)}</td></tr>");
            }

            builder.AppendLine("</tbody></table></div>");
            builder.AppendLine("</section>");
        }

        if (payload.TopSuppliers.Count > 0)
        {
            builder.AppendLine("<section class=\"card\">");
            builder.AppendLine("<h2>المشتريات من الموردين</h2>");
            builder.AppendLine("<div class=\"scroll\"><table><thead><tr><th>المورد</th><th>الإجمالي</th></tr></thead><tbody>");

            foreach (var supplier in payload.TopSuppliers.Take(10))
            {
                builder.AppendLine($"<tr><td>{Html(supplier.Label)}</td><td class=\"num\">{Money(supplier.Amount)}</td></tr>");
            }

            builder.AppendLine("</tbody></table></div>");
            builder.AppendLine("</section>");
        }

        builder.AppendLine("<section class=\"card\">");
        builder.AppendLine($"<h2>النسخة المعروضة</h2><p class=\"muted\">الفترة {Stamp(payload.PeriodFrom)} إلى {Stamp(payload.PeriodTo)} — اتبنت {Stamp(payload.GeneratedAtUtc)} UTC، ووصلت {Stamp(latest.ReceivedAtUtc)} UTC.</p>");

        if (history.Count > 1)
        {
            builder.AppendLine("<h2 style=\"margin-top:16px\">نسخ قبل كده</h2><div class=\"history\">");

            foreach (var snapshot in history.Where(row => row.Id != latest.Id).Take(10))
            {
                builder.AppendLine($"<a href=\"/owner?snapshot={snapshot.PublicId}\"><span>{Stamp(snapshot.GeneratedAtUtc)} UTC</span><span class=\"muted\">مبيعات {Money(snapshot.SalesTotal)}</span></a>");
            }

            builder.AppendLine("</div>");
        }

        builder.AppendLine("</section>");

        return Layout("التقارير المالية", builder.ToString(), signedIn: true);
    }

    private static string Kpi(string label, string value, string hint, string modifier) => $"""
<div class="kpi {modifier}">
  <span class="label">{label}</span>
  <strong>{value}</strong>
  <small>{hint}</small>
</div>
""";

    private static string Row(string label, string value) =>
        $"<tr><td>{Html(label)}</td><td class=\"num\">{Html(value)}</td></tr>";
}
