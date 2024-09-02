using Application.Abstractions.Messaging;
using ErrorOr;
using MediatR;

namespace Application.Users.Commands.Login
{
    public sealed record LoginCommand(string Email , string Password):IRequest<ErrorOr<LoginResponse>>;

}
