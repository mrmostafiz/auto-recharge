using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace AutoRecharge.Api.Hubs;

[Authorize]
public sealed class SystemHub : Hub
{
    public async Task BroadcastSystemStatus(string statusMessage)
    {
        await Clients.All.SendAsync("SystemStatusUpdated", statusMessage);
    }
}
