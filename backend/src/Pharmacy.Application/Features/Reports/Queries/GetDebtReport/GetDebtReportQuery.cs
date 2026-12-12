using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.DTOs.Reports;

namespace Pharmacy.Application.Features.Reports.Queries.GetDebtReport;

/// <summary>Who owes the pharmacy money, how much in total, and who is over their agreed limit (FR-RPT-05).</summary>
public sealed record GetDebtReportQuery : IQuery<DebtReportDto>;
