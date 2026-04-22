using Microsoft.EntityFrameworkCore;
using ClinicalControlTower.Data;
using ClinicalControlTower.Models.Domain;

namespace ClinicalControlTower.Services;

public class RealTimeTrackingService : IRealTimeTrackingService
{
    private readonly ClinicalControlTowerContext _context;
    private readonly ISupplyChainNotificationService _notificationService;
    private readonly ILogger<RealTimeTrackingService> _logger;

    public RealTimeTrackingService(
        ClinicalControlTowerContext context,
        ISupplyChainNotificationService notificationService,
        ILogger<RealTimeTrackingService> logger)
    {
        _context = context;
        _notificationService = notificationService;
        _logger = logger;
    }

    public async Task<ShipmentTrackingInfo> GetShipmentTrackingAsync(string trackingNumber)
    {
        var shipment = await _context.Shipments
            .Include(s => s.OriginSite)
            .Include(s => s.DestinationSite)
            .Include(s => s.Items)
                .ThenInclude(si => si.InventoryItem)
            .FirstOrDefaultAsync(s => s.TrackingNumber == trackingNumber);

        if (shipment == null)
            throw new ArgumentException($"Shipment with tracking number {trackingNumber} not found");

        var trackingInfo = new ShipmentTrackingInfo
        {
            ShipmentId = shipment.Id,
            ShipmentNumber = shipment.ShipmentNumber,
            TrackingNumber = shipment.TrackingNumber,
            Status = shipment.Status,
            CurrentLocation = shipment.CurrentLocation,
            LastLocationUpdate = shipment.LastLocationUpdate,
            CurrentTemperature = shipment.CurrentTemperature,
            CurrentHumidity = shipment.CurrentHumidity,
            HasTemperatureExcursion = shipment.TemperatureExcursion,
            PlannedDeliveryDate = shipment.PlannedDeliveryDate,
            PredictedDeliveryDate = shipment.PredictedDeliveryDate,
            OriginLocation = shipment.OriginLocation,
            DestinationLocation = shipment.DestinationLocation
        };

        // Generate mock tracking events (in production, this would come from carrier APIs)
        trackingInfo.TrackingEvents = GenerateTrackingEvents(shipment);
        trackingInfo.EnvironmentalReadings = GenerateEnvironmentalReadings(shipment);

        return trackingInfo;
    }

    public async Task UpdateShipmentLocationAsync(int shipmentId, string location, decimal? temperature = null, decimal? humidity = null)
    {
        var shipment = await _context.Shipments.FindAsync(shipmentId);
        if (shipment == null)
            throw new ArgumentException($"Shipment {shipmentId} not found");

        shipment.CurrentLocation = location;
        shipment.LastLocationUpdate = DateTime.UtcNow;

        if (temperature.HasValue)
        {
            shipment.CurrentTemperature = temperature.Value;
            
            // Check for temperature excursions
            if (shipment.RequiresTemperatureControl)
            {
                var isExcursion = temperature.Value < shipment.MinTemperature || 
                                 temperature.Value > shipment.MaxTemperature;
                
                if (isExcursion && !shipment.TemperatureExcursion)
                {
                    shipment.TemperatureExcursion = true;
                    shipment.ExcursionDetails = $"Temperature excursion detected: {temperature}°C at {DateTime.UtcNow}";
                    
                    await _notificationService.NotifyTemperatureExcursion(
                        shipmentId, 
                        temperature.Value, 
                        shipment.MaxTemperature ?? 0);
                }
            }
        }

        if (humidity.HasValue)
            shipment.CurrentHumidity = humidity.Value;

        await _context.SaveChangesAsync();
        
        await _notificationService.NotifyShipmentStatusUpdate(
            shipmentId, 
            shipment.Status.ToString(), 
            location);

        _logger.LogInformation("Updated location for shipment {ShipmentId} to {Location}", shipmentId, location);
    }

