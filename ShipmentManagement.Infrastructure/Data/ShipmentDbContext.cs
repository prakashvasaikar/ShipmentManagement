using Microsoft.EntityFrameworkCore;
using ShipmentManagement.Domain;

namespace ShipmentManagement.Infrastructure.Data
{
    public class ShipmentDbContext : DbContext
    {
        public ShipmentDbContext(
            DbContextOptions<ShipmentDbContext> options)
            : base(options)
        {
        }

        public DbSet<Shipment> Shipments => Set<Shipment>();

        public DbSet<ShipmentStatusHistory> ShipmentStatusHistories=> Set<ShipmentStatusHistory>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            var shipment = modelBuilder.Entity<Shipment>();

            shipment.Property(s => s.Mode)
                .HasConversion<string>()
                .HasMaxLength(20);

            shipment.Property(s => s.Status)
                .HasConversion<string>()
                .HasMaxLength(30);

            var history = modelBuilder.Entity<ShipmentStatusHistory>();

            history.ToTable("ShipmentStatusHistory");

            history.Property(x => x.PreviousStatus)
                .HasConversion<string>()
                .HasMaxLength(30);

            history.Property(x => x.NewStatus)
                .HasConversion<string>()
                .HasMaxLength(30);

            history.Property(x => x.Remarks)
                .HasMaxLength(500);
        }
    }
}