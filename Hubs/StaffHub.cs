using Microsoft.AspNetCore.SignalR;
using Odelagi.Backend.Services;
using System.Collections.Concurrent;

namespace Odelagi.Backend.Hubs;

public class StaffHub : Hub
{
    private readonly ITenantProvider _tenantProvider;
    private static readonly ConcurrentDictionary<string, string> ConnectionTenants = new();

    public StaffHub(ITenantProvider tenantProvider)
    {
        _tenantProvider = tenantProvider;
    }

    public override async Task OnConnectedAsync()
    {
        var tenantId = _tenantProvider.TenantId?.ToString();
        if (!string.IsNullOrEmpty(tenantId))
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, tenantId);
            ConnectionTenants[Context.ConnectionId] = tenantId;
        }

        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        if (ConnectionTenants.TryRemove(Context.ConnectionId, out var tenantId))
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, tenantId);
        }
        await base.OnDisconnectedAsync(exception);
    }
}