    public async Task<List<ShipmentAlert>> GetActiveShipmentAlertsAsync()
    {
        var alerts = new List<ShipmentAlert>();

        // Temperature excursion alerts
        var excursionShipments = await _context.Shipments
            .Where(s => s.TemperatureExcursion && s.Status == ShipmentStatus.InTransit)
            .ToListAsync();

        foreach (var shipment in excursionShipments)
        {
            alerts.Add(new ShipmentAlert
            {
                ShipmentId = shipment.Id,
                ShipmentNumber = shipment.ShipmentNumber,
                Type = AlertType.TemperatureExcursion,
                Severity = AlertSeverity.Critical,
                Message = $"Temperature excursion detected for shipment {shipment.ShipmentNumber}",
                CreatedAt = DateTime.UtcNow,
                RecommendedAction = "Contact carrier immediately and assess product integrity"
            });
        }

        // Delayed shipment alerts
        var delayedShipments = await _context.Shipments
            .Where(s => s.Status == ShipmentStatus.InTransit && 
                       s.PlannedDeliveryDate < DateTime.UtcNow.AddHours(-2))
            .ToListAsync();

        foreach (var shipment in delayedShipments)
        {
            alerts.Add(new ShipmentAlert
            {
                ShipmentId = shipment.Id,
                ShipmentNumber = shipment.ShipmentNumber,
                Type = AlertType.DelayedShipment,
                Severity = AlertSeverity.Warning,
                Message = $"Shipment {shipment.ShipmentNumber} is delayed",
                CreatedAt = DateTime.UtcNow,
                RecommendedAction = "Contact destination site and provide updated ETA"
            });
        }

        return alerts;
    }

    public async Task<InventorySnapshot> GetRealTimeInventoryAsync(int clinicalSiteId)
    {
        var site = await _context.ClinicalSites
            .Include(cs => cs.Inventory)
            .FirstOrDefaultAsync(cs => cs.Id == clinicalSiteId);

        if (site == null)
            throw new ArgumentException($"Clinical site {clinicalSiteId} not found");

        var snapshot = new InventorySnapshot
        {
            ClinicalSiteId = clinicalSiteId,
            SiteName = site.SiteName,
            SnapshotTime = DateTime.UtcNow,
            TotalItems = site.Inventory.Count,
            CriticalItems = site.Inventory.Count(i => i.SupplyRisk == RiskLevel.Critical),
            ExpiringItems = site.Inventory.Count(i => i.ExpiryDate <= DateTime.UtcNow.AddDays(30))
        };

        snapshot.Items = site.Inventory.Select(i => new InventoryItemSnapshot
        {
            Id = i.Id,
            ProductCode = i.ProductCode,
            ProductName = i.ProductName,
            Quantity = i.Quantity,
            ExpiryDate = i.ExpiryDate,
            Status = i.Status,
            SupplyRisk = i.SupplyRisk,
            CurrentLocation = i.CurrentLocation,
            Temperature = i.Temperature,
            Humidity = i.Humidity
        }).ToList();

        return snapshot;
    }

    public async Task UpdateInventoryAsync(int inventoryItemId, int newQuantity, string location)
    {
        var item = await _context.InventoryItems
            .Include(ii => ii.ClinicalSite)
            .FirstOrDefaultAsync(ii => ii.Id == inventoryItemId);

        if (item == null)
            throw new ArgumentException($"Inventory item {inventoryItemId} not found");

        var oldQuantity = item.Quantity;
        item.Quantity = newQuantity;
        item.CurrentLocation = location;
        item.LastMovementDate = DateTime.UtcNow;

        // Update supply risk based on new quantity
        item.SupplyRisk = newQuantity <= (item.ReorderPoint ?? 10) ? RiskLevel.Critical :
                         newQuantity <= (item.ReorderPoint ?? 10) * 2 ? RiskLevel.High : RiskLevel.Low;

        await _context.SaveChangesAsync();

        if (item.ClinicalSiteId.HasValue)
        {
            await _notificationService.NotifyInventoryUpdate(
                item.ClinicalSiteId.Value, 
                item.ProductCode, 
                newQuantity);
        }

        _logger.LogInformation("Updated inventory item {ItemId} quantity from {OldQuantity} to {NewQuantity}", 
            inventoryItemId, oldQuantity, newQuantity);
    }

