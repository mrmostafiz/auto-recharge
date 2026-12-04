using System.Security.Claims;
using AutoRecharge.Application.DTOs;
using AutoRecharge.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutoRecharge.Api.Controllers;

[ApiController]
[Route("api/users")]
[Authorize(Roles = "Admin")]
public class UsersController : ControllerBase
{
    private readonly UserManagementService _users;

    public UsersController(UserManagementService users) => _users = users;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<UserSummaryDto>>> GetAll([FromQuery] string? search, CancellationToken ct) =>
        Ok(await _users.GetUsersAsync(search, ct));

    [HttpPost]
    public async Task<ActionResult<UserSummaryDto>> Create([FromBody] CreateUserRequest request, CancellationToken ct)
    {
        var created = await _users.CreateUserAsync(request, GetUserId(), User.Identity?.Name ?? "admin", GetIp(), ct);
        return Ok(created);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<UserSummaryDto>> Update(Guid id, [FromBody] UpdateUserRequest request, CancellationToken ct)
    {
        var updated = await _users.UpdateUserAsync(id, request, GetUserId(), User.Identity?.Name ?? "admin", GetIp(), ct);
        return Ok(updated);
    }

    [HttpPost("{id:guid}/reset-password")]
    public async Task<IActionResult> ResetPassword(Guid id, [FromBody] ResetUserPasswordRequest request, CancellationToken ct)
    {
        await _users.ResetPasswordAsync(id, request, GetUserId(), User.Identity?.Name ?? "admin", GetIp(), ct);
        return NoContent();
    }

    private Guid GetUserId() =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private string? GetIp() => HttpContext.Connection.RemoteIpAddress?.ToString();
}
