using ShipmentManagement.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShipmentManagement.Appllication
{
    public class ShipmentSearchQuery
    {
        public string? ShipmentNumber { get; set; }
        public string? CustomerName { get; set; }
        public string? Origin { get; set; }
        public string? Destination { get; set; }

        public ShipmentMode? Mode { get; set; }
        public ShipmentStatus? Status { get; set; }

        public int? BranchId { get; set; }
        public int? AssignedEmployeeId { get; set; }

        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;

        public string SortBy { get; set; } = "id";
        public bool Descending { get; set; } = false;
    }
}
