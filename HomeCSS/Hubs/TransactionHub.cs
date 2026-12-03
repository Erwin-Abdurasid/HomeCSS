namespace HomeCSS.Hubs;

public class TransactionHub : Hub
{
    public async Task NotifyUsers(string receiverId, bool isNotification)
    {
        await Clients.All.SendAsync("ReceiveNotify", receiverId, isNotification);
    }
}
