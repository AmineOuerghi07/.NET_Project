

using Application.Abstractions.Messaging;
using Application.Users.Commands.Login;

namespace Application.Users.Commands.RefreshTokenSSO
{
    public sealed record RefreshTokenSSOCommand(string Email, string RefreshToken) : ICommand<LoginResponse>;
}
