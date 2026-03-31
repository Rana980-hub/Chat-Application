using System.Collections.Concurrent;
using System.Security.Claims;
using ChatApp.Server.Data;
using ChatApp.Server.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace ChatApp.Server.Hubs;

[Authorize]
public class ChatHub(AppDbContext db) : Hub
{
    // userId -> connectionId
    private static readonly ConcurrentDictionary<int, string> _connections = new();

    public override Task OnConnectedAsync()
    {
        var userId = int.Parse(Context.User!.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        _connections[userId] = Context.ConnectionId;
        return base.OnConnectedAsync();
    }

    public override Task OnDisconnectedAsync(Exception? exception)
    {
        var userId = int.Parse(Context.User!.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        _connections.TryRemove(userId, out _);
        return base.OnDisconnectedAsync(exception);
    }

    // Group message
    public async Task SendMessage(string content)
    {
        var username = Context.User!.FindFirst(ClaimTypes.Name)!.Value;
        var userId = int.Parse(Context.User!.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        db.Messages.Add(new Message { Content = content, UserId = userId });
        await db.SaveChangesAsync();

        await Clients.All.SendAsync("ReceiveMessage", username, content, DateTime.UtcNow);
    }

    // DM to specific user
    public async Task SendDm(int receiverId, string content)
    {
        var username = Context.User!.FindFirst(ClaimTypes.Name)!.Value;
        var userId = int.Parse(Context.User!.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        db.Messages.Add(new Message { Content = content, UserId = userId, ReceiverId = receiverId });
        await db.SaveChangesAsync();

        var payload = new { username, content, sentAt = DateTime.UtcNow, senderId = userId };

        // Send to receiver if online
        if (_connections.TryGetValue(receiverId, out var receiverConn))
            await Clients.Client(receiverConn).SendAsync("ReceiveDm", userId, username, content, DateTime.UtcNow);

        // Send back to sender too
        await Clients.Caller.SendAsync("ReceiveDm", userId, username, content, DateTime.UtcNow);
    }
}
