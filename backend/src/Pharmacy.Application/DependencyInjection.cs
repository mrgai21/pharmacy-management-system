using Microsoft.Extensions.DependencyInjection;
using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.DTOs.Reports;
using Pharmacy.Application.DTOs.Settings;
using Pharmacy.Application.Features.Settings.Commands.UpdateSettings;
using Pharmacy.Application.Features.Settings.Queries.GetSettings;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Models;
using Pharmacy.Application.Features.Auth.Commands.Login;
using Pharmacy.Application.Features.Inventory;
using Pharmacy.Application.Features.Inventory.Alerts;
using Pharmacy.Application.Features.Inventory.Commands.AddStock;
using Pharmacy.Application.Features.Inventory.Commands.ReconcileStock;
using Pharmacy.Application.Features.Inventory.Queries.GetStockAdjustments;
using Pharmacy.Application.Features.Inventory.Queries.GetStock;
using Pharmacy.Application.Features.Items;
using Pharmacy.Application.Features.Items.Commands.CreateItem;
using Pharmacy.Application.Features.Items.Queries.GetItem;
using Pharmacy.Application.Features.Items.Queries.GetItemBarcode;
using Pharmacy.Application.Features.Items.Queries.GetItemByBarcode;
using Pharmacy.Application.Features.Items.Queries.GetItems;
using Pharmacy.Application.Features.Items.Commands.UpdateItem;
using Pharmacy.Application.Features.Dashboard.Queries.GetDashboard;
using Pharmacy.Application.Features.Purchases.Commands.CreatePurchase;
using Pharmacy.Application.Features.Purchases.Commands.UpdatePurchasePrices;
using Pharmacy.Application.Features.Purchases.Commands.PostPurchase;
using Pharmacy.Application.Features.Purchases.Commands.DeletePurchaseDraft;
using Pharmacy.Application.Features.Purchases.Queries.GetPurchase;
using Pharmacy.Application.Features.Purchases.Queries.GetPurchases;
using Pharmacy.Application.Features.Reports.Queries.GetPurchasesReport;
using Pharmacy.Application.Features.Reports.Queries.GetSalesReport;
using Pharmacy.Application.Features.Reports.Queries.GetStockReport;
using Pharmacy.Application.Features.Returns.Commands.CreateGeneralReturn;
using Pharmacy.Application.Features.Shifts.Commands.HandoverShift;
using Pharmacy.Application.Features.Shifts.Queries.GetShifts;
using Pharmacy.Application.Features.Shifts.Queries.GetShiftTotals;
using Pharmacy.Application.Features.Shifts.Queries.GetShiftReceivers;
using Pharmacy.Application.Features.Returns.Commands.CreateSalesReturn;
using Pharmacy.Application.Features.Returns.Queries.GetGeneralReturn;
using Pharmacy.Application.Features.Returns.Queries.GetGeneralReturns;
using Pharmacy.Application.Features.Returns.Queries.GetSalesReturn;
using Pharmacy.Application.Features.Returns.Queries.GetSalesReturns;
using Pharmacy.Application.Features.Suppliers.Queries.GetSuppliers;
using Pharmacy.Application.Features.Suppliers.Queries.FindSuppliers;
using Pharmacy.Application.Features.Suppliers.Commands.RecordSupplierPayment;
using Pharmacy.Application.Features.Suppliers.Commands.SaveSupplier;
using Pharmacy.Application.Features.Suppliers.Queries.GetSupplierBalances;
using Pharmacy.Application.Features.Suppliers.Queries.GetSupplierPayments;
using Pharmacy.Application.Features.Users.Queries.GetUsers;
using Pharmacy.Application.Features.Users.Queries.GetUserFormOptions;
using Pharmacy.Application.Features.Users.Commands.CreateUser;
using Pharmacy.Application.Features.Users.Commands.UpdateUser;
using Pharmacy.Application.Features.Users.Commands.ResetUserPassword;
using Pharmacy.Application.DTOs.Users;
using Pharmacy.Application.Features.ReferenceData.Queries.GetItemReferenceData;
using Pharmacy.Application.Features.Sales;
using Pharmacy.Application.Features.Sales.Commands.CreateSale;
using Pharmacy.Application.Features.Sales.Queries.GetSale;
using Pharmacy.Application.Features.Sales.Queries.GetSalePrice;
using Pharmacy.Application.Features.Sales.Queries.GetSales;
using Pharmacy.Application.Features.Sales.Queries.GetSalesSummary;
using Pharmacy.Application.Features.Shifts;
using Pharmacy.Application.Features.Shifts.Commands.CloseShift;
using Pharmacy.Application.Features.Shifts.Queries.GetCurrentShift;
using Pharmacy.Application.Features.Shifts.Commands.OpenShift;

