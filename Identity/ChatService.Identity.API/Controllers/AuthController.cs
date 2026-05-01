using System.Security.Claims;
using ChatService.Identity.Application.Auth;
using ChatService.Identity.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace ChatService.Identity.API.Controllers;

[ApiController]
[Route("auth")]
public sealed class AuthController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _users;
    private readonly ITokenService _tokens;
    private readonly JwtOptions _jwt;

    public AuthController(
        UserManager<ApplicationUser> users,
        ITokenService tokens,
        IOptions<JwtOptions> jwt)
    {
        _users = users;
        _tokens = tokens;
        _jwt = jwt.Value;
    }

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register([FromBody] RegisterRequest request, CancellationToken ct)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email
        };

        var result = await _users.CreateAsync(user, request.Password);
        if (!result.Succeeded)
            return BadRequest(new { errors = result.Errors.Select(e => e.Description).ToArray() });

        var accessToken = _tokens.CreateAccessToken(user, Array.Empty<Claim>());
        return Ok(new AuthResponse(accessToken, ExpiresInSeconds()));
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginRequest request, CancellationToken ct)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await _users.FindByEmailAsync(email);
        if (user is null)
            return Unauthorized();

        var ok = await _users.CheckPasswordAsync(user, request.Password);
        if (!ok)
            return Unauthorized();

        var accessToken = _tokens.CreateAccessToken(user, Array.Empty<Claim>());
        return Ok(new AuthResponse(accessToken, ExpiresInSeconds()));
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<object>> Me(CancellationToken ct)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var user = await _users.FindByIdAsync(userId);
        if (user is null)
            return Unauthorized();

        return Ok(new
        {
            user.Id,
            user.Email,
            user.UserName,
            user.CreatedAt
        });
    }

    private int ExpiresInSeconds() => (int)TimeSpan.FromMinutes(Math.Max(1, _jwt.AccessTokenMinutes)).TotalSeconds;
}

