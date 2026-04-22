namespace ClinicalControlTower.Models.Domain;

public class ManufacturingSite
{
    public int Id { get; set; }
    public string SiteCode { get; set; } = string.Empty;
    public string SiteName { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string Region { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public ManufacturingCapability Capabilities { get; set; }
    public int DailyCapacity { get; set; }
    public int CurrentUtilization { get; set; }
    public SiteOperationalStatus Status { get; set; }
    
    // Compliance and quality
    public string GmpCertification { get; set; } = string.Empty;
    public DateTime LastInspectionDate { get; set; }
    public DateTime NextInspectionDate { get; set; }
    public string QualityRating { get; set; } = string.Empty;
    
    // Supply chain metrics
    public TimeSpan AverageLeadTime { get; set; }
    public decimal OnTimeDeliveryRate { get; set; }
    public decimal QualityYieldRate { get; set; }
    
    // Navigation properties
    public ICollection<InventoryItem> ProducedItems { get; set; } = new List<InventoryItem>();
    public ICollection<ProductionPlan> ProductionPlans { get; set; } = new List<ProductionPlan>();
    public ICollection<Shipment> OutboundShipments { get; set; } = new List<Shipment>();
}

public enum ManufacturingCapability
{
    SmallMolecule,
    Biologics,
    CellTherapy,
    GeneTherapy,
    Vaccines,
    MedicalDevices
}

public enum SiteOperationalStatus
{
    Operational,
    MaintenanceMode,
    ReducedCapacity,
    Shutdown,
    UnderInvestigation
}