namespace Pharmacy.Application;

/// <summary>
/// Registers the application layer. Each vertical slice registers its handler here, which is the
/// only place a new module has to be wired in.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // The concrete sender resolves handlers; controllers and handlers talk to ISender only.
        services.AddScoped<Sender>();
        services.AddScoped<ISender>(provider => provider.GetRequiredService<Sender>());

        // Authentication
        services.AddScoped<ICommandHandler<LoginCommand, LoginResponse>, LoginCommandHandler>();

        // Items
        services.AddScoped<IQueryHandler<GetItemsQuery, PagedResult<ItemSummaryDto>>, GetItemsQueryHandler>();
        services.AddScoped<IQueryHandler<GetItemByBarcodeQuery, ItemSummaryDto>, GetItemByBarcodeQueryHandler>();
        services.AddScoped<IQueryHandler<GetItemQuery, ItemDetailDto>, GetItemQueryHandler>();
        services.AddScoped<IQueryHandler<GetItemBarcodeQuery, ItemBarcodeDto>, GetItemBarcodeQueryHandler>();
        services.AddScoped<ICommandHandler<CreateItemCommand, ItemDetailDto>, CreateItemCommandHandler>();
        services.AddScoped<ICommandHandler<UpdateItemCommand, ItemDetailDto>, UpdateItemCommandHandler>();

        // Inventory
        services.AddScoped<IQueryHandler<GetStockQuery, PagedResult<StockBatchDto>>, GetStockQueryHandler>();
        services.AddScoped<IQueryHandler<GetInventoryAlertsQuery, PagedResult<InventoryAlertDto>>, GetInventoryAlertsQueryHandler>();
        services.AddScoped<IQueryHandler<GetReorderSuggestionsQuery, IReadOnlyList<ReorderSuggestionDto>>, GetReorderSuggestionsQueryHandler>();
        services.AddScoped<ICommandHandler<MarkInventoryAlertReadCommand, InventoryAlertReadResult>, MarkInventoryAlertReadCommandHandler>();
        services.AddScoped<ICommandHandler<AddStockCommand, StockBatchDto>, AddStockCommandHandler>();
        services.AddScoped<ICommandHandler<ReconcileStockCommand, StockAdjustmentDto>, ReconcileStockCommandHandler>();
        services.AddScoped<IQueryHandler<GetStockAdjustmentsQuery, PagedResult<StockAdjustmentDto>>, GetStockAdjustmentsQueryHandler>();


        // Shifts
        services.AddScoped<ICommandHandler<OpenShiftCommand, ShiftDto>, OpenShiftCommandHandler>();
        services.AddScoped<ICommandHandler<CloseShiftCommand, ShiftSummaryDto>, CloseShiftCommandHandler>();
        services.AddScoped<IQueryHandler<GetCurrentShiftQuery, ShiftDto?>, GetCurrentShiftQueryHandler>();

        // Sales
        services.AddScoped<ICommandHandler<CreateSaleCommand, SaleDto>, CreateSaleCommandHandler>();
        services.AddScoped<IQueryHandler<GetSalesQuery, PagedResult<SaleSummaryDto>>, GetSalesQueryHandler>();
        services.AddScoped<IQueryHandler<GetSaleQuery, SaleDto>, GetSaleQueryHandler>();
        services.AddScoped<IQueryHandler<GetSalePriceQuery, SalePriceDto>, GetSalePriceQueryHandler>();
        services.AddScoped<IQueryHandler<GetSalesSummaryQuery, SalesSummaryDto>, GetSalesSummaryQueryHandler>();



        services.AddScoped<IQueryHandler<GetDashboardQuery, DashboardDto>, GetDashboardQueryHandler>();
        services.AddScoped<IQueryHandler<GetPurchasesQuery, PagedResult<PurchaseSummaryDto>>, GetPurchasesQueryHandler>();
        services.AddScoped<IQueryHandler<GetPurchaseQuery, PurchaseDto>, GetPurchaseQueryHandler>();
        services.AddScoped<ICommandHandler<CreatePurchaseCommand, PurchaseDto>, CreatePurchaseCommandHandler>();
        services.AddScoped<ICommandHandler<UpdatePurchasePricesCommand, PurchaseDto>, UpdatePurchasePricesCommandHandler>();
        services.AddScoped<ICommandHandler<PostPurchaseCommand, PurchaseDto>, PostPurchaseCommandHandler>();
        services.AddScoped<ICommandHandler<DeletePurchaseDraftCommand, bool>, DeletePurchaseDraftCommandHandler>();
        services.AddScoped<IQueryHandler<FindSuppliersQuery, PagedResult<SupplierDto>>, FindSuppliersQueryHandler>();
        services.AddScoped<ICommandHandler<SaveSupplierCommand, SupplierDto>, SaveSupplierCommandHandler>();
        services.AddScoped<IQueryHandler<GetSuppliersQuery, IReadOnlyList<SupplierDto>>, GetSuppliersQueryHandler>();
        services.AddScoped<IQueryHandler<GetSupplierBalancesQuery, IReadOnlyList<SupplierBalanceDto>>, GetSupplierBalancesQueryHandler>();
        services.AddScoped<IQueryHandler<GetSupplierPaymentsQuery, IReadOnlyList<SupplierPaymentDto>>, GetSupplierPaymentsQueryHandler>();
        services.AddScoped<ICommandHandler<RecordSupplierPaymentCommand, SupplierBalanceDto>, RecordSupplierPaymentCommandHandler>();
        services.AddScoped<IQueryHandler<GetUsersQuery, IReadOnlyList<UserListItemDto>>, GetUsersQueryHandler>();
        services.AddScoped<IQueryHandler<GetUserFormOptionsQuery, UserFormOptionsDto>, GetUserFormOptionsQueryHandler>();
        services.AddScoped<ICommandHandler<CreateUserCommand, UserListItemDto>, CreateUserCommandHandler>();
        services.AddScoped<ICommandHandler<UpdateUserCommand, UserListItemDto>, UpdateUserCommandHandler>();
        services.AddScoped<ICommandHandler<ResetUserPasswordCommand, bool>, ResetUserPasswordCommandHandler>();



        services.AddScoped<IQueryHandler<GetSalesReportQuery, SalesReportDto>, GetSalesReportQueryHandler>();
        services.AddScoped<IQueryHandler<GetPurchasesReportQuery, PurchasesReportDto>, GetPurchasesReportQueryHandler>();
        services.AddScoped<IQueryHandler<GetStockReportQuery, StockReportDto>, GetStockReportQueryHandler>();

        // System configuration (FR-CFG)
        services.AddScoped<IQueryHandler<GetSettingsQuery, SettingsDto>, GetSettingsQueryHandler>();
        services.AddScoped<ICommandHandler<UpdateSettingsCommand, SettingsDto>, UpdateSettingsCommandHandler>();

        services.AddScoped<ICommandHandler<HandoverShiftCommand, ShiftHandoverDto>, HandoverShiftCommandHandler>();
        services.AddScoped<IQueryHandler<GetShiftsQuery, PagedResult<ShiftListItemDto>>, GetShiftsQueryHandler>();
        services.AddScoped<IQueryHandler<GetShiftReceiversQuery, IReadOnlyList<ShiftReceiverDto>>, GetShiftReceiversQueryHandler>();
        services.AddScoped<IQueryHandler<GetShiftTotalsQuery, ShiftTotalsDto>, GetShiftTotalsQueryHandler>();

        services.AddScoped<ICommandHandler<CreateSalesReturnCommand, SalesReturnDto>, CreateSalesReturnCommandHandler>();
        services.AddScoped<ICommandHandler<CreateGeneralReturnCommand, GeneralReturnDto>, CreateGeneralReturnCommandHandler>();
        services.AddScoped<IQueryHandler<GetSalesReturnsQuery, PagedResult<SalesReturnSummaryDto>>, GetSalesReturnsQueryHandler>();
        services.AddScoped<IQueryHandler<GetSalesReturnQuery, SalesReturnDto>, GetSalesReturnQueryHandler>();
        services.AddScoped<IQueryHandler<GetGeneralReturnsQuery, PagedResult<GeneralReturnSummaryDto>>, GetGeneralReturnsQueryHandler>();
        services.AddScoped<IQueryHandler<GetGeneralReturnQuery, GeneralReturnDto>, GetGeneralReturnQueryHandler>();

        // Reference data
        services.AddScoped<IQueryHandler<GetItemReferenceDataQuery, ItemReferenceDataDto>, GetItemReferenceDataQueryHandler>();

        return services;
    }
}
