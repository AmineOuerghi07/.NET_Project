
using Application.Abstractions.Messaging;
using Application.Users.Commands.Login;

namespace Application.Users.Commands.RefreshToken
{
    public sealed record RefreshTokenCommand(string Token , string RefreshToken):ICommand<LoginResponse>;
}
