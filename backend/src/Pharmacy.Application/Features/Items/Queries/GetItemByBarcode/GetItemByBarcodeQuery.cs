using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.DTOs.Items;

namespace Pharmacy.Application.Features.Items.Queries.GetItemByBarcode;

/// <summary>
/// One item by its barcode, matched exactly. The point of sale uses this when a scanner fires: a scan is
/// the whole barcode and nothing else, so a partial match would add the wrong item.
/// </summary>
public sealed record GetItemByBarcodeQuery(string Barcode) : IQuery<ItemSummaryDto>;
