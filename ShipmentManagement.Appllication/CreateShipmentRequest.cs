using ShipmentManagement.Domain;
namespace ShipmentManagement.Application;

public record CreateShipmentRequest(
    string ShipmentNumber,
    string CustomerName,
    string Origin,
    string Destination,
    ShipmentMode Mode,
    decimal EstimatedRevenue,
    decimal EstimatedCost,
    int BranchId,
    int AssignedEmployeeId,
    DateTime ExpectedDepartureDate,
    DateTime ExpectedArrivalDate
);