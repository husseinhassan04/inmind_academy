using Microsoft.AspNetCore.SignalR;

namespace Inmind.Lab9.ChatApp.CLI;

public class ChatClientA : Hub
{
    public async Task SendMessage(string message, int senderId, string receiverId)
    {
        await Clients.All.SendAsync("ReceiveMessage", message, senderId, receiverId);
    }
}