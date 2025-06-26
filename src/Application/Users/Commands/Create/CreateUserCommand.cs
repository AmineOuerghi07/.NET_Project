using Application.Abstractions.Messaging;
using Domain.Entities;


namespace Application.Users.Commands.Create
{
    public sealed record CreateUserCommand(
        string Username,
        string Email,
        string Password
        ) : ICommand<User>;
}
