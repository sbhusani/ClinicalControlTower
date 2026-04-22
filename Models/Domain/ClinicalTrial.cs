namespace ClinicalControlTower.Models.Domain;

public class ClinicalTrial
{
    public int Id { get; set; }
    public string TrialNumber { get; set; } = string.Empty;
    public string StudyName { get; set; } = string.Empty;
    public string Phase { get; set; } = string.Empty;
    public string TherapeuticArea { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public TrialStatus Status { get; set; }
    public string SponsorCompany { get; set; } = string.Empty;
    
    // Navigation properties
    public ICollection<ClinicalSite> Sites { get; set; } = new List<ClinicalSite>();
    public ICollection<SupplyPlan> SupplyPlans { get; set; } = new List<SupplyPlan>();
    public ICollection<InventoryItem> Inventory { get; set; } = new List<InventoryItem>();
}

public enum TrialStatus
{
    Planning,
    Recruiting,
    Active,
    Suspended,
    Completed,
    Terminated
}