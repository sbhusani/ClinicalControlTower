using Microsoft.AspNetCore.SignalR;
using ClinicalControlTower.Services;

namespace ClinicalControlTower.Hubs;

public class SupplyChainHub : Hub
{
    private readonly ILogger<SupplyChainHub> _logger;

    public SupplyChainHub(ILogger<SupplyChainHub> logger)
    {
        _logger = logger;
    }

    public async Task JoinTrialGroup(string trialId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"Trial_{trialId}");
        _logger.LogInformation("Client {ConnectionId} joined trial group {TrialId}", Context.ConnectionId, trialId);
    }

    public async Task LeaveTrialGroup(string trialId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"Trial_{trialId}");
        _logger.LogInformation("Client {ConnectionId} left trial group {TrialId}", Context.ConnectionId, trialId);
    }

    public async Task JoinSiteGroup(string siteId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"Site_{siteId}");
        _logger.LogInformation("Client {ConnectionId} joined site group {SiteId}", Context.ConnectionId, siteId);
    }

    public async Task LeaveSiteGroup(string siteId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"Site_{siteId}");
        _logger.LogInformation("Client {ConnectionId} left site group {SiteId}", Context.ConnectionId, siteId);
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        _logger.LogInformation("Client {ConnectionId} disconnected", Context.ConnectionId);
        await base.OnDisconnectedAsync(exception);
    }
}

// Service for broadcasting real-time updates

public class SupplyChainNotificationService : ISupplyChainNotificationService
{
    private readonly IHubContext<SupplyChainHub> _hubContext;
    private readonly ILogger<SupplyChainNotificationService> _logger;

    public SupplyChainNotificationService(
        IHubContext<SupplyChainHub> hubContext,
        ILogger<SupplyChainNotificationService> logger)
    {
        _hubContext = hubContext;
        _logger = logger;
    }

    public async Task NotifyInventoryUpdate(int clinicalSiteId, string productCode, int newQuantity)
    {
        var notification = new
        {
            Type = "InventoryUpdate",
            SiteId = clinicalSiteId,
            ProductCode = productCode,
            NewQuantity = newQuantity,
            Timestamp = DateTime.UtcNow
        };

        await _hubContext.Clients.Group($"Site_{clinicalSiteId}")
            .SendAsync("InventoryUpdated", notification);

        _logger.LogInformation("Inventory update notification sent for site {SiteId}, product {ProductCode}", 
            clinicalSiteId, productCode);
    }

    public async Task NotifyShipmentStatusUpdate(int shipmentId, string status, string location)
    {
        var notification = new
        {
            Type = "ShipmentStatusUpdate",
            ShipmentId = shipmentId,
            Status = status,
            Location = location,
            Timestamp = DateTime.UtcNow
        };

        await _hubContext.Clients.All.SendAsync("ShipmentStatusUpdated", notification);

        _logger.LogInformation("Shipment status update notification sent for shipment {ShipmentId}", shipmentId);
    }

    public async Task NotifySupplyAlert(int clinicalTrialId, string alertType, string message)
    {
        var notification = new
        {
            Type = "SupplyAlert",
            TrialId = clinicalTrialId,
            AlertType = alertType,
            Message = message,
            Timestamp = DateTime.UtcNow
        };

        await _hubContext.Clients.Group($"Trial_{clinicalTrialId}")
            .SendAsync("SupplyAlertReceived", notification);

        _logger.LogInformation("Supply alert notification sent for trial {TrialId}: {AlertType}", 
            clinicalTrialId, alertType);
    }

    public async Task NotifyTemperatureExcursion(int shipmentId, decimal temperature, decimal threshold)
    {
        var notification = new
        {
            Type = "TemperatureExcursion",
            ShipmentId = shipmentId,
            Temperature = temperature,
            Threshold = threshold,
            Severity = temperature > threshold + 5 ? "Critical" : "Warning",
            Timestamp = DateTime.UtcNow
        };

        await _hubContext.Clients.All.SendAsync("TemperatureExcursionDetected", notification);

        _logger.LogWarning("Temperature excursion notification sent for shipment {ShipmentId}: {Temperature}°C (threshold: {Threshold}°C)", 
            shipmentId, temperature, threshold);
    }
}