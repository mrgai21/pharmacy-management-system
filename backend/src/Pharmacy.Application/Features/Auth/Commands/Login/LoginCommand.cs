using Pharmacy.Application.Common.Messaging;

namespace Pharmacy.Application.Features.Auth.Commands.Login;

public sealed record LoginCommand(string UserName, string Password) : ICommand<LoginResponse>;
