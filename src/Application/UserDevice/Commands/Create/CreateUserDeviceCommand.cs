using Application.Abstractions.Messaging;
using Domain.Entities;

namespace Application.Device.Commands.Create
{
    public sealed record CreateUserDeviceCommand(
        string Token,
        string UserID,
        string Platform
        ) : ICommand<UserDevice>;

}
