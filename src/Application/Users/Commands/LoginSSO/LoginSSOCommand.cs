



using Application.Abstractions.Messaging;
using Application.Users.Commands.Login;

namespace Application.Users.Commands.LoginSSO
{
    public sealed record LoginSSOCommand(string email, string password) : ICommand<LoginResponse>;
}
