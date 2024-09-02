using Application.Abstractions.Messaging;
using Domain.Enum;
namespace Application.Users.Commands.Login
{
    public sealed record LoginResponse(
        Guid id,
        string email,
        string username,
        UserStatus UserStatus,
        string Token,
        string RefreshToken
    ) : ICommand;

}
