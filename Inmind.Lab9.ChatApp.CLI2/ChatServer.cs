using Microsoft.AspNetCore.SignalR;

namespace Inmind.Lab9.ChatApp.CLI2;

public class ChatServer : Hub
{
    private static readonly Dictionary<string, string> userConnections = new();

    public override Task OnConnectedAsync()
    {
        var userId = Context.GetHttpContext()?.Request.Query["userId"].ToString();
        if (!string.IsNullOrEmpty(userId))
        {
            userConnections[userId] = Context.ConnectionId;
            Console.WriteLine($"User {userId} connected with ID {Context.ConnectionId}");
        }
        return base.OnConnectedAsync();
    }

    public override Task OnDisconnectedAsync(Exception exception)
    {
        var item = userConnections.FirstOrDefault(kvp => kvp.Value == Context.ConnectionId);
        if (!string.IsNullOrEmpty(item.Key))
        {
            userConnections.Remove(item.Key);
            Console.WriteLine($"User {item.Key} disconnected.");
        }
        return base.OnDisconnectedAsync(exception);
    }

    public async Task SendMessage(string fromUserId, string toUserId, string message)
    {
        if (userConnections.TryGetValue(toUserId, out var connectionId))
        {
            await Clients.Client(connectionId).SendAsync("ReceiveMessage", fromUserId, message);
        }
        else
        {
            Console.WriteLine($"User {toUserId} not connected.");
        }
    }
    
}