using ShipmentManagement.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShipmentManagement.Appllication
{
    public record ChangeStatusRequest(ShipmentStatus Status);
}
