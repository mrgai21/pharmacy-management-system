using Microsoft.Extensions.DependencyInjection;
using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Models;
using Pharmacy.Application.Features.Auth.Login;
using Pharmacy.Application.Features.Inventory;
using Pharmacy.Application.Features.Inventory.AddStock;
using Pharmacy.Application.Features.Inventory.GetStock;
using Pharmacy.Application.Features.Items;
using Pharmacy.Application.Features.Items.CreateItem;
using Pharmacy.Application.Features.Items.GetItem;
using Pharmacy.Application.Features.Items.GetItems;
using Pharmacy.Application.Features.Items.UpdateItem;
using Pharmacy.Application.Features.Prescriptions;
using Pharmacy.Application.Features.ReferenceData;
using Pharmacy.Application.Features.Sales;
using Pharmacy.Application.Features.Sales.CreateSale;
using Pharmacy.Application.Features.Sales.GetSale;
using Pharmacy.Application.Features.Sales.GetSalePrice;
using Pharmacy.Application.Features.Sales.GetSales;
using Pharmacy.Application.Features.Sales.GetSalesSummary;
using Pharmacy.Application.Features.Shifts;
using Pharmacy.Application.Features.Shifts.CloseShift;
using Pharmacy.Application.Features.Shifts.GetCurrentShift;
using Pharmacy.Application.Features.Shifts.OpenShift;

namespace Pharmacy.Application;

/// <summary>
/// Registers the application layer. Each vertical slice registers its handler here, which is the
/// only place a new module has to be wired in.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Authentication
        services.AddScoped<ICommandHandler<LoginCommand, LoginResponse>, LoginCommandHandler>();

        // Items
        services.AddScoped<IQueryHandler<GetItemsQuery, PagedResult<ItemSummaryDto>>, GetItemsQueryHandler>();
        services.AddScoped<IQueryHandler<GetItemQuery, ItemDetailDto>, GetItemQueryHandler>();
        services.AddScoped<ICommandHandler<CreateItemCommand, ItemDetailDto>, CreateItemCommandHandler>();
        services.AddScoped<ICommandHandler<UpdateItemCommand, ItemDetailDto>, UpdateItemCommandHandler>();

        // Inventory
        services.AddScoped<IQueryHandler<GetStockQuery, PagedResult<StockBatchDto>>, GetStockQueryHandler>();
        services.AddScoped<ICommandHandler<AddStockCommand, StockBatchDto>, AddStockCommandHandler>();

        // Prescriptions
        services.AddScoped<ICommandHandler<CreatePrescriptionCommand, PrescriptionDto>, CreatePrescriptionCommandHandler>();
        services.AddScoped<IQueryHandler<GetPrescriptionQuery, PrescriptionDto>, GetPrescriptionQueryHandler>();
        services.AddScoped<IQueryHandler<GetPrescriptionImageQuery, StoredFileContent>, GetPrescriptionImageQueryHandler>();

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

        // Reference data
        services.AddScoped<IQueryHandler<GetItemReferenceDataQuery, ItemReferenceDataDto>, GetItemReferenceDataQueryHandler>();

        return services;
    }
}
