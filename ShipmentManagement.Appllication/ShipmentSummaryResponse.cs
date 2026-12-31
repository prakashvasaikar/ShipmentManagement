
namespace ShipmentManagement.Appllication;

public record ShipmentSummaryResponse(
    int TotalShipments,
    Dictionary<string, int> ShipmentsByStatus,
    decimal TotalEstimatedRevenue,
    decimal TotalEstimatedCost,
    decimal TotalEstimatedProfit,
    int DelayedShipmentCount
);