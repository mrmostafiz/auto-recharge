using System.Security.Claims;
using AutoRecharge.Api.Hubs;
using AutoRecharge.Application.DTOs;
using AutoRecharge.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace AutoRecharge.Api.Controllers;

[ApiController]
[Route("api/settings")]
public class SettingsController : ControllerBase
{
    private readonly ConfigurationService _config;
    private readonly IHubContext<SystemHub> _hub;

    public SettingsController(ConfigurationService config, IHubContext<SystemHub> hub)
    {
        _config = config;
        _hub = hub;
    }

    [HttpGet("/api/health")]
    [AllowAnonymous]
    public async Task<ActionResult<HealthStatusDto>> Health(CancellationToken ct) =>
        Ok(await _config.GetHealthAsync(ct));

    [HttpGet("application")]
    [Authorize]
    public async Task<ActionResult<ApplicationSettingsDto>> GetAppSettings(CancellationToken ct) =>
        Ok(await _config.GetApplicationSettingsAsync(ct));

    [HttpPut("application")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApplicationSettingsDto>> UpdateAppSettings(
        [FromBody] UpdateApplicationSettingsRequest request, CancellationToken ct)
    {
        var updated = await _config.UpdateApplicationSettingsAsync(
            request, GetUserId(), User.Identity?.Name ?? "admin", GetIp(), ct);
        await _hub.Clients.All.SendAsync("SettingsUpdated", updated, ct);
        return Ok(updated);
    }

    [HttpGet("operators")]
    [Authorize]
    public async Task<ActionResult<IReadOnlyList<OperatorDto>>> GetOperators(CancellationToken ct) =>
        Ok(await _config.GetOperatorsAsync(ct));

    [HttpGet("provider")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ProviderConfigurationDto>> GetProviderConfig(CancellationToken ct) =>
        Ok(await _config.GetProviderConfigurationAsync(ct));

    [HttpPut("provider")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ProviderConfigurationDto>> UpdateProviderConfig(
        [FromBody] UpdateProviderConfigurationRequest request, CancellationToken ct)
    {
        var updated = await _config.UpdateProviderConfigurationAsync(
            request, GetUserId(), User.Identity?.Name ?? "admin", GetIp(), ct);
        await _hub.Clients.All.SendAsync("SystemStatusUpdated", updated.IsSandbox ? "Sandbox" : "Live", ct);
        return Ok(updated);
    }

    [HttpGet("/api/audit-logs")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<IReadOnlyList<AuditLogDto>>> GetAuditLogs([FromQuery] int take = 100, CancellationToken ct = default) =>
        Ok(await _config.GetAuditLogsAsync(take, ct));

    private Guid GetUserId() =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private string? GetIp() => HttpContext.Connection.RemoteIpAddress?.ToString();
}
