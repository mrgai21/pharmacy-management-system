using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.DTOs.Settings;

namespace Pharmacy.Application.Features.Settings.Queries.GetSettings;

/// <summary>The pharmacy's own details and the two windows that decide how the system behaves.</summary>
public sealed record GetSettingsQuery : IQuery<SettingsDto>;
