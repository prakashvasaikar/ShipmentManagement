using ShipmentManagement.Domain;
using System;
using System.Collections.Generic;
using System.Text;
using Xunit;

namespace ShipmentManagement.Tests
{
    public class ShipmentWorkflowTests
    {
        [Fact]
        public void ChangeStatus_DraftToBooked_ShouldSucceed()
        {
            var shipment = new Shipment();

            shipment.ChangeStatus(ShipmentStatus.Booked);

            Assert.Equal(ShipmentStatus.Booked, shipment.Status);
        }

        [Fact]
        public void ChangeStatus_DraftToClosed_ShouldFail()
        {
            var shipment = new Shipment();

            Assert.Throws<ShipmentConflictException>(() =>
                shipment.ChangeStatus(ShipmentStatus.Closed));

            Assert.Equal(ShipmentStatus.Draft, shipment.Status);
        }
    }
}
