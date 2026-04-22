using Microsoft.AspNetCore.Mvc;

namespace ClinicalControlTower.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DemoController : ControllerBase
{
    private readonly ILogger<DemoController> _logger;

    public DemoController(ILogger<DemoController> logger)
    {
        _logger = logger;
    }

    [HttpGet("dashboard")]
    public ActionResult<object> GetDemoDashboard()
    {
        var dashboard = new
        {
            TotalActiveTrials = 5,
            TotalActiveSites = 23,
            TotalShipmentsInTransit = 12,
            CriticalInventoryAlerts = 3,
            GlobalInventoryValue = 2500000.00m,
            AverageDeliveryTime = 2.5m,
            OnTimeDeliveryRate = 94.2m,
            InventoryByRegion = new[]
            {
                new { Region = "North America", TotalItems = 1250, TotalValue = 1200000.00m, CriticalItems = 2 },
                new { Region = "Europe", TotalItems = 890, TotalValue = 850000.00m, CriticalItems = 1 },
                new { Region = "Asia Pacific", TotalItems = 650, TotalValue = 450000.00m, CriticalItems = 0 }
            },
            ShipmentStatusSummary = new[]
            {
                new { Status = "InTransit", Count = 12, Percentage = 48.0m },
                new { Status = "Delivered", Count = 10, Percentage = 40.0m },
                new { Status = "Delayed", Count = 3, Percentage = 12.0m }
            },
            SupplyRiskTrends = new[]
            {
                new { Date = DateTime.UtcNow.AddDays(-7), RiskLevel = "Low", Count = 15 },
                new { Date = DateTime.UtcNow.AddDays(-6), RiskLevel = "Medium", Count = 8 },
                new { Date = DateTime.UtcNow.AddDays(-5), RiskLevel = "High", Count = 3 },
                new { Date = DateTime.UtcNow.AddDays(-4), RiskLevel = "Critical", Count = 1 }
            }
        };

        return Ok(dashboard);
    }

    [HttpGet("alerts")]
    public ActionResult<object> GetDemoAlerts()
    {
        var alerts = new[]
        {
            new
            {
                Id = 1,
                AlertType = "Critical Inventory",
                Severity = "Critical",
                Description = "Critical stock level for ONX-2024-A at Memorial Cancer Center",
                AffectedEntity = "Site: SITE-001",
                CreatedDate = DateTime.UtcNow.AddHours(-2),
                IsResolved = false,
                RecommendedAction = "Immediate resupply required"
            },
            new
            {
                Id = 2,
                AlertType = "Temperature Excursion",
                Severity = "High",
                Description = "Temperature excursion detected for shipment SHP-2024-001",
                AffectedEntity = "Shipment: SHP-2024-001",
                CreatedDate = DateTime.UtcNow.AddHours(-1),
                IsResolved = false,
                RecommendedAction = "Contact carrier and assess product integrity"
            },
            new
            {
                Id = 3,
                AlertType = "Shipment Delay",
                Severity = "Medium",
                Description = "Shipment SHP-2024-002 is delayed by 6 hours",
                AffectedEntity = "Shipment: SHP-2024-002",
                CreatedDate = DateTime.UtcNow.AddMinutes(-30),
                IsResolved = false,
                RecommendedAction = "Notify destination site of delay"
            }
        };

        return Ok(alerts);
    }

    [HttpGet("shipments/tracking/{trackingNumber}")]
    public ActionResult<object> GetDemoTracking(string trackingNumber)
    {
        var tracking = new
        {
            ShipmentId = 1,
            ShipmentNumber = "SHP-2024-001",
            TrackingNumber = trackingNumber,
            Status = "InTransit",
            CurrentLocation = "Distribution Hub - Philadelphia",
            LastLocationUpdate = DateTime.UtcNow.AddHours(-2),
            CurrentTemperature = 5.2m,
            CurrentHumidity = 40.0m,
            HasTemperatureExcursion = false,
            PlannedDeliveryDate = DateTime.UtcNow.AddDays(1),
            PredictedDeliveryDate = DateTime.UtcNow.AddDays(1).AddHours(2),
            OriginLocation = "Boston Manufacturing Center",
            DestinationLocation = "Memorial Cancer Center",
            TrackingEvents = new[]
            {
                new
                {
                    Timestamp = DateTime.UtcNow.AddDays(-2),
                    Location = "Boston Manufacturing Center",
                    Event = "Shipped",
                    Description = "Package picked up and in transit"
                },
                new
                {
                    Timestamp = DateTime.UtcNow.AddHours(-8),
                    Location = "Boston Distribution Center",
                    Event = "In Transit",
                    Description = "Package departed facility"
                },
                new
                {
                    Timestamp = DateTime.UtcNow.AddHours(-2),
                    Location = "Distribution Hub - Philadelphia",
                    Event = "In Transit",
                    Description = "Package arrived at hub"
                }
            },
            EnvironmentalReadings = new[]
            {
                new
                {
                    Timestamp = DateTime.UtcNow.AddHours(-2),
                    Temperature = 5.2m,
                    Humidity = 40.0m,
                    IsWithinRange = true
                },
                new
                {
                    Timestamp = DateTime.UtcNow.AddHours(-4),
                    Temperature = 4.8m,
                    Humidity = 42.0m,
                    IsWithinRange = true
                }
            }
        };

        return Ok(tracking);
    }

