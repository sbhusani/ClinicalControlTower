namespace ClinicalControlTower.Models.Domain;

public class ProductionPlan
{
    public int Id { get; set; }
    public string PlanNumber { get; set; } = string.Empty;
    public string ProductCode { get; set; } = string.Empty;
    public int ManufacturingSiteId { get; set; }
    public DateTime PlannedStartDate { get; set; }
    public DateTime PlannedEndDate { get; set; }
    public DateTime? ActualStartDate { get; set; }
    public DateTime? ActualEndDate { get; set; }
    public int PlannedQuantity { get; set; }
    public int? ActualQuantity { get; set; }
    public ProductionStatus Status { get; set; }
    public ProductionPriority Priority { get; set; }
    
    // Resource requirements
    public string RequiredEquipment { get; set; } = string.Empty;
    public string RequiredMaterials { get; set; } = string.Empty;
    public int RequiredPersonnel { get; set; }
    public decimal EstimatedCost { get; set; }
    
    // Quality and compliance
    public string QualitySpecifications { get; set; } = string.Empty;
    public string RegulatoryRequirements { get; set; } = string.Empty;
    public bool GmpCompliant { get; set; }
    
    // Progress tracking
    public decimal PercentComplete { get; set; }
    public string CurrentPhase { get; set; } = string.Empty;
    public DateTime? LastUpdateDate { get; set; }
    public string Notes { get; set; } = string.Empty;
    
    // Predictive analytics
    public DateTime? PredictedCompletionDate { get; set; }
    public RiskLevel ProductionRisk { get; set; }
    public string RiskFactors { get; set; } = string.Empty;
    
    // Navigation properties
    public ManufacturingSite ManufacturingSite { get; set; } = null!;
    public ICollection<ProductionBatch> Batches { get; set; } = new List<ProductionBatch>();
}

public class ProductionBatch
{
    public int Id { get; set; }
    public int ProductionPlanId { get; set; }
    public string BatchNumber { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public int Quantity { get; set; }
    public BatchStatus Status { get; set; }
    public decimal YieldRate { get; set; }
    public string QualityResults { get; set; } = string.Empty;
    public bool PassedQc { get; set; }
    public DateTime? ReleaseDate { get; set; }
    
    public ProductionPlan ProductionPlan { get; set; } = null!;
}

public enum ProductionStatus
{
    Planned,
    Scheduled,
    InProgress,
    QualityControl,
    Completed,
    OnHold,
    Cancelled,
    Failed
}

public enum ProductionPriority
{
    Standard,
    High,
    Critical,
    Emergency
}

public enum BatchStatus
{
    Planned,
    InProgress,
    QualityTesting,
    Approved,
    Rejected,
    Released,
    Quarantined
}