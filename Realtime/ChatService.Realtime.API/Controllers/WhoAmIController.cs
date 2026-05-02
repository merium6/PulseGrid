using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChatService.Realtime.API.Controllers;

[ApiController]
[Route("[controller]")]
public sealed class WhoAmIController : ControllerBase
{
    [HttpGet]
    [Authorize]
    public IActionResult Get()
    {
        var sub = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub");
        var preferred = User.FindFirstValue("preferred_username");
        return Ok(new
        {
            service = "ChatService.Realtime.API",
            sub,
            preferred_username = preferred,
            claims = User.Claims.Select(c => new { c.Type, c.Value }).ToList()
        });
    }
}
