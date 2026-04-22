namespace ClinicalControlTower.Models.Domain;

public class SupplyPlan
{
    public int Id { get; set; }
    public string PlanName { get; set; } = string.Empty;
    public string ProductCode { get; set; } = string.Empty;
    public int ClinicalTrialId { get; set; }
    public DateTime PlanStartDate { get; set; }
    public DateTime PlanEndDate { get; set; }
    public SupplyPlanStatus Status { get; set; }
    
    // Demand forecasting
    public int TotalPatientForecast { get; set; }
    public int CurrentPatientCount { get; set; }
    public decimal DosesPerPatient { get; set; }
    public decimal SafetyStock { get; set; }
    public decimal WastageRate { get; set; }
    
    // Supply parameters
    public TimeSpan ManufacturingLeadTime { get; set; }
    public TimeSpan DistributionLeadTime { get; set; }
    public int MinimumOrderQuantity { get; set; }
    public int MaximumOrderQuantity { get; set; }
    public TimeSpan ShelfLife { get; set; }
    
    // Analytics and predictions
    public DateTime? NextSupplyDate { get; set; }
    public int? PredictedShortfall { get; set; }
    public DateTime? PredictedStockoutDate { get; set; }
    public RiskLevel SupplyRisk { get; set; }
    public string RiskMitigationPlan { get; set; } = string.Empty;
    
    // Navigation properties
    public ClinicalTrial ClinicalTrial { get; set; } = null!;
    public ICollection<SupplyPlanItem> PlanItems { get; set; } = new List<SupplyPlanItem>();
}

public class SupplyPlanItem
{
    public int Id { get; set; }
    public int SupplyPlanId { get; set; }
    public int ClinicalSiteId { get; set; }
    public DateTime PlannedDeliveryDate { get; set; }
    public int PlannedQuantity { get; set; }
    public int? ActualQuantity { get; set; }
    public DateTime? ActualDeliveryDate { get; set; }
    public SupplyItemStatus Status { get; set; }
    
    public SupplyPlan SupplyPlan { get; set; } = null!;
    public ClinicalSite ClinicalSite { get; set; } = null!;
}

public class SupplyRequest
{
    public int Id { get; set; }
    public string RequestNumber { get; set; } = string.Empty;
    public int ClinicalSiteId { get; set; }
    public string ProductCode { get; set; } = string.Empty;
    public int RequestedQuantity { get; set; }
    public DateTime RequestDate { get; set; }
    public DateTime RequiredDate { get; set; }
    public SupplyRequestPriority Priority { get; set; }
    public SupplyRequestStatus Status { get; set; }
    public string Justification { get; set; } = string.Empty;
    public string RequestedBy { get; set; } = string.Empty;
    
    public ClinicalSite ClinicalSite { get; set; } = null!;
}

public enum SupplyPlanStatus
{
    Draft,
    Active,
    OnHold,
    Completed,
    Cancelled
}

public enum SupplyItemStatus
{
    Planned,
    Approved,
    InProduction,
    Shipped,
    Delivered,
    Delayed,
    Cancelled
}

public enum SupplyRequestPriority
{
    Standard,
    Urgent,
    Emergency
}

public enum SupplyRequestStatus
{
    Submitted,
    UnderReview,
    Approved,
    Rejected,
    Fulfilled,
    Cancelled
}