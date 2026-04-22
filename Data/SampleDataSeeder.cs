using ClinicalControlTower.Models.Domain;

namespace ClinicalControlTower.Data;

public static class SampleDataSeeder
{
    public static async Task SeedAsync(ClinicalControlTowerContext context)
    {
        if (context.ClinicalTrials.Any())
            return; // Data already seeded

        // Create sample clinical trial
        var trial = new ClinicalTrial
        {
            TrialNumber = "CT-2024-001",
            StudyName = "Advanced Oncology Treatment Study",
            Phase = "Phase III",
            TherapeuticArea = "Oncology",
            StartDate = DateTime.UtcNow.AddMonths(-6),
            Status = TrialStatus.Active,
            SponsorCompany = "Global Pharma Inc."
        };

        context.ClinicalTrials.Add(trial);
        await context.SaveChangesAsync();

        // Create manufacturing sites
        var manufacturingSites = new List<ManufacturingSite>
        {
            new ManufacturingSite
            {
                SiteCode = "MFG-US-001",
                SiteName = "Boston Manufacturing Center",
                Country = "United States",
                Region = "North America",
                Address = "123 Pharma Way, Boston, MA",
                Capabilities = ManufacturingCapability.Biologics,
                DailyCapacity = 1000,
                CurrentUtilization = 750,
                Status = SiteOperationalStatus.Operational,
                GmpCertification = "FDA-GMP-2024",
                LastInspectionDate = DateTime.UtcNow.AddMonths(-3),
                NextInspectionDate = DateTime.UtcNow.AddMonths(9),
                QualityRating = "A+",
                AverageLeadTime = TimeSpan.FromDays(14),
                OnTimeDeliveryRate = 0.95m,
                QualityYieldRate = 0.98m
            },
            new ManufacturingSite
            {
                SiteCode = "MFG-EU-001",
                SiteName = "Frankfurt Production Facility",
                Country = "Germany",
                Region = "Europe",
                Address = "456 Industrie Str, Frankfurt, Germany",
                Capabilities = ManufacturingCapability.SmallMolecule,
                DailyCapacity = 800,
                CurrentUtilization = 600,
                Status = SiteOperationalStatus.Operational,
                GmpCertification = "EMA-GMP-2024",
                LastInspectionDate = DateTime.UtcNow.AddMonths(-2),
                NextInspectionDate = DateTime.UtcNow.AddMonths(10),
                QualityRating = "A",
                AverageLeadTime = TimeSpan.FromDays(12),
                OnTimeDeliveryRate = 0.92m,
                QualityYieldRate = 0.96m
            }
        };

        context.ManufacturingSites.AddRange(manufacturingSites);
        await context.SaveChangesAsync();

        // Create clinical sites
        var clinicalSites = new List<ClinicalSite>
        {
            new ClinicalSite
            {
                ClinicalTrialId = trial.Id,
                SiteNumber = "SITE-001",
                SiteName = "Memorial Cancer Center",
                Country = "United States",
                Region = "North America",
                City = "New York",
                Address = "789 Medical Plaza, New York, NY",
                PrincipalInvestigator = "Dr. Sarah Johnson",
                ContactEmail = "s.johnson@memorial.org",
                ContactPhone = "+1-555-0123",
                Status = SiteStatus.Active,
                ActivationDate = DateTime.UtcNow.AddMonths(-4),
                MaxPatientCapacity = 50,
                CurrentPatientCount = 35,
                DepotAssignment = "US-EAST-DEPOT",
                StandardDeliveryTime = TimeSpan.FromDays(2),
                RequiresSpecialHandling = true,
                StorageConditions = "2-8°C, Protected from light"
            },
            new ClinicalSite
            {
                ClinicalTrialId = trial.Id,
                SiteNumber = "SITE-002",
                SiteName = "European Oncology Institute",
                Country = "Germany",
                Region = "Europe",
                City = "Berlin",
                Address = "321 Klinik Strasse, Berlin, Germany",
                PrincipalInvestigator = "Dr. Hans Mueller",
                ContactEmail = "h.mueller@eoi.de",
                ContactPhone = "+49-30-555-0456",
                Status = SiteStatus.Active,
                ActivationDate = DateTime.UtcNow.AddMonths(-3),
                MaxPatientCapacity = 40,
                CurrentPatientCount = 28,
                DepotAssignment = "EU-CENTRAL-DEPOT",
                StandardDeliveryTime = TimeSpan.FromDays(1),
                RequiresSpecialHandling = true,
                StorageConditions = "2-8°C, Protected from light"
            }
        };

        context.ClinicalSites.AddRange(clinicalSites);
        await context.SaveChangesAsync();

        // Create sample inventory items
        var inventoryItems = new List<InventoryItem>
        {
            new InventoryItem
            {
                ProductCode = "ONX-2024-A",
                ProductName = "Oncology Treatment Drug A",
                BatchNumber = "BTH-001-2024",
                SerialNumber = "SN-001-001",
                ExpiryDate = DateTime.UtcNow.AddMonths(18),
                ManufactureDate = DateTime.UtcNow.AddMonths(-6),
                Quantity = 45,
                Unit = "vials",
                Status = InventoryStatus.Available,
                StorageCondition = "2-8°C",
                Temperature = 4.2m,
                Humidity = 45.0m,
                CurrentLocation = "Site Pharmacy Refrigerator A",
                LocationType = LocationType.ClinicalSite,
                LastMovementDate = DateTime.UtcNow.AddDays(-5),
                SupplierName = "Global Pharma Inc.",
                ReceivedDate = DateTime.UtcNow.AddDays(-10),
                QualityStatus = "Approved",
                IsQuarantined = false,
                PredictedDepletionDate = DateTime.UtcNow.AddDays(25),
                ReorderPoint = 20,
                SupplyRisk = RiskLevel.Medium,
                ClinicalTrialId = trial.Id,
                ClinicalSiteId = clinicalSites[0].Id,
                ManufacturingSiteId = manufacturingSites[0].Id
            },
            new InventoryItem
            {
                ProductCode = "ONX-2024-A",
                ProductName = "Oncology Treatment Drug A",
                BatchNumber = "BTH-002-2024",
                SerialNumber = "SN-002-001",
                ExpiryDate = DateTime.UtcNow.AddMonths(16),
                ManufactureDate = DateTime.UtcNow.AddMonths(-8),
                Quantity = 15,
                Unit = "vials",
                Status = InventoryStatus.Available,
                StorageCondition = "2-8°C",
                Temperature = 3.8m,
                Humidity = 42.0m,
                CurrentLocation = "Site Pharmacy Refrigerator B",
                LocationType = LocationType.ClinicalSite,
                LastMovementDate = DateTime.UtcNow.AddDays(-2),
                SupplierName = "Global Pharma Inc.",
                ReceivedDate = DateTime.UtcNow.AddDays(-7),
                QualityStatus = "Approved",
                IsQuarantined = false,
                PredictedDepletionDate = DateTime.UtcNow.AddDays(12),
                ReorderPoint = 20,
                SupplyRisk = RiskLevel.Critical,
                ClinicalTrialId = trial.Id,
                ClinicalSiteId = clinicalSites[1].Id,
                ManufacturingSiteId = manufacturingSites[1].Id
            }
        };

        context.InventoryItems.AddRange(inventoryItems);
        await context.SaveChangesAsync();

        // Create sample shipments
        var shipments = new List<Shipment>
        {
            new Shipment
            {
                ShipmentNumber = "SHP-2024-001",
                TrackingNumber = "TRK-ABC123456",
                Type = ShipmentType.Resupply,
                Status = ShipmentStatus.InTransit,
                Priority = ShipmentPriority.Standard,
                OriginLocation = "Boston Manufacturing Center",
                DestinationLocation = "Memorial Cancer Center",
                OriginSiteId = manufacturingSites[0].Id,
                DestinationSiteId = clinicalSites[0].Id,
                PlannedShipDate = DateTime.UtcNow.AddDays(-2),
                ActualShipDate = DateTime.UtcNow.AddDays(-2),
                PlannedDeliveryDate = DateTime.UtcNow.AddDays(1),
                CarrierName = "MedLogistics Express",
                ServiceLevel = "Next Day",
                ShippingCost = 450.00m,
                PackagingType = "Temperature Controlled",
                RequiresTemperatureControl = true,
                MinTemperature = 2.0m,
                MaxTemperature = 8.0m,
                CurrentLocation = "Distribution Hub - Philadelphia",
                LastLocationUpdate = DateTime.UtcNow.AddHours(-4),
                CurrentTemperature = 5.2m,
                CurrentHumidity = 40.0m,
                TemperatureExcursion = false,
                PredictedDeliveryDate = DateTime.UtcNow.AddDays(1),
                DeliveryRisk = RiskLevel.Low
            }
        };

        context.Shipments.AddRange(shipments);
        await context.SaveChangesAsync();

        // Create supply plans
        var supplyPlan = new SupplyPlan
        {
            PlanName = "ONX-2024-A Supply Plan Q1",
            ProductCode = "ONX-2024-A",
            ClinicalTrialId = trial.Id,
            PlanStartDate = DateTime.UtcNow,
            PlanEndDate = DateTime.UtcNow.AddMonths(3),
            Status = SupplyPlanStatus.Active,
            TotalPatientForecast = 100,
            CurrentPatientCount = 63,
            DosesPerPatient = 12.0m,
            SafetyStock = 0.20m,
            WastageRate = 0.05m,
            ManufacturingLeadTime = TimeSpan.FromDays(14),
            DistributionLeadTime = TimeSpan.FromDays(3),
            MinimumOrderQuantity = 50,
            MaximumOrderQuantity = 500,
            ShelfLife = TimeSpan.FromDays(730),
            NextSupplyDate = DateTime.UtcNow.AddDays(14),
            SupplyRisk = RiskLevel.Medium,
            RiskMitigationPlan = "Increase safety stock by 10% and establish backup supplier"
        };

        context.SupplyPlans.Add(supplyPlan);
        await context.SaveChangesAsync();

        Console.WriteLine("Sample data seeded successfully!");
    }
}