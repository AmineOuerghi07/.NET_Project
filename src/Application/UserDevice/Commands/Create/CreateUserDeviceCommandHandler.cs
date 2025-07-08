using Application.Abstractions.Messaging;
using Domain.Common.Errors;
using Domain.Entities;
using Domain.Repositories;
using ErrorOr;

namespace Application.Device.Commands.Create
{
    public class CreateUserDeviceCommandHandler : ICommandHandler<CreateUserDeviceCommand, UserDevice>
    {
        private readonly IUnitOfWork _unitOfWork;
        public CreateUserDeviceCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ErrorOr<UserDevice>> Handle(CreateUserDeviceCommand request, CancellationToken cancellationToken)
        {
            Guid userId;
            try
            {
                userId = Guid.Parse(request.UserID);
            }
            catch (Exception ex)
            {
                return Errors.User.UserNotFound;
            }
            User? user = await _unitOfWork.Users.GetByIdAsync(userId, cancellationToken);

            if (user == null)
            {
                return Errors.User.UserNotFound;
            }

            // Checking if the token is already assigned so we return it





            UserDevice? device = await _unitOfWork.UserDevices.GetByTokenAsync(request.Token, cancellationToken);

            if (device is UserDevice)
            {
                if (device.UserID == userId)
                {
                    device.LastUpdatedAt = DateTime.UtcNow;
                    _unitOfWork.UserDevices.Update(device, cancellationToken);
                    await _unitOfWork.CompleteAsync();
                    return device;
                }
                else
                {
                    _unitOfWork.UserDevices.DeleteById(device!);
                }
            }

            // Adding the token if the token is not assigned to the user

            UserDevice userDevice = new UserDevice(
                Guid.NewGuid(),
                request.Token,
                userId,
                request.Platform,
                DateTime.UtcNow,
                DateTime.UtcNow
                );
            _unitOfWork.UserDevices.Add(userDevice);

            await _unitOfWork.CompleteAsync();


            return userDevice;
        }
    }
}
