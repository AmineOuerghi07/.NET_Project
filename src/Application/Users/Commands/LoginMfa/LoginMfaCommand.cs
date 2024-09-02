using Application.Abstractions.Messaging;
using Application.Users.Commands.Login;

namespace Application.Users.Commands.LoginMfa
{
    public sealed record LoginMfaCommand(Guid Id, string GoogleSecret, string Token, string RefreshToken) : ICommand<LoginResponse>;
}