    [HttpGet("inventory/critical")]
    public ActionResult<object> GetDemoCriticalInventory()
    {
        var criticalItems = new[]
        {
            new
            {
                Id = 1,
                ProductCode = "ONX-2024-A",
                ProductName = "Oncology Treatment Drug A",
                Quantity = 15,
                ExpiryDate = DateTime.UtcNow.AddMonths(16),
                Status = "Available",
                SupplyRisk = "Critical",
                CurrentLocation = "Site Pharmacy Refrigerator B",
                Temperature = 3.8m,
                Humidity = 42.0m,
                ClinicalSite = new { SiteName = "European Oncology Institute", SiteNumber = "SITE-002" },
                ClinicalTrial = new { TrialNumber = "CT-2024-001", StudyName = "Advanced Oncology Treatment Study" }
            },
            new
            {
                Id = 2,
                ProductCode = "ONX-2024-B",
                ProductName = "Oncology Treatment Drug B",
                Quantity = 8,
                ExpiryDate = DateTime.UtcNow.AddDays(45),
                Status = "Available",
                SupplyRisk = "High",
                CurrentLocation = "Site Pharmacy Refrigerator A",
                Temperature = 4.1m,
                Humidity = 38.0m,
                ClinicalSite = new { SiteName = "Memorial Cancer Center", SiteNumber = "SITE-001" },
                ClinicalTrial = new { TrialNumber = "CT-2024-001", StudyName = "Advanced Oncology Treatment Study" }
            }
        };

        return Ok(criticalItems);
    }

    [HttpGet("shipments/in-transit")]
    public ActionResult<object> GetDemoShipmentsInTransit()
    {
        var shipments = new[]
        {
            new
            {
                ShipmentId = 1,
                ShipmentNumber = "SHP-2024-001",
                TrackingNumber = "TRK-ABC123456",
                Status = "InTransit",
                CurrentLocation = "Distribution Hub - Philadelphia",
                LastLocationUpdate = DateTime.UtcNow.AddHours(-2),
                CurrentTemperature = 5.2m,
                CurrentHumidity = 40.0m,
                HasTemperatureExcursion = false,
                PlannedDeliveryDate = DateTime.UtcNow.AddDays(1),
                PredictedDeliveryDate = DateTime.UtcNow.AddDays(1).AddHours(2),
                OriginLocation = "Boston Manufacturing Center",
                DestinationLocation = "Memorial Cancer Center"
            },
            new
            {
                ShipmentId = 2,
                ShipmentNumber = "SHP-2024-002",
                TrackingNumber = "TRK-DEF789012",
                Status = "InTransit",
                CurrentLocation = "Frankfurt Distribution Center",
                LastLocationUpdate = DateTime.UtcNow.AddHours(-1),
                CurrentTemperature = 3.9m,
                CurrentHumidity = 45.0m,
                HasTemperatureExcursion = false,
                PlannedDeliveryDate = DateTime.UtcNow.AddHours(18),
                PredictedDeliveryDate = DateTime.UtcNow.AddDays(1),
                OriginLocation = "Frankfurt Production Facility",
                DestinationLocation = "European Oncology Institute"
            }
        };

        return Ok(shipments);
    }

    [HttpGet("analytics/performance")]
    public ActionResult<object> GetDemoPerformanceMetrics()
    {
        var metrics = new
        {
            OnTimeDeliveryRate = 94.2m,
            AverageLeadTime = 2.5m,
            InventoryTurnover = 8.3m,
            FillRate = 98.7m,
            CostPerShipment = 425.50m,
            TotalShipments = 156,
            DelayedShipments = 9,
            QualityIncidentRate = 0.8m
        };

        return Ok(metrics);
    }
}