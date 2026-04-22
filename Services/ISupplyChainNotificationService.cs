namespace ClinicalControlTower.Services;

public interface ISupplyChainNotificationService
{
    Task NotifyInventoryUpdate(int clinicalSiteId, string productCode, int newQuantity);
    Task NotifyShipmentStatusUpdate(int shipmentId, string status, string location);
    Task NotifySupplyAlert(int clinicalTrialId, string alertType, string message);
    Task NotifyTemperatureExcursion(int shipmentId, decimal temperature, decimal threshold);
}