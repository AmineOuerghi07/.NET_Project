//using Microsoft.AspNetCore.SignalR;

//namespace SpaceOptima_API_Manufactor.Realtime
//{

//    public interface INotifications
//    {
//        Task SendNotification(string message);
//    }

//    public class NotificationsHub : Hub<INotifications>
//    {
//        public async Task SendMessage(string id)
//        {
//            await Clients.User(id).SendNotification("Welcome to SpaceOptima !");
//        }
//    }
//}
