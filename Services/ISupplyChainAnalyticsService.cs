using ClinicalControlTower.Models.Domain;

namespace ClinicalControlTower.Services;

public interface ISupplyChainAnalyticsService
{
    Task<SupplyChainDashboard> GetDashboardDataAsync();
    Task<List<SupplyRiskAlert>> GetSupplyRiskAlertsAsync();
    Task<InventoryForecast> PredictInventoryDepletionAsync(int clinicalSiteId, string productCode);
    Task<ShipmentDelayPrediction> PredictShipmentDelayAsync(int shipmentId);
    Task<List<SupplyOptimizationRecommendation>> GetSupplyOptimizationRecommendationsAsync(int clinicalTrialId);
    Task<ProductionCapacityAnalysis> AnalyzeProductionCapacityAsync(int manufacturingSiteId);
    Task<List<InventoryItem>> GetCriticalInventoryItemsAsync();
    Task<SupplyChainPerformanceMetrics> GetPerformanceMetricsAsync(DateTime startDate, DateTime endDate);
}

public class SupplyChainDashboard
{
    public int TotalActiveTrials { get; set; }
    public int TotalActiveSites { get; set; }
    public int TotalShipmentsInTransit { get; set; }
    public int CriticalInventoryAlerts { get; set; }
    public decimal GlobalInventoryValue { get; set; }
    public decimal AverageDeliveryTime { get; set; }
    public decimal OnTimeDeliveryRate { get; set; }
    public List<InventoryByRegion> InventoryByRegion { get; set; } = new();
    public List<ShipmentStatusSummary> ShipmentStatusSummary { get; set; } = new();
    public List<SupplyRiskTrend> SupplyRiskTrends { get; set; } = new();
}

public class InventoryByRegion
{
    public string Region { get; set; } = string.Empty;
    public int TotalItems { get; set; }
    public decimal TotalValue { get; set; }
    public int CriticalItems { get; set; }
}

public class ShipmentStatusSummary
{
    public ShipmentStatus Status { get; set; }
    public int Count { get; set; }
    public decimal Percentage { get; set; }
}

public class SupplyRiskTrend
{
    public DateTime Date { get; set; }
    public RiskLevel RiskLevel { get; set; }
    public int Count { get; set; }
}

public class SupplyRiskAlert
{
    public int Id { get; set; }
    public string AlertType { get; set; } = string.Empty;
    public RiskLevel Severity { get; set; }
    public string Description { get; set; } = string.Empty;
    public string AffectedEntity { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; }
    public bool IsResolved { get; set; }
    public string RecommendedAction { get; set; } = string.Empty;
}

public class InventoryForecast
{
    public string ProductCode { get; set; } = string.Empty;
    public int CurrentStock { get; set; }
    public DateTime? PredictedStockoutDate { get; set; }
    public int DaysUntilStockout { get; set; }
    public int RecommendedReorderQuantity { get; set; }
    public DateTime RecommendedReorderDate { get; set; }
    public RiskLevel StockoutRisk { get; set; }
    public List<ForecastDataPoint> ForecastData { get; set; } = new();
}

public class ForecastDataPoint
{
    public DateTime Date { get; set; }
    public int PredictedStock { get; set; }
    public int PredictedDemand { get; set; }
}

public class ShipmentDelayPrediction
{
    public int ShipmentId { get; set; }
    public DateTime OriginalDeliveryDate { get; set; }
    public DateTime PredictedDeliveryDate { get; set; }
    public int DelayDays { get; set; }
    public RiskLevel DelayRisk { get; set; }
    public List<string> RiskFactors { get; set; } = new();
    public string RecommendedAction { get; set; } = string.Empty;
}

public class SupplyOptimizationRecommendation
{
    public string RecommendationType { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal PotentialSavings { get; set; }
    public int ImpactScore { get; set; }
    public string Implementation { get; set; } = string.Empty;
}

public class ProductionCapacityAnalysis
{
    public int ManufacturingSiteId { get; set; }
    public string SiteName { get; set; } = string.Empty;
    public int CurrentCapacity { get; set; }
    public int MaxCapacity { get; set; }
    public decimal UtilizationRate { get; set; }
    public List<CapacityForecast> CapacityForecast { get; set; } = new();
    public List<string> BottleneckFactors { get; set; } = new();
}

public class CapacityForecast
{
    public DateTime Date { get; set; }
    public int PredictedDemand { get; set; }
    public int AvailableCapacity { get; set; }
    public bool IsOverCapacity { get; set; }
}

public class SupplyChainPerformanceMetrics
{
    public decimal OnTimeDeliveryRate { get; set; }
    public decimal AverageLeadTime { get; set; }
    public decimal InventoryTurnover { get; set; }
    public decimal FillRate { get; set; }
    public decimal CostPerShipment { get; set; }
    public int TotalShipments { get; set; }
    public int DelayedShipments { get; set; }
    public decimal QualityIncidentRate { get; set; }
}