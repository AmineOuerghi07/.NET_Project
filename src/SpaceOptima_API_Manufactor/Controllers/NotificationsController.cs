//using Application.Device.Queries.UserIdToken;
using Application.Abstractions;
using Application.Device.Commands.Create;
using Application.Device.Queries.UserIdToken;
using Domain.Entities;
using ErrorOr;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using SpaceOptima_API_Manufactor.DTOs;

namespace SpaceOptima_API_Manufactor.Controllers
{
    [Route("api/notifications")]
    public class NotificationsController : ApiController
    {
        ISender Sender;
        INotificationService NotificationService;
        public NotificationsController(ISender sender, INotificationService notificationService)
        {
            Sender = sender;
            NotificationService = notificationService;
        }


        [HttpGet]
        public async Task<IActionResult> GetUserDeviceByToken(GetByUserIdTokenQuery query, CancellationToken cancellationToken)
        {
            ErrorOr<UserDevice> result = await Sender.Send(query, cancellationToken);

            return result.Match(
                result => Ok(result),
                errors => Problem(errors));
        }

        [HttpPost]
        public async Task<IActionResult> AddFCMToken(CreateUserDeviceCommand command, CancellationToken cancellationToken)
        {
            ErrorOr<UserDevice> result = await Sender.Send(command, cancellationToken);

            return result.Match(
                result => Ok(result),
                errors => Problem(errors));
        }


        [HttpPost("test")]
        public async Task<IActionResult> SendNotificationTest(NotificationDTO notificationDTO)
        {
            Guid id;
            try
            {
                id = Guid.Parse(notificationDTO.id);
            }
            catch (Exception e)
            {
                return Problem(statusCode: 400);
            }

            ErrorOr<bool> result = await NotificationService.SendNotificationToUserAsync(id, notificationDTO.title, notificationDTO.body);

            return result.Match(
                result => Ok(result),
                errors => Problem(errors));
        }

    }
}
