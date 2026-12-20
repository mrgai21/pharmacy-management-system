using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Pharmacy.Application.Common.Abstractions;

namespace Pharmacy.Infrastructure.Reminders;

/// <summary>
/// Posts the financial copy to the same service that carries the WhatsApp reminders. A failure is
/// returned as a message rather than thrown, so the reports screen can say what went wrong.
/// </summary>
public sealed class WhatsAppBridgeReportSharer : IFinancialReportSharer
{
    private const string KeyHeader = "X-Api-Key";

    private readonly HttpClient _http;
    private readonly WhatsAppBridgeSettings _settings;
    private readonly ILogger<WhatsAppBridgeReportSharer> _logger;

    public WhatsAppBridgeReportSharer(
        HttpClient http,
        IOptions<WhatsAppBridgeSettings> settings,
        ILogger<WhatsAppBridgeReportSharer> logger)
    {
        _http = http;
        _settings = settings.Value;
        _logger = logger;
    }

    public async Task<FinancialShareResult> ShareAsync(FinancialSnapshot snapshot, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(_settings.ApiKey))
        {
            return new FinancialShareResult(false, null, "مفتاح الربط بالخدمة الأونلاين غير مضبوط في الإعدادات.");
        }

        var body = new
        {
            branchName = snapshot.BranchName,
            generatedAtUtc = snapshot.GeneratedAtUtc,
            periodFrom = snapshot.PeriodFrom,
            periodTo = snapshot.PeriodTo,
            salesTotal = snapshot.SalesTotal,
            salesCount = snapshot.SalesCount,
            returnsTotal = snapshot.ReturnsTotal,
            netSalesTotal = snapshot.NetSalesTotal,
            cashTotal = snapshot.CashTotal,
            cardTotal = snapshot.CardTotal,
            creditTotal = snapshot.CreditTotal,
            discountTotal = snapshot.DiscountTotal,
            purchasesTotal = snapshot.PurchasesTotal,
            purchaseCount = snapshot.PurchaseCount,
            supplierOwed = snapshot.SupplierOwed,
            suppliersOwedCount = snapshot.SuppliersOwedCount,
            drawerExpected = snapshot.DrawerExpected,
            drawerCounted = snapshot.DrawerCounted,
            drawerDifference = snapshot.DrawerDifference,
            shiftCount = snapshot.ShiftCount,
            salesByDay = snapshot.SalesByDay.Select(point => new { label = point.Label, amount = point.Amount, quantity = point.Quantity }),
            topItems = snapshot.TopItems.Select(point => new { label = point.Label, amount = point.Amount, quantity = point.Quantity }),
            topSuppliers = snapshot.TopSuppliers.Select(point => new { label = point.Label, amount = point.Amount, quantity = point.Quantity }),
            operations = snapshot.Operations.Select(row => new
            {
                kind = row.Kind,
                kindLabel = row.KindLabel,
                reference = row.Reference,
                at = row.At,
                description = row.Description,
                amount = row.Amount,
                status = row.Status
            }),
            stock = snapshot.Stock.Select(row => new
            {
                code = row.Code,
                name = row.Name,
                quantity = row.Quantity,
                expiry = row.Expiry,
                low = row.Low
            })
        };

        using var request = new HttpRequestMessage(HttpMethod.Post, "/api/reports/snapshots")
        {
            Content = JsonContent.Create(body)
        };

        request.Headers.Add(KeyHeader, _settings.ApiKey);

        try
        {
            using var response = await _http.SendAsync(request, cancellationToken);

            if (response.IsSuccessStatusCode)
            {
                return new FinancialShareResult(true, OwnerUrl(), "التقارير اترفعت أونلاين.");
            }

            var text = await response.Content.ReadAsStringAsync(cancellationToken);

            _logger.LogWarning(
                "The bridge refused the financial copy: {Status} {Body}",
                (int)response.StatusCode,
                text);

            return new FinancialShareResult(
                false,
                null,
                (int)response.StatusCode == 401
                    ? "مفتاح الربط غير صحيح، فرفضت الخدمة التقارير."
                    : $"الخدمة رفضت التقارير ({(int)response.StatusCode}).");
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
        {
            _logger.LogWarning(exception, "The bridge did not answer the financial upload.");
            return new FinancialShareResult(false, null, "خدمة التقارير الأونلاين لا تستجيب.");
        }
    }

    public async Task<OwnerAccountResult> SetOwnerAccountAsync(
        string userName,
        string password,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(_settings.ApiKey))
        {
            return new OwnerAccountResult(false, "مفتاح الربط بالخدمة الأونلاين غير مضبوط في الإعدادات.");
        }

        using var request = new HttpRequestMessage(HttpMethod.Post, "/api/owner/password")
        {
            Content = JsonContent.Create(new { userName, password })
        };

        request.Headers.Add(KeyHeader, _settings.ApiKey);

        try
        {
            using var response = await _http.SendAsync(request, cancellationToken);

            if (response.IsSuccessStatusCode)
            {
                return new OwnerAccountResult(true, "تم إنشاء حساب صاحب الصيدلية. يقدر يدخل بيه من الموبايل على صفحة التقارير.");
            }

            var text = await response.Content.ReadAsStringAsync(cancellationToken);

            _logger.LogWarning(
                "The bridge refused the owner account: {Status} {Body}",
                (int)response.StatusCode,
                text);

            return new OwnerAccountResult(
                false,
                (int)response.StatusCode == 401
                    ? "مفتاح الربط غير صحيح، فرفضت الخدمة إنشاء الحساب."
                    : $"الخدمة رفضت إنشاء الحساب ({(int)response.StatusCode}).");
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
        {
            _logger.LogWarning(exception, "The bridge did not answer the owner account request.");
            return new OwnerAccountResult(false, "خدمة التقارير الأونلاين لا تستجيب.");
        }
    }

    private string OwnerUrl() => _settings.BaseUrl.TrimEnd('/') + "/owner";
}
