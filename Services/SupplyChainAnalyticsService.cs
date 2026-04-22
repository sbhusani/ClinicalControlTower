using Microsoft.EntityFrameworkCore;
using ClinicalControlTower.Data;
using ClinicalControlTower.Models.Domain;

namespace ClinicalControlTower.Services;

public class SupplyChainAnalyticsService : ISupplyChainAnalyticsService
{
    private readonly ClinicalControlTowerContext _context;
    private readonly ILogger<SupplyChainAnalyticsService> _logger;

    public SupplyChainAnalyticsService(
        ClinicalControlTowerContext context,
        ILogger<SupplyChainAnalyticsService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<SupplyChainDashboard> GetDashboardDataAsync()
    {
        var dashboard = new SupplyChainDashboard
        {
            TotalActiveTrials = await _context.ClinicalTrials
                .CountAsync(ct => ct.Status == TrialStatus.Active),
            
            TotalActiveSites = await _context.ClinicalSites
                .CountAsync(cs => cs.Status == SiteStatus.Active),
            
            TotalShipmentsInTransit = await _context.Shipments
                .CountAsync(s => s.Status == ShipmentStatus.InTransit),
            
            CriticalInventoryAlerts = await _context.InventoryItems
                .CountAsync(ii => ii.SupplyRisk == RiskLevel.Critical || ii.SupplyRisk == RiskLevel.High)
        };

        // Calculate inventory by region
        dashboard.InventoryByRegion = await _context.ClinicalSites
            .GroupBy(cs => cs.Region)
            .Select(g => new InventoryByRegion
            {
                Region = g.Key,
                TotalItems = g.SelectMany(cs => cs.Inventory).Count(),
                CriticalItems = g.SelectMany(cs => cs.Inventory)
                    .Count(ii => ii.SupplyRisk == RiskLevel.Critical || ii.SupplyRisk == RiskLevel.High)
            })
            .ToListAsync();

        // Calculate shipment status summary
        dashboard.ShipmentStatusSummary = await _context.Shipments
            .GroupBy(s => s.Status)
            .Select(g => new ShipmentStatusSummary
            {
                Status = g.Key,
                Count = g.Count()
            })
            .ToListAsync();

        var totalShipments = dashboard.ShipmentStatusSummary.Sum(s => s.Count);
        foreach (var summary in dashboard.ShipmentStatusSummary)
        {
            summary.Percentage = totalShipments > 0 ? (decimal)summary.Count / totalShipments * 100 : 0;
        }

        return dashboard;
    }

    public async Task<List<SupplyRiskAlert>> GetSupplyRiskAlertsAsync()
    {
        var alerts = new List<SupplyRiskAlert>();

        // Critical inventory alerts
        var criticalInventory = await _context.InventoryItems
            .Where(ii => ii.SupplyRisk == RiskLevel.Critical)
            .Include(ii => ii.ClinicalSite)
            .ToListAsync();

        foreach (var item in criticalInventory)
        {
            alerts.Add(new SupplyRiskAlert
            {
                AlertType = "Critical Inventory",
                Severity = RiskLevel.Critical,
                Description = $"Critical stock level for {item.ProductName} at {item.ClinicalSite?.SiteName}",
                AffectedEntity = $"Site: {item.ClinicalSite?.SiteNumber}",
                CreatedDate = DateTime.UtcNow,
                RecommendedAction = "Immediate resupply required"
            });
        }

        // Delayed shipments
        var delayedShipments = await _context.Shipments
            .Where(s => s.Status == ShipmentStatus.Delayed || 
                       (s.Status == ShipmentStatus.InTransit && s.PlannedDeliveryDate < DateTime.UtcNow))
            .ToListAsync();

        foreach (var shipment in delayedShipments)
        {
            alerts.Add(new SupplyRiskAlert
            {
                AlertType = "Shipment Delay",
                Severity = RiskLevel.High,
                Description = $"Shipment {shipment.ShipmentNumber} is delayed",
                AffectedEntity = $"Shipment: {shipment.ShipmentNumber}",
                CreatedDate = DateTime.UtcNow,
                RecommendedAction = "Contact carrier and notify destination site"
            });
        }

        return alerts;
    }

    public async Task<InventoryForecast> PredictInventoryDepletionAsync(int clinicalSiteId, string productCode)
    {
        var currentInventory = await _context.InventoryItems
            .Where(ii => ii.ClinicalSiteId == clinicalSiteId && 
                        ii.ProductCode == productCode && 
                        ii.Status == InventoryStatus.Available)
            .SumAsync(ii => ii.Quantity);

        // Simple consumption rate calculation (in a real system, this would use ML models)
        var historicalConsumption = await CalculateAverageConsumptionRate(clinicalSiteId, productCode);
        
        var forecast = new InventoryForecast
        {
            ProductCode = productCode,
            CurrentStock = currentInventory,
            StockoutRisk = currentInventory < 10 ? RiskLevel.Critical : 
                          currentInventory < 50 ? RiskLevel.High : RiskLevel.Low
        };

        if (historicalConsumption > 0)
        {
            var daysUntilStockout = (int)(currentInventory / historicalConsumption);
            forecast.DaysUntilStockout = daysUntilStockout;
            forecast.PredictedStockoutDate = DateTime.UtcNow.AddDays(daysUntilStockout);
            forecast.RecommendedReorderDate = DateTime.UtcNow.AddDays(daysUntilStockout - 14); // 2 weeks buffer
            forecast.RecommendedReorderQuantity = (int)(historicalConsumption * 30); // 30 days supply
        }

        return forecast;
    }

    public async Task<ShipmentDelayPrediction> PredictShipmentDelayAsync(int shipmentId)
    {
        var shipment = await _context.Shipments
            .FirstOrDefaultAsync(s => s.Id == shipmentId);

        if (shipment == null)
            throw new ArgumentException("Shipment not found");

        var prediction = new ShipmentDelayPrediction
        {
            ShipmentId = shipmentId,
            OriginalDeliveryDate = shipment.PlannedDeliveryDate,
            PredictedDeliveryDate = shipment.PredictedDeliveryDate ?? shipment.PlannedDeliveryDate
        };

        prediction.DelayDays = (int)(prediction.PredictedDeliveryDate - prediction.OriginalDeliveryDate).TotalDays;
        
        // Simple risk assessment (in production, this would use ML models)
        if (shipment.TemperatureExcursion)
            prediction.RiskFactors.Add("Temperature excursion detected");
        
        if (shipment.Priority == ShipmentPriority.Emergency)
            prediction.RiskFactors.Add("Emergency shipment - high visibility");

        prediction.DelayRisk = prediction.DelayDays > 2 ? RiskLevel.High : 
                              prediction.DelayDays > 0 ? RiskLevel.Medium : RiskLevel.Low;

        return prediction;
    }

    public async Task<List<SupplyOptimizationRecommendation>> GetSupplyOptimizationRecommendationsAsync(int clinicalTrialId)
    {
        var recommendations = new List<SupplyOptimizationRecommendation>();

        // Analyze inventory levels across sites
        var siteInventory = await _context.ClinicalSites
            .Where(cs => cs.ClinicalTrialId == clinicalTrialId)
            .Include(cs => cs.Inventory)
            .ToListAsync();

        // Look for redistribution opportunities
        var productGroups = siteInventory
            .SelectMany(s => s.Inventory)
            .GroupBy(i => i.ProductCode);

        foreach (var group in productGroups)
        {
            var overStockedSites = group.Where(i => i.Quantity > 100).ToList();
            var underStockedSites = group.Where(i => i.Quantity < 20).ToList();

            if (overStockedSites.Any() && underStockedSites.Any())
            {
                recommendations.Add(new SupplyOptimizationRecommendation
                {
                    RecommendationType = "Inventory Redistribution",
                    Description = $"Redistribute {group.Key} from overstocked to understocked sites",
                    PotentialSavings = 5000, // Estimated savings
                    ImpactScore = 8,
                    Implementation = "Coordinate inter-site transfers"
                });
            }
        }

        return recommendations;
    }

    public async Task<ProductionCapacityAnalysis> AnalyzeProductionCapacityAsync(int manufacturingSiteId)
    {
        var site = await _context.ManufacturingSites
            .Include(ms => ms.ProductionPlans)
            .FirstOrDefaultAsync(ms => ms.Id == manufacturingSiteId);

        if (site == null)
            throw new ArgumentException("Manufacturing site not found");

        var analysis = new ProductionCapacityAnalysis
        {
            ManufacturingSiteId = manufacturingSiteId,
            SiteName = site.SiteName,
            CurrentCapacity = site.CurrentUtilization,
            MaxCapacity = site.DailyCapacity,
            UtilizationRate = site.DailyCapacity > 0 ? (decimal)site.CurrentUtilization / site.DailyCapacity : 0
        };

        // Analyze upcoming production plans
        var upcomingPlans = site.ProductionPlans
            .Where(pp => pp.PlannedStartDate >= DateTime.UtcNow && pp.Status == ProductionStatus.Scheduled)
            .OrderBy(pp => pp.PlannedStartDate)
            .ToList();

        foreach (var plan in upcomingPlans.Take(30)) // Next 30 plans
        {
            analysis.CapacityForecast.Add(new CapacityForecast
            {
                Date = plan.PlannedStartDate,
                PredictedDemand = plan.PlannedQuantity,
                AvailableCapacity = site.DailyCapacity,
                IsOverCapacity = plan.PlannedQuantity > site.DailyCapacity
            });
        }

        return analysis;
    }

    public async Task<List<InventoryItem>> GetCriticalInventoryItemsAsync()
    {
        return await _context.InventoryItems
            .Where(ii => ii.SupplyRisk == RiskLevel.Critical || 
                        ii.ExpiryDate <= DateTime.UtcNow.AddDays(30) ||
                        ii.Quantity <= ii.ReorderPoint)
            .Include(ii => ii.ClinicalSite)
            .Include(ii => ii.ClinicalTrial)
            .OrderByDescending(ii => ii.SupplyRisk)
            .ThenBy(ii => ii.ExpiryDate)
            .ToListAsync();
    }

    public async Task<SupplyChainPerformanceMetrics> GetPerformanceMetricsAsync(DateTime startDate, DateTime endDate)
    {
        var shipments = await _context.Shipments
            .Where(s => s.ActualDeliveryDate >= startDate && s.ActualDeliveryDate <= endDate)
            .ToListAsync();

        var onTimeShipments = shipments.Count(s => s.ActualDeliveryDate <= s.PlannedDeliveryDate);
        var totalShipments = shipments.Count;

        var metrics = new SupplyChainPerformanceMetrics
        {
            TotalShipments = totalShipments,
            DelayedShipments = totalShipments - onTimeShipments,
            OnTimeDeliveryRate = totalShipments > 0 ? (decimal)onTimeShipments / totalShipments * 100 : 0
        };

        if (shipments.Any())
        {
            var leadTimes = shipments
                .Where(s => s.ActualDeliveryDate.HasValue && s.ActualShipDate.HasValue)
                .Select(s => (s.ActualDeliveryDate!.Value - s.ActualShipDate!.Value).TotalDays);

            metrics.AverageLeadTime = (decimal)leadTimes.Average();
            metrics.CostPerShipment = shipments.Average(s => s.ShippingCost);
        }

        return metrics;
    }

    private async Task<decimal> CalculateAverageConsumptionRate(int clinicalSiteId, string productCode)
    {
        // This is a simplified calculation - in production, you'd analyze historical dispensing data
        var site = await _context.ClinicalSites
            .FirstOrDefaultAsync(cs => cs.Id == clinicalSiteId);

        if (site == null) return 0;

        // Estimate based on patient count and typical dosing
        return site.CurrentPatientCount * 0.5m; // Assuming 0.5 units per patient per day
    }
}