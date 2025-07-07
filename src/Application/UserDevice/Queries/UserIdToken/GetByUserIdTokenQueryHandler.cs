using Application.Abstractions;
using Application.Abstractions.Messaging;
using Domain.Common.Errors;
using Domain.Entities;
using Domain.Repositories;
using ErrorOr;

namespace Application.Device.Queries.UserIdToken
{
    public class GetByUserIdTokenQueryHandler : IQueryHandler<GetByUserIdTokenQuery, UserDevice>
    {
        private readonly IUnitOfWork _unitOfWork;

        private readonly INotificationService _notificationService;
        public GetByUserIdTokenQueryHandler(IUnitOfWork unitOfWork, INotificationService notifacationService)
        {
            _unitOfWork = unitOfWork;
            _notificationService = notifacationService;
        }
        public async Task<ErrorOr<UserDevice>> Handle(GetByUserIdTokenQuery request, CancellationToken cancellationToken)
        {
            UserDevice? userDevice = await _unitOfWork.UserDevices.GetByTokenAsync(request.Token, cancellationToken);
            if (userDevice == null)
            {
                return Errors.UserDevice.UserDeviceInvalidToken;
            }

            ErrorOr<bool> response = await _notificationService.ValidateTokenAsync(request.Token);

            if (response.IsError)
            {
                return Errors.UserDevice.UserDeviceInvalidToken;
            }

            return userDevice;
        }
    }
}
