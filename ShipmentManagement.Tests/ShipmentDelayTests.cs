using ShipmentManagement.Domain;
using Xunit;

namespace ShipmentManagement.Tests;

public class ShipmentDelayTests
{
    [Fact]
    public void PastArrival_DraftShipment_ShouldBeDelayed()
    {
        var now = DateTime.UtcNow;

        var shipment = new Shipment
        {
            ExpectedArrivalDate = now.AddDays(-2)
        };

        var isDelayed = ShipmentRules.IsDelayed(now).Compile();

        Assert.True(isDelayed(shipment));
    }
}