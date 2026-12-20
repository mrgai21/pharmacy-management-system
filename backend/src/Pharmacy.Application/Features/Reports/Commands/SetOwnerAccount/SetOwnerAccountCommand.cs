using Pharmacy.Application.Common.Messaging;

namespace Pharmacy.Application.Features.Reports.Commands.SetOwnerAccount;

/// <summary>Creates or changes the owner's own login on the online service. Run during setup.</summary>
public sealed record SetOwnerAccountCommand(string? UserName, string? Password) : ICommand<OwnerAccountDto>;

public sealed record OwnerAccountDto(bool Saved, string? Message);
