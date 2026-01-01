using CloudBite.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace CloudBite.Hubs;

[Authorize]
public class OrderHub : Hub
{
    private readonly TenantService _tenantService;
    private readonly ILogger<OrderHub> _logger;

    public OrderHub(TenantService tenantService, ILogger<OrderHub> logger)
    {
        _tenantService = tenantService;
        _logger = logger;
    }

    public override async Task OnConnectedAsync()
    {
        try
        {
            var tenantId = _tenantService.GetCurrentTenantId();
            var groupName = $"tenant_{tenantId}";
            
            await Groups.AddToGroupAsync(Context.ConnectionId, groupName);
            _logger.LogInformation("Client {ConnectionId} joined group {GroupName}", Context.ConnectionId, groupName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in OnConnectedAsync for connection {ConnectionId}", Context.ConnectionId);
        }

        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        try
        {
            var tenantId = _tenantService.GetCurrentTenantId();
            var groupName = $"tenant_{tenantId}";
            
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, groupName);
            _logger.LogInformation("Client {ConnectionId} left group {GroupName}", Context.ConnectionId, groupName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in OnDisconnectedAsync for connection {ConnectionId}", Context.ConnectionId);
        }

        await base.OnDisconnectedAsync(exception);
    }

    public async Task SendOrderUpdate(Guid orderId, string status)
    {
        var tenantId = _tenantService.GetCurrentTenantId();
        await Clients.Group($"tenant_{tenantId}")
            .SendAsync("OrderStatusUpdated", orderId, status);
    }
}
