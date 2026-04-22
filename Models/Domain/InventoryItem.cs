namespace ClinicalControlTower.Models.Domain;

public class InventoryItem
{
    public int Id { get; set; }
    public string ProductCode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string BatchNumber { get; set; } = string.Empty;
    public string SerialNumber { get; set; } = string.Empty;
    public DateTime ExpiryDate { get; set; }
    public DateTime ManufactureDate { get; set; }
    public int Quantity { get; set; }
    public string Unit { get; set; } = string.Empty;
    public InventoryStatus Status { get; set; }
    public string StorageCondition { get; set; } = string.Empty;
    public decimal Temperature { get; set; }
    public decimal Humidity { get; set; }
    
    // Location tracking
    public string CurrentLocation { get; set; } = string.Empty;
    public LocationType LocationType { get; set; }
    public DateTime LastMovementDate { get; set; }
    
    // Supply chain tracking
    public string SupplierName { get; set; } = string.Empty;
    public DateTime ReceivedDate { get; set; }
    public string QualityStatus { get; set; } = string.Empty;
    public bool IsQuarantined { get; set; }
    public string QuarantineReason { get; set; } = string.Empty;
    
    // Predictive analytics fields
    public DateTime? PredictedDepletionDate { get; set; }
    public int? ReorderPoint { get; set; }
    public RiskLevel SupplyRisk { get; set; }
    
    // Navigation properties
    public int? ClinicalTrialId { get; set; }
    public ClinicalTrial? ClinicalTrial { get; set; }
    public int? ClinicalSiteId { get; set; }
    public ClinicalSite? ClinicalSite { get; set; }
    public int? ManufacturingSiteId { get; set; }
    public ManufacturingSite? ManufacturingSite { get; set; }
}

public enum InventoryStatus
{
    Available,
    Reserved,
    InTransit,
    Quarantined,
    Expired,
    Dispensed,
    Destroyed
}

public enum LocationType
{
    ManufacturingSite,
    DistributionCenter,
    ClinicalSite,
    InTransit,
    Quarantine
}

public enum RiskLevel
{
    Low,
    Medium,
    High,
    Critical
}