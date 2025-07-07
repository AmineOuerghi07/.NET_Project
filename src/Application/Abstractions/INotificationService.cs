using Domain.Entities;
using ErrorOr;

namespace Application.Abstractions
{
    public interface INotificationService
    {
        Task<ErrorOr<bool>> SendNotificationToUserAsync(Guid userId, string title, string body);
        Task<ErrorOr<UserDevice>> RegisterDeviceAsync(Guid userId, string fcmToken, string platform);
        Task UnregisterDeviceAsync(string fcmToken);
        Task<ErrorOr<bool>> ValidateTokenAsync(string fcmToken);
    }
}
