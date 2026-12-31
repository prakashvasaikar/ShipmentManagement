using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace ShipmentManagement.Domain
{
    [Table("ShipmentStatusHistory")]
    public class ShipmentStatusHistory
    {
        [Key]
        public int Id { get; set; }

        public int ShipmentId { get; set; }

        public ShipmentStatus PreviousStatus { get; set; }

        public ShipmentStatus NewStatus { get; set; }

        public DateTime ChangedAt { get; set; } = DateTime.UtcNow;

        public int ChangedByEmployeeId { get; set; }

        public string? Remarks { get; set; }
    }
}
