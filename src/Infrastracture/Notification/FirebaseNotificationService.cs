using Application.Abstractions;
using Domain.Common.Errors;
using Domain.Repositories;
using ErrorOr;
using FirebaseAdmin.Messaging;

namespace Infrastracture.Notification
{
    public class FirebaseNotificationService : INotificationService
    {
        private readonly IUnitOfWork _unitOfWork;
        public FirebaseNotificationService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        //public async Task<ErrorOr<UserDevice>> RegisterDeviceAsync(Guid userId, string fcmToken, string platform)
        //{
        //    User? user = await _unitOfWork.Users.GetByIdAsync(userId);
        //    if (user == null)
        //    {
        //        return Errors.User.UserNotFound;
        //    }
        //    UserDevice? userDevice = await _unitOfWork.UserDevices.GetByTokenAsync(fcmToken);
        //    if (userDevice != null)
        //    {
        //        return userDevice;
        //    }

        //    userDevice = new UserDevice(
        //    Guid.NewGuid(),
        //       fcmToken,
        //       userId,
        //       platform,
        //       DateTime.UtcNow,
        //       DateTime.UtcNow
        //       );
        //    _unitOfWork.UserDevices.Add(userDevice);

        //    await _unitOfWork.CompleteAsync();

        //    return userDevice;
        //}

        public async Task<ErrorOr<bool>> SendNotificationToUserAsync(Guid userId, string title, string body)
        {
            List<Domain.Entities.UserDevice>? userDevices = await _unitOfWork.UserDevices.GetByUserId(userId);
            List<string> tokens = userDevices.Select(d => d.FCMToken).ToList();

            if (!tokens.Any())
            {
                return Errors.UserDevice.UserDeviceNoTokensFound;
            }

            MulticastMessage message = new MulticastMessage()
            {
                Notification = new FirebaseAdmin.Messaging.Notification { Title = title, Body = body },
                Tokens = tokens
            };

            BatchResponse response = await FirebaseMessaging.DefaultInstance.SendEachForMulticastAsync(message);

            // --- IMPORTANT: Handle failed tokens ---
            if (response.FailureCount > 0)
            {
                List<string> failedTokens = new List<string>();
                for (int i = 0; i < response.Responses.Count; i++)
                {
                    if (!response.Responses[i].IsSuccess)
                    {
                        // The token is invalid, remove it from the database
                        failedTokens.Add(tokens[i]);
                    }
                }
                foreach (string token in failedTokens)
                {
                    await _unitOfWork.UserDevices.DeleteByToken(token);
                }
            }

            return true;
        }


        //public async Task UnregisterDeviceAsync(string fcmToken)
        //{
        //    await _unitOfWork.UserDevices.DeleteByToken(fcmToken);
        //}

        public async Task<ErrorOr<bool>> ValidateTokenAsync(string fcmToken)
        {
            Message message = new Message()
            {
                Token = fcmToken,
                // We don't need a payload, but some data can be useful for debugging
                Data = new Dictionary<string, string>() { { "validate", "true" } }
            };

            try
            {
                // The key is the `dryRun` parameter.
                // This tells FCM to validate the request but NOT actually send the message.
                string response = await FirebaseMessaging.DefaultInstance.SendAsync(message, dryRun: true);
                // If this call does not throw an exception, the token is valid.
                return true;
            }
            catch (FirebaseMessagingException ex)
            {
                // FCM returns specific error codes for invalid tokens.
                if (ex.MessagingErrorCode == MessagingErrorCode.Unregistered ||
                    ex.MessagingErrorCode == MessagingErrorCode.InvalidArgument)
                {
                    // This token is bad. You should remove it from your database.
                    await _unitOfWork.UserDevices.DeleteByToken(fcmToken);
                }
                return Errors.UserDevice.UserDeviceInvalidToken;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return Errors.UserDevice.UserDeviceInvalidToken;
            }
        }
    }
}
