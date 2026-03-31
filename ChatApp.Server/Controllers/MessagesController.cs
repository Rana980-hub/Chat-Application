using System.Security.Claims;
using ChatApp.Server.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChatApp.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MessagesController(AppDbContext db) : ControllerBase
{
    // Group chat history
    [HttpGet]
    public async Task<IActionResult> GetMessages()
    {
        var messages = await db.Messages
            .Where(m => m.ReceiverId == null)
            .Include(m => m.User)
            .OrderBy(m => m.SentAt)
            .Select(m => new { m.Content, m.SentAt, Username = m.User.Username })
            .ToListAsync();
        return Ok(messages);
    }

    // DM history between current user and another user
    [HttpGet("dm/{otherId:int}")]
    public async Task<IActionResult> GetDm(int otherId)
    {
        var myId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var messages = await db.Messages
            .Where(m => m.ReceiverId != null &&
                ((m.UserId == myId && m.ReceiverId == otherId) ||
                 (m.UserId == otherId && m.ReceiverId == myId)))
            .Include(m => m.User)
            .OrderBy(m => m.SentAt)
            .Select(m => new { m.Content, m.SentAt, Username = m.User.Username })
            .ToListAsync();
        return Ok(messages);
    }
}