    public async Task<List<TemperatureExcursion>> GetTemperatureExcursionsAsync(DateTime startDate, DateTime endDate)
    {
        var excursions = new List<TemperatureExcursion>();

        var shipmentsWithExcursions = await _context.Shipments
            .Where(s => s.TemperatureExcursion && 
                       s.ActualShipDate >= startDate && 
                       s.ActualShipDate <= endDate)
            .ToListAsync();

        foreach (var shipment in shipmentsWithExcursions)
        {
            excursions.Add(new TemperatureExcursion
            {
                ShipmentId = shipment.Id,
                ShipmentNumber = shipment.ShipmentNumber,
                StartTime = shipment.ActualShipDate ?? DateTime.UtcNow,
                MinTemperature = shipment.MinTemperature ?? 0,
                MaxTemperature = shipment.MaxTemperature ?? 0,
                RequiredMinTemp = shipment.MinTemperature ?? 2,
                RequiredMaxTemp = shipment.MaxTemperature ?? 8,
                Severity = ExcursionSeverity.Major,
                ImpactAssessment = "Product integrity may be compromised",
                RequiresQualityReview = true
            });
        }

        return excursions;
    }

    public async Task ProcessIoTSensorDataAsync(IoTSensorReading reading)
    {
        // Find the shipment by tracking number
        var shipment = await _context.Shipments
            .FirstOrDefaultAsync(s => s.ShipmentNumber == reading.ShipmentNumber);

        if (shipment == null)
        {
            _logger.LogWarning("Received IoT data for unknown shipment: {ShipmentNumber}", reading.ShipmentNumber);
            return;
        }

        // Update shipment with latest sensor data
        await UpdateShipmentLocationAsync(
            shipment.Id, 
            reading.Location, 
            reading.Temperature, 
            reading.Humidity);

        _logger.LogInformation("Processed IoT sensor data for shipment {ShipmentNumber}", reading.ShipmentNumber);
    }

    public async Task<List<ShipmentTrackingInfo>> GetShipmentsInTransitAsync()
    {
        var shipments = await _context.Shipments
            .Where(s => s.Status == ShipmentStatus.InTransit)
            .Include(s => s.OriginSite)
            .Include(s => s.DestinationSite)
            .ToListAsync();

        return shipments.Select(s => new ShipmentTrackingInfo
        {
            ShipmentId = s.Id,
            ShipmentNumber = s.ShipmentNumber,
            TrackingNumber = s.TrackingNumber,
            Status = s.Status,
            CurrentLocation = s.CurrentLocation,
            LastLocationUpdate = s.LastLocationUpdate,
            CurrentTemperature = s.CurrentTemperature,
            CurrentHumidity = s.CurrentHumidity,
            HasTemperatureExcursion = s.TemperatureExcursion,
            PlannedDeliveryDate = s.PlannedDeliveryDate,
            PredictedDeliveryDate = s.PredictedDeliveryDate,
            OriginLocation = s.OriginLocation,
            DestinationLocation = s.DestinationLocation
        }).ToList();
    }

    private List<TrackingEvent> GenerateTrackingEvents(Shipment shipment)
    {
        var events = new List<TrackingEvent>();

        if (shipment.ActualShipDate.HasValue)
        {
            events.Add(new TrackingEvent
            {
                Timestamp = shipment.ActualShipDate.Value,
                Location = shipment.OriginLocation,
                Event = "Shipped",
                Description = "Package picked up and in transit"
            });
        }

        if (!string.IsNullOrEmpty(shipment.CurrentLocation))
        {
            events.Add(new TrackingEvent
            {
                Timestamp = shipment.LastLocationUpdate,
                Location = shipment.CurrentLocation,
                Event = "In Transit",
                Description = "Package in transit"
            });
        }

        return events.OrderBy(e => e.Timestamp).ToList();
    }

    private List<EnvironmentalReading> GenerateEnvironmentalReadings(Shipment shipment)
    {
        var readings = new List<EnvironmentalReading>();

        if (shipment.CurrentTemperature.HasValue && shipment.CurrentHumidity.HasValue)
        {
            readings.Add(new EnvironmentalReading
            {
                Timestamp = shipment.LastLocationUpdate,
                Temperature = shipment.CurrentTemperature.Value,
                Humidity = shipment.CurrentHumidity.Value,
                IsWithinRange = !shipment.TemperatureExcursion
            });
        }

        return readings;
    }
}