using Pharmacy.Application.Common.Messaging;

namespace Pharmacy.Application.Features.Dashboard.Queries.GetDashboard;

/// <summary>The whole home screen in one request.</summary>
public sealed record GetDashboardQuery : IQuery<DashboardDto>;
