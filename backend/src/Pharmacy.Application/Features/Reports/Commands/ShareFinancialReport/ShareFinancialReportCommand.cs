using Pharmacy.Application.Common.Messaging;

namespace Pharmacy.Application.Features.Reports.Commands.ShareFinancialReport;

/// <summary>Puts a fresh copy of the financial reports online for the pharmacy owner.</summary>
public sealed record ShareFinancialReportCommand(int? Days) : ICommand<FinancialShareDto>;

public sealed record FinancialShareDto(bool Shared, string? OwnerUrl, string? Message, DateTime GeneratedAtUtc);
