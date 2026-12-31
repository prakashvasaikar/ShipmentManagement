using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace ShipmentManagement.Domain
{
    public static class ShipmentRules
    {
        public static Expression<Func<Shipment, bool>> IsDelayed(DateTime now)
        {
            return s =>
                s.ExpectedArrivalDate < now &&
                s.Status != ShipmentStatus.Delivered &&
                s.Status != ShipmentStatus.Closed &&
                s.Status != ShipmentStatus.Cancelled;
        }
    }
}
