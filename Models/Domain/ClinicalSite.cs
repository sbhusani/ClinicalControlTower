namespace ClinicalControlTower.Models.Domain;

public class ClinicalSite
{
    public int Id { get; set; }
    public string SiteNumber { get; set; } = string.Empty;
    public string SiteName { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string Region { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string PrincipalInvestigator { get; set; } = string.Empty;
    public string ContactEmail { get; set; } = string.Empty;
    public string ContactPhone { get; set; } = string.Empty;
    public SiteStatus Status { get; set; }
    public DateTime ActivationDate { get; set; }
    public int? MaxPatientCapacity { get; set; }
    public int CurrentPatientCount { get; set; }
    
    // Supply chain specific properties
    public string DepotAssignment { get; set; } = string.Empty;
    public TimeSpan StandardDeliveryTime { get; set; }
    public bool RequiresSpecialHandling { get; set; }
    public string StorageConditions { get; set; } = string.Empty;
    
    // Navigation properties
    public int ClinicalTrialId { get; set; }
    public ClinicalTrial ClinicalTrial { get; set; } = null!;
    public ICollection<InventoryItem> Inventory { get; set; } = new List<InventoryItem>();
    public ICollection<Shipment> InboundShipments { get; set; } = new List<Shipment>();
    public ICollection<SupplyRequest> SupplyRequests { get; set; } = new List<SupplyRequest>();
}

public enum SiteStatus
{
    Planned,
    Initiated,
    Active,
    Suspended,
    Closed
}