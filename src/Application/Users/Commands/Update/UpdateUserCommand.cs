
using Application.Abstractions.Messaging;
using Domain.Entities;
using Domain.Enum;

namespace Application.Users.Commands.Update
{
    public sealed record UpdateUserCommand(
        Guid UserId,
        string Username,
        string Email,
        string Password,
        bool MultiFactorAuthentifiacation
        ) :ICommand<User>;
}
