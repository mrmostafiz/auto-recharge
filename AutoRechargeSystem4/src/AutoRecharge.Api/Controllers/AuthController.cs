using System.Security.Claims;
using AutoRecharge.Application.DTOs;
using AutoRecharge.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace AutoRecharge.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AuthService _auth;

    public AuthController(AuthService auth) => _auth = auth;

    [HttpGet("bootstrap-status")]
    [AllowAnonymous]
    public async Task<ActionResult<BootstrapStatusResponse>> GetBootstrapStatus(CancellationToken ct) =>
        Ok(await _auth.GetBootstrapStatusAsync(ct));

    [HttpPost("bootstrap-admin")]
    [AllowAnonymous]
    [EnableRateLimiting("auth")]
    public async Task<ActionResult<AuthResponse>> BootstrapAdmin([FromBody] BootstrapAdminRequest request, CancellationToken ct)
    {
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
        return Ok(await _auth.BootstrapFirstAdminAsync(request, ip, ct));
    }

    [HttpPost("login")]
    [AllowAnonymous]
    [EnableRateLimiting("auth")]
    public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginRequest request, CancellationToken ct)
    {
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
        return Ok(await _auth.LoginAsync(request, ip, ct));
    }

    [HttpPost("refresh")]
    [AllowAnonymous]
    public async Task<ActionResult<AuthResponse>> Refresh([FromBody] RefreshTokenRequest request, CancellationToken ct)
    {
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
        return Ok(await _auth.RefreshAsync(request, ip, ct));
    }

    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout(CancellationToken ct)
    {
        var userId = GetUserId();
        var username = User.Identity?.Name ?? "unknown";
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
        await _auth.LogoutAsync(userId, username, ip, ct);
        return NoContent();
    }

    [HttpPost("change-password")]
    [Authorize]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request, CancellationToken ct)
    {
        var userId = GetUserId();
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
        await _auth.ChangePasswordAsync(userId, request, ip, ct);
        return NoContent();
    }

    [HttpGet("me")]
    [Authorize]
    public ActionResult<object> Me()
    {
        var roles = User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();
        return Ok(new
        {
            Id = GetUserId(),
            Username = User.Identity?.Name,
            FullName = User.FindFirst("full_name")?.Value,
            Roles = roles
        });
    }

    private Guid GetUserId()
    {
        var sub = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(sub, out var id)
            ? id
            : throw new UnauthorizedAccessException("Invalid user claim.");
    }
}
