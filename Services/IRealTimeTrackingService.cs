using ClinicalControlTower.Models.Domain;

namespace ClinicalControlTower.Services;

public interface IRealTimeTrackingService
{
    Task<ShipmentTrackingInfo> GetShipmentTrackingAsync(string trackingNumber);
    Task UpdateShipmentLocationAsync(int shipmentId, string location, decimal? temperature = null, decimal? humidity = null);
    Task<List<ShipmentAlert>> GetActiveShipmentAlertsAsync();
    Task<InventorySnapshot> GetRealTimeInventoryAsync(int clinicalSiteId);
    Task UpdateInventoryAsync(int inventoryItemId, int newQuantity, string location);
    Task<List<TemperatureExcursion>> GetTemperatureExcursionsAsync(DateTime startDate, DateTime endDate);
    Task ProcessIoTSensorDataAsync(IoTSensorReading reading);
    Task<List<ShipmentTrackingInfo>> GetShipmentsInTransitAsync();
}

public class ShipmentTrackingInfo
{
    public int ShipmentId { get; set; }
    public string ShipmentNumber { get; set; } = string.Empty;
    public string TrackingNumber { get; set; } = string.Empty;
    public ShipmentStatus Status { get; set; }
    public string CurrentLocation { get; set; } = string.Empty;
    public DateTime LastLocationUpdate { get; set; }
    public decimal? CurrentTemperature { get; set; }
    public decimal? CurrentHumidity { get; set; }
    public bool HasTemperatureExcursion { get; set; }
    public DateTime PlannedDeliveryDate { get; set; }
    public DateTime? PredictedDeliveryDate { get; set; }
    public string OriginLocation { get; set; } = string.Empty;
    public string DestinationLocation { get; set; } = string.Empty;
    public List<TrackingEvent> TrackingEvents { get; set; } = new();
    public List<EnvironmentalReading> EnvironmentalReadings { get; set; } = new();
}

public class TrackingEvent
{
    public DateTime Timestamp { get; set; }
    public string Location { get; set; } = string.Empty;
    public string Event { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

public class EnvironmentalReading
{
    public DateTime Timestamp { get; set; }
    public decimal Temperature { get; set; }
    public decimal Humidity { get; set; }
    public bool IsWithinRange { get; set; }
}

public class ShipmentAlert
{
    public int ShipmentId { get; set; }
    public string ShipmentNumber { get; set; } = string.Empty;
    public AlertType Type { get; set; }
    public AlertSeverity Severity { get; set; }
    public string Message { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public bool IsAcknowledged { get; set; }
    public string RecommendedAction { get; set; } = string.Empty;
}

public class InventorySnapshot
{
    public int ClinicalSiteId { get; set; }
    public string SiteName { get; set; } = string.Empty;
    public DateTime SnapshotTime { get; set; }
    public List<InventoryItemSnapshot> Items { get; set; } = new();
    public int TotalItems { get; set; }
    public int CriticalItems { get; set; }
    public int ExpiringItems { get; set; }
}

public class InventoryItemSnapshot
{
    public int Id { get; set; }
    public string ProductCode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public DateTime ExpiryDate { get; set; }
    public InventoryStatus Status { get; set; }
    public RiskLevel SupplyRisk { get; set; }
    public string CurrentLocation { get; set; } = string.Empty;
    public decimal? Temperature { get; set; }
    public decimal? Humidity { get; set; }
}

public class TemperatureExcursion
{
    public int ShipmentId { get; set; }
    public string ShipmentNumber { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public decimal MinTemperature { get; set; }
    public decimal MaxTemperature { get; set; }
    public decimal RequiredMinTemp { get; set; }
    public decimal RequiredMaxTemp { get; set; }
    public TimeSpan Duration { get; set; }
    public ExcursionSeverity Severity { get; set; }
    public string ImpactAssessment { get; set; } = string.Empty;
    public bool RequiresQualityReview { get; set; }
}

public class IoTSensorReading
{
    public string SensorId { get; set; } = string.Empty;
    public string ShipmentNumber { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
    public decimal Temperature { get; set; }
    public decimal Humidity { get; set; }
    public string Location { get; set; } = string.Empty;
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public int BatteryLevel { get; set; }
    public string SensorStatus { get; set; } = string.Empty;
}

public enum AlertType
{
    TemperatureExcursion,
    DelayedShipment,
    LowInventory,
    ExpiringProduct,
    LocationDeviation,
    SensorMalfunction,
    SecurityBreach
}

public enum AlertSeverity
{
    Info,
    Warning,
    Critical,
    Emergency
}

public enum ExcursionSeverity
{
    Minor,
    Moderate,
    Major,
    Critical
}