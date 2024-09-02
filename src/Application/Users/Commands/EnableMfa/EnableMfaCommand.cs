
using Application.Abstractions.Messaging;

namespace Application.Users.Commands.EnableMfa
{
    public sealed record EnableMfaCommand(Guid Id ) : ICommand<string>;

}
