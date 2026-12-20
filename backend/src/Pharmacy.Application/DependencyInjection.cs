using Microsoft.Extensions.DependencyInjection;
using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Models;
using Pharmacy.Application.Features.Auth.Commands.Login;
using Pharmacy.Application.Features.Inventory;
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
using Pharmacy.Application.Features.Purchases.Commands.CreatePurchase;
using Pharmacy.Application.Features.Purchases.Commands.UpdatePurchasePrices;
using Pharmacy.Application.Features.Purchases.Commands.PostPurchase;
using Pharmacy.Application.Features.Purchases.Commands.DeletePurchaseDraft;
using Pharmacy.Application.Features.Purchases.Queries.GetPurchase;
using Pharmacy.Application.Features.Purchases.Queries.GetPurchases;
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
        services.AddScoped<ICommandHandler<AddStockCommand, StockBatchDto>, AddStockCommandHandler>();
        services.AddScoped<ICommandHandler<ReconcileStockCommand, StockAdjustmentDto>, ReconcileStockCommandHandler>();
        services.AddScoped<IQueryHandler<GetStockAdjustmentsQuery, PagedResult<StockAdjustmentDto>>, GetStockAdjustmentsQueryHandler>();


        // Shifts

        // Sales
        services.AddScoped<ICommandHandler<CreateSaleCommand, SaleDto>, CreateSaleCommandHandler>();
        services.AddScoped<IQueryHandler<GetSalesQuery, PagedResult<SaleSummaryDto>>, GetSalesQueryHandler>();
        services.AddScoped<IQueryHandler<GetSaleQuery, SaleDto>, GetSaleQueryHandler>();
        services.AddScoped<IQueryHandler<GetSalePriceQuery, SalePriceDto>, GetSalePriceQueryHandler>();
        services.AddScoped<IQueryHandler<GetSalesSummaryQuery, SalesSummaryDto>, GetSalesSummaryQueryHandler>();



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







        // Reference data
        services.AddScoped<IQueryHandler<GetItemReferenceDataQuery, ItemReferenceDataDto>, GetItemReferenceDataQueryHandler>();

        return services;
    }
}
