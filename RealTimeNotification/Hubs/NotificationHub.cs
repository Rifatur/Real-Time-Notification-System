using Microsoft.AspNetCore.SignalR;

namespace RealTimeNotification.Hubs
{
    public class NotificationHub : Hub
    {
        public async Task SendNotification(string title, string message)
        {
            // "ReceiveNotification" = Client side method name
            // সব কানেক্টেড ক্লায়েন্টকে পাঠাও
            await Clients.All.SendAsync("ReceiveNotification", title, message);
        }

        public async Task SendToUser(string userId, string title, string message)
        {
            await Clients.User(userId).SendAsync("ReceiveNotification", title, message);

        }
        public async Task SendToGroup(string groupName, string title, string message)
        {
            await Clients.Group(groupName).SendAsync("ReceiveNotification", title, message);
        }
        public async Task JoinGroup(string groupName)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, groupName);
        }
    }
}