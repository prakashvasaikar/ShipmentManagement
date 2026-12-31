using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using System.Text.Json.Serialization;

namespace ShipmentManagement.Domain
{
    [Table("Shipments")]
    public class Shipment
    {
        [Key]
        public int Id { get; set; }
        public string ShipmentNumber { get; set; } = "";
        public string CustomerName { get; set; } = "";
        public string Origin { get; set; } = "";
        public string Destination { get; set; } = "";
        public ShipmentMode Mode { get; set; }
        public ShipmentStatus Status { get; set; } = ShipmentStatus.Draft;
        public decimal EstimatedRevenue { get; set; }
        public decimal EstimatedCost { get; set; }
        [NotMapped]
        public decimal EstimatedProfit => EstimatedRevenue - EstimatedCost;
        public int BranchId { get; set; }
        public int AssignedEmployeeId { get; set; }
        public DateTime ExpectedDepartureDate { get; set; }
        public DateTime ExpectedArrivalDate { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        

        public void ChangeStatus(ShipmentStatus next)
        {
            bool allowed = (Status, next) switch
            {
                (ShipmentStatus.Draft, ShipmentStatus.Booked) => true,
                (ShipmentStatus.Booked, ShipmentStatus.InTransit) => true,
                (ShipmentStatus.InTransit, ShipmentStatus.CustomsClearance) => true,
                (ShipmentStatus.CustomsClearance, ShipmentStatus.Delivered) => true,
                (ShipmentStatus.Delivered, ShipmentStatus.Closed) => true,

                (ShipmentStatus.Draft, ShipmentStatus.Cancelled) => true,
                (ShipmentStatus.Booked, ShipmentStatus.Cancelled) => true,
                (ShipmentStatus.InTransit, ShipmentStatus.Cancelled) => true,

                _ => false
            };

            if (!allowed)
            {
                throw new ShipmentConflictException(
                    $"Cannot change status from {Status} to {next}.");
            }

            Status = next;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}