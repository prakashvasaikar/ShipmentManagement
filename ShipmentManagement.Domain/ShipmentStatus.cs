using System;
using System.Collections.Generic;
using System.Text;

namespace ShipmentManagement.Domain
{
    public enum ShipmentStatus
    {
        Draft,
        Booked,
        InTransit,
        CustomsClearance,
        Delivered,
        Closed,
        Cancelled
    }
}
