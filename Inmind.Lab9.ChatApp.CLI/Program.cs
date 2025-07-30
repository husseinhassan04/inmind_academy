using Microsoft.AspNetCore.SignalR.Client;

Console.Write("Enter your User ID: ");
string userId = Console.ReadLine();

var connection = new HubConnectionBuilder()
    .WithUrl($"http://localhost:5000/chat?userId={userId}")
    .WithAutomaticReconnect()
    .Build();

connection.On<string, string>("ReceiveMessage", (fromUserId, message) =>
{
    if (fromUserId != userId)
        Console.WriteLine($"\n[{fromUserId}]: {message}");
});

await connection.StartAsync();
Console.WriteLine($"Connected with user id: {userId}. You can now chat.\n");
Console.WriteLine("Type 'exit' to quit.\n");


Console.Write("ToUserID: ");
string toUserId = Console.ReadLine();

while (true)
{

    Console.Write("Message: ");
    string message = Console.ReadLine();

    if (message.ToLower() == "exit")
        break;

    await connection.InvokeAsync("SendMessage", userId, toUserId, message);
}