using Application.Abstractions.Messaging;
using Domain.Entities;
using Domain.Enum;


namespace Application.Users.Commands.Create
{
    public sealed record CreateUserCommand(
        string  Username,
        string Email,
        string Password,
        bool MultiFactorAuthentifiacation,
        UserStatus Status
        ):ICommand<User>;
}
