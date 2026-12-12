using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.DTOs.Reports;

namespace Pharmacy.Application.Features.Reports.Queries.GetPurchasesReport;

/// <summary>What the pharmacy bought between two dates, broken down by day, supplier and item (FR-RPT-03).</summary>
public sealed record GetPurchasesReportQuery(DateTime? From, DateTime? To) : IQuery<PurchasesReportDto>;
