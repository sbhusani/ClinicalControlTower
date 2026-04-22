using Microsoft.EntityFrameworkCore;
using ClinicalControlTower.Models.Domain;

namespace ClinicalControlTower.Data;

public class ClinicalControlTowerContext : DbContext
{
    public ClinicalControlTowerContext(DbContextOptions<ClinicalControlTowerContext> options)
        : base(options)
    {
    }

    public DbSet<ClinicalTrial> ClinicalTrials { get; set; }
    public DbSet<ClinicalSite> ClinicalSites { get; set; }
    public DbSet<ManufacturingSite> ManufacturingSites { get; set; }
    public DbSet<InventoryItem> InventoryItems { get; set; }
    public DbSet<Shipment> Shipments { get; set; }
    public DbSet<ShipmentItem> ShipmentItems { get; set; }
    public DbSet<SupplyPlan> SupplyPlans { get; set; }
    public DbSet<SupplyPlanItem> SupplyPlanItems { get; set; }
    public DbSet<SupplyRequest> SupplyRequests { get; set; }
    public DbSet<ProductionPlan> ProductionPlans { get; set; }
    public DbSet<ProductionBatch> ProductionBatches { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure relationships and constraints
        modelBuilder.Entity<ClinicalSite>()
            .HasOne(cs => cs.ClinicalTrial)
            .WithMany(ct => ct.Sites)
            .HasForeignKey(cs => cs.ClinicalTrialId);

        modelBuilder.Entity<InventoryItem>()
            .HasOne(ii => ii.ClinicalTrial)
            .WithMany(ct => ct.Inventory)
            .HasForeignKey(ii => ii.ClinicalTrialId);

        modelBuilder.Entity<InventoryItem>()
            .HasOne(ii => ii.ClinicalSite)
            .WithMany(cs => cs.Inventory)
            .HasForeignKey(ii => ii.ClinicalSiteId);

        modelBuilder.Entity<InventoryItem>()
            .HasOne(ii => ii.ManufacturingSite)
            .WithMany(ms => ms.ProducedItems)
            .HasForeignKey(ii => ii.ManufacturingSiteId);

        modelBuilder.Entity<Shipment>()
            .HasOne(s => s.OriginSite)
            .WithMany(ms => ms.OutboundShipments)
            .HasForeignKey(s => s.OriginSiteId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Shipment>()
            .HasOne(s => s.DestinationSite)
            .WithMany(cs => cs.InboundShipments)
            .HasForeignKey(s => s.DestinationSiteId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ShipmentItem>()
            .HasOne(si => si.Shipment)
            .WithMany(s => s.Items)
            .HasForeignKey(si => si.ShipmentId);

        modelBuilder.Entity<SupplyPlan>()
            .HasOne(sp => sp.ClinicalTrial)
            .WithMany(ct => ct.SupplyPlans)
            .HasForeignKey(sp => sp.ClinicalTrialId);

        modelBuilder.Entity<SupplyPlanItem>()
            .HasOne(spi => spi.SupplyPlan)
            .WithMany(sp => sp.PlanItems)
            .HasForeignKey(spi => spi.SupplyPlanId);

        modelBuilder.Entity<SupplyPlanItem>()
            .HasOne(spi => spi.ClinicalSite)
            .WithMany()
            .HasForeignKey(spi => spi.ClinicalSiteId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<SupplyRequest>()
            .HasOne(sr => sr.ClinicalSite)
            .WithMany(cs => cs.SupplyRequests)
            .HasForeignKey(sr => sr.ClinicalSiteId);

        modelBuilder.Entity<ProductionPlan>()
            .HasOne(pp => pp.ManufacturingSite)
            .WithMany(ms => ms.ProductionPlans)
            .HasForeignKey(pp => pp.ManufacturingSiteId);

        modelBuilder.Entity<ProductionBatch>()
            .HasOne(pb => pb.ProductionPlan)
            .WithMany(pp => pp.Batches)
            .HasForeignKey(pb => pb.ProductionPlanId);

        // Configure decimal precision
        modelBuilder.Entity<InventoryItem>()
            .Property(ii => ii.Temperature)
            .HasPrecision(5, 2);

        modelBuilder.Entity<InventoryItem>()
            .Property(ii => ii.Humidity)
            .HasPrecision(5, 2);

        modelBuilder.Entity<ManufacturingSite>()
            .Property(ms => ms.OnTimeDeliveryRate)
            .HasPrecision(5, 4);

        modelBuilder.Entity<ManufacturingSite>()
            .Property(ms => ms.QualityYieldRate)
            .HasPrecision(5, 4);

        // Configure additional decimal properties
        modelBuilder.Entity<Shipment>()
            .Property(s => s.ShippingCost)
            .HasPrecision(10, 2);

        modelBuilder.Entity<Shipment>()
            .Property(s => s.CurrentTemperature)
            .HasPrecision(5, 2);

        modelBuilder.Entity<Shipment>()
            .Property(s => s.CurrentHumidity)
            .HasPrecision(5, 2);

        modelBuilder.Entity<Shipment>()
            .Property(s => s.MinTemperature)
            .HasPrecision(5, 2);

        modelBuilder.Entity<Shipment>()
            .Property(s => s.MaxTemperature)
            .HasPrecision(5, 2);

        modelBuilder.Entity<SupplyPlan>()
            .Property(sp => sp.DosesPerPatient)
            .HasPrecision(8, 2);

        modelBuilder.Entity<SupplyPlan>()
            .Property(sp => sp.SafetyStock)
            .HasPrecision(5, 4);

        modelBuilder.Entity<SupplyPlan>()
            .Property(sp => sp.WastageRate)
            .HasPrecision(5, 4);

        modelBuilder.Entity<ProductionPlan>()
            .Property(pp => pp.EstimatedCost)
            .HasPrecision(12, 2);

        modelBuilder.Entity<ProductionPlan>()
            .Property(pp => pp.PercentComplete)
            .HasPrecision(5, 2);

        modelBuilder.Entity<ProductionBatch>()
            .Property(pb => pb.YieldRate)
            .HasPrecision(5, 4);

        // Configure indexes for performance
        modelBuilder.Entity<InventoryItem>()
            .HasIndex(ii => ii.ProductCode);

        modelBuilder.Entity<InventoryItem>()
            .HasIndex(ii => ii.BatchNumber);

        modelBuilder.Entity<Shipment>()
            .HasIndex(s => s.TrackingNumber);

        modelBuilder.Entity<ClinicalTrial>()
            .HasIndex(ct => ct.TrialNumber);

        modelBuilder.Entity<ClinicalSite>()
            .HasIndex(cs => cs.SiteNumber);
    }
}