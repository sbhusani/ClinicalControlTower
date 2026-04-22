namespace ClinicalControlTower.Models.Domain;

public class Shipment
{
    public int Id { get; set; }
    public string ShipmentNumber { get; set; } = string.Empty;
    public string TrackingNumber { get; set; } = string.Empty;
    public ShipmentType Type { get; set; }
    public ShipmentStatus Status { get; set; }
    public ShipmentPriority Priority { get; set; }
    
    // Origin and destination
    public string OriginLocation { get; set; } = string.Empty;
    public string DestinationLocation { get; set; } = string.Empty;
    public int? OriginSiteId { get; set; }
    public int? DestinationSiteId { get; set; }
    
    // Timing
    public DateTime PlannedShipDate { get; set; }
    public DateTime? ActualShipDate { get; set; }
    public DateTime PlannedDeliveryDate { get; set; }
    public DateTime? ActualDeliveryDate { get; set; }
    
    // Logistics details
    public string CarrierName { get; set; } = string.Empty;
    public string ServiceLevel { get; set; } = string.Empty;
    public decimal ShippingCost { get; set; }
    public string PackagingType { get; set; } = string.Empty;
    public bool RequiresTemperatureControl { get; set; }
    public decimal? MinTemperature { get; set; }
    public decimal? MaxTemperature { get; set; }
    
    // Real-time tracking
    public string CurrentLocation { get; set; } = string.Empty;
    public DateTime LastLocationUpdate { get; set; }
    public decimal? CurrentTemperature { get; set; }
    public decimal? CurrentHumidity { get; set; }
    public bool TemperatureExcursion { get; set; }
    public string ExcursionDetails { get; set; } = string.Empty;
    
    // Predictive analytics
    public DateTime? PredictedDeliveryDate { get; set; }
    public RiskLevel DeliveryRisk { get; set; }
    public string RiskFactors { get; set; } = string.Empty;
    
    // Navigation properties
    public ManufacturingSite? OriginSite { get; set; }
    public ClinicalSite? DestinationSite { get; set; }
    public ICollection<ShipmentItem> Items { get; set; } = new List<ShipmentItem>();
}

public class ShipmentItem
{
    public int Id { get; set; }
    public int ShipmentId { get; set; }
    public int InventoryItemId { get; set; }
    public int Quantity { get; set; }
    public string PackagingDetails { get; set; } = string.Empty;
    
    public Shipment Shipment { get; set; } = null!;
    public InventoryItem InventoryItem { get; set; } = null!;
}

public enum ShipmentType
{
    InitialSupply,
    Resupply,
    Emergency,
    Return,
    Destruction
}

public enum ShipmentStatus
{
    Planned,
    Prepared,
    InTransit,
    Delivered,
    Delayed,
    Lost,
    Damaged,
    Returned
}

public enum ShipmentPriority
{
    Standard,
    Expedited,
    Emergency,
    Critical
}