using System.Security.Claims;
using ChatApp.Server.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChatApp.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController(AppDbContext db) : ControllerBase
{
    [HttpGet("by-city")]
    public async Task<IActionResult> GetByCity([FromQuery] string city)
    {
        var myId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var users = await db.Users
            .Where(u => u.City.ToLower() == city.ToLower() && u.Id != myId)
            .Select(u => new { u.Id, u.Username, u.City })
            .ToListAsync();
        return Ok(users);
    }
}
