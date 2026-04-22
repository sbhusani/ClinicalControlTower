using Microsoft.AspNetCore.Mvc;
using ClinicalControlTower.Services;
using ClinicalControlTower.Models.Domain;

namespace ClinicalControlTower.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SupplyChainController : ControllerBase
{
    private readonly ISupplyChainAnalyticsService _analyticsService;
    private readonly IRealTimeTrackingService _trackingService;
    private readonly ILogger<SupplyChainController> _logger;

    public SupplyChainController(
        ISupplyChainAnalyticsService analyticsService,
        IRealTimeTrackingService trackingService,
        ILogger<SupplyChainController> logger)
    {
        _analyticsService = analyticsService;
        _trackingService = trackingService;
        _logger = logger;
    }

    [HttpGet("dashboard")]
    public async Task<ActionResult<SupplyChainDashboard>> GetDashboard()
    {
        try
        {
            var dashboard = await _analyticsService.GetDashboardDataAsync();
            return Ok(dashboard);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving dashboard data");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("alerts")]
    public async Task<ActionResult<List<SupplyRiskAlert>>> GetSupplyRiskAlerts()
    {
        try
        {
            var alerts = await _analyticsService.GetSupplyRiskAlertsAsync();
            return Ok(alerts);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving supply risk alerts");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("inventory/forecast")]
    public async Task<ActionResult<InventoryForecast>> GetInventoryForecast(
        [FromQuery] int clinicalSiteId, 
        [FromQuery] string productCode)
    {
        try
        {
            var forecast = await _analyticsService.PredictInventoryDepletionAsync(clinicalSiteId, productCode);
            return Ok(forecast);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating inventory forecast for site {SiteId}, product {ProductCode}", 
                clinicalSiteId, productCode);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("inventory/critical")]
    public async Task<ActionResult<List<InventoryItem>>> GetCriticalInventory()
    {
        try
        {
            var criticalItems = await _analyticsService.GetCriticalInventoryItemsAsync();
            return Ok(criticalItems);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving critical inventory items");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("shipments/tracking/{trackingNumber}")]
    public async Task<ActionResult<ShipmentTrackingInfo>> GetShipmentTracking(string trackingNumber)
    {
        try
        {
            var trackingInfo = await _trackingService.GetShipmentTrackingAsync(trackingNumber);
            return Ok(trackingInfo);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving tracking info for shipment {TrackingNumber}", trackingNumber);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("shipments/in-transit")]
    public async Task<ActionResult<List<ShipmentTrackingInfo>>> GetShipmentsInTransit()
    {
        try
        {
            var shipments = await _trackingService.GetShipmentsInTransitAsync();
            return Ok(shipments);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving shipments in transit");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("shipments/alerts")]
    public async Task<ActionResult<List<ShipmentAlert>>> GetShipmentAlerts()
    {
        try
        {
            var alerts = await _trackingService.GetActiveShipmentAlertsAsync();
            return Ok(alerts);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving shipment alerts");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpPost("shipments/{shipmentId}/location")]
    public async Task<IActionResult> UpdateShipmentLocation(
        int shipmentId, 
        [FromBody] LocationUpdateRequest request)
    {
        try
        {
            await _trackingService.UpdateShipmentLocationAsync(
                shipmentId, 
                request.Location, 
                request.Temperature, 
                request.Humidity);
            
            return Ok();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating location for shipment {ShipmentId}", shipmentId);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("inventory/snapshot/{clinicalSiteId}")]
    public async Task<ActionResult<InventorySnapshot>> GetInventorySnapshot(int clinicalSiteId)
    {
        try
        {
            var snapshot = await _trackingService.GetRealTimeInventoryAsync(clinicalSiteId);
            return Ok(snapshot);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving inventory snapshot for site {SiteId}", clinicalSiteId);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("analytics/optimization/{clinicalTrialId}")]
    public async Task<ActionResult<List<SupplyOptimizationRecommendation>>> GetOptimizationRecommendations(int clinicalTrialId)
    {
        try
        {
            var recommendations = await _analyticsService.GetSupplyOptimizationRecommendationsAsync(clinicalTrialId);
            return Ok(recommendations);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving optimization recommendations for trial {TrialId}", clinicalTrialId);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("analytics/performance")]
    public async Task<ActionResult<SupplyChainPerformanceMetrics>> GetPerformanceMetrics(
        [FromQuery] DateTime startDate, 
        [FromQuery] DateTime endDate)
    {
        try
        {
            var metrics = await _analyticsService.GetPerformanceMetricsAsync(startDate, endDate);
            return Ok(metrics);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving performance metrics");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpPost("iot/sensor-data")]
    public async Task<IActionResult> ProcessSensorData([FromBody] IoTSensorReading reading)
    {
        try
        {
            await _trackingService.ProcessIoTSensorDataAsync(reading);
            return Ok();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing IoT sensor data");
            return StatusCode(500, "Internal server error");
        }
    }
}

public class LocationUpdateRequest
{
    public string Location { get; set; } = string.Empty;
    public decimal? Temperature { get; set; }
    public decimal? Humidity { get; set; }
}