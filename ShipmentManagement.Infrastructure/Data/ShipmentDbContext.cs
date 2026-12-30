using Microsoft.EntityFrameworkCore;
using ShipmentManagement.Domain;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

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

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            var shipment = modelBuilder.Entity<Shipment>();

            shipment.Property(s => s.Mode)
    .HasConversion<string>()
    .HasMaxLength(20);

            shipment.Property(s => s.Status)
                .HasConversion<string>()
                .HasMaxLength(30);
        }
    }
}
