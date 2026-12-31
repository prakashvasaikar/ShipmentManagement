using ShipmentManagement.Application;
using ShipmentManagement.Appllication;
using ShipmentManagement.Appllication.Interface;
using ShipmentManagement.Appllication.Services;
using ShipmentManagement.Domain;
using Xunit;

namespace ShipmentManagement.Tests;


public class ShipmentServiceTests
{
    private CreateShipmentRequest CreateRequest()
    {
        return new CreateShipmentRequest(
            ShipmentNumber: "SHP-001",
            CustomerName: "Venus Logistics",
            Origin: "Mumbai",
            Destination: "Dubai",
            Mode: ShipmentMode.Air,
            EstimatedRevenue: 5000,
            EstimatedCost: 3200,
            BranchId: 1,
            AssignedEmployeeId: 10,
            ExpectedDepartureDate: new DateTime(2027, 1, 10),
            ExpectedArrivalDate: new DateTime(2027, 1, 11)
        );
    }

    [Fact]
    public async Task CreateShipment_ValidRequest_ShouldSucceed()
    {
        var repository = new FakeShipmentRepository();
        var service = new ShipmentService(repository);

        var result = await service.SaveShipmentDetail(CreateRequest());

        Assert.Equal("SHP-001", result.ShipmentNumber);
        Assert.Equal(ShipmentStatus.Draft, result.Status);
        Assert.Single(repository.Shipments);
    }

    [Fact]
    public async Task CreateShipmentInvalidDatesShouldFail()
    {
        var repository = new FakeShipmentRepository();
        var service = new ShipmentService(repository);

        var request = CreateRequest() with
        {
            ExpectedArrivalDate = new DateTime(2027, 1, 9)
        };

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.SaveShipmentDetail(request));

        Assert.Empty(repository.Shipments);
    }
}
