namespace Pharmacy.Application.Auditing;

/// <summary>
/// The Arabic sentence the activity log shows for each command. Kept next to the commands rather than
/// inside them so a handler stays about its job; a test fails when a command has no entry here.
/// </summary>
public static class AuditLabels
{
    private static readonly Dictionary<string, (string Summary, string Entity)> Map = new()
    {
        ["LoginCommand"] = ("تسجيل دخول", "User"),
        ["CreateItemCommand"] = ("إضافة صنف جديد", "Item"),
        ["UpdateItemCommand"] = ("تعديل صنف", "Item"),
        ["AddStockCommand"] = ("إضافة دفعة إلى المخزون", "InventoryStock"),
        ["CreatePurchaseCommand"] = ("تسجيل فاتورة مشتريات", "PurchaseInvoice"),
        ["UpdatePurchasePricesCommand"] = ("تعديل أسعار البيع من فاتورة مشتريات", "PurchaseInvoice"),
        ["PostPurchaseCommand"] = ("ترحيل مسودة فاتورة مشتريات إلى المخزون", "PurchaseInvoice"),
        ["DeletePurchaseDraftCommand"] = ("حذف مسودة فاتورة مشتريات", "PurchaseInvoice"),
        ["RecordSupplierPaymentCommand"] = ("تسجيل دفعة لمورد", "SupplierPayment"),
        ["ShareFinancialReportCommand"] = ("رفع نسخة من التقارير المالية أونلاين", "Report"),
        ["SetOwnerAccountCommand"] = ("إنشاء حساب صاحب الصيدلية أونلاين", "Report"),
        ["CreateMedicationPlanCommand"] = ("إضافة خطة دواء لمريض", "MedicationPlan"),
        ["CreateTradeInCommand"] = ("استبدال أدوية مع عميل", "TradeIn"),
        ["SendMedicationPlanRemindersCommand"] = ("إرسال تذكيرات دواء إلى الواتساب", "MedicationPlan"),
        ["CreateSaleCommand"] = ("إتمام عملية بيع", "SalesInvoice"),
        ["OpenShiftCommand"] = ("فتح وردية", "Shift"),
        ["CloseShiftCommand"] = ("إغلاق وردية", "Shift"),
        ["HandoverShiftCommand"] = ("تسليم الدرج لموظف آخر", "Shift"),
        ["CreatePrescriptionCommand"] = ("تسجيل روشتة", "Prescription"),
        ["RegisterCustomerCommand"] = ("تسجيل مريض", "Customer"),
        ["UpdateCustomerCommand"] = ("تعديل بيانات مريض", "Customer"),
        ["SetCustomerChronicDiseasesCommand"] = ("تعديل الأمراض المزمنة لمريض", "Customer"),
        ["CreateSalesReturnCommand"] = ("تسجيل مرتجع بيع", "SalesReturn"),
        ["CreateGeneralReturnCommand"] = ("تسجيل مرتجع بدون فاتورة", "GeneralReturn"),
        ["RecordCustomerPaymentCommand"] = ("تحصيل دفعة من حساب عميل", "CustomerCreditEntry"),
        ["AdjustCustomerAccountCommand"] = ("تسوية حساب عميل", "CustomerCreditEntry"),
        ["SaveSupplierCommand"] = ("حفظ بيانات مورد", "Supplier"),
        ["MarkInventoryAlertReadCommand"] = ("قراءة تنبيه مخزون", "InventoryAlert"),
        ["ReconcileStockCommand"] = ("تسوية كمية دفعة بعد الجرد", "StockAdjustment"),
        ["UpdateSettingsCommand"] = ("تعديل إعدادات الصيدلية", "Setting"),
        ["CreateUserCommand"] = ("إضافة مستخدم جديد", "User"),
        ["UpdateUserCommand"] = ("تعديل بيانات مستخدم وصلاحياته", "User"),
        ["ResetUserPasswordCommand"] = ("تغيير كلمة مرور مستخدم", "User")
    };

    public static bool TryGet(string action, out string summary, out string entity)
    {
        if (Map.TryGetValue(action, out var entry))
        {
            summary = entry.Summary;
            entity = entry.Entity;
            return true;
        }

        summary = action;
        entity = action.Replace("Command", string.Empty, StringComparison.Ordinal);
        return false;
    }

    public static IReadOnlyCollection<string> KnownActions => Map.Keys;
}
