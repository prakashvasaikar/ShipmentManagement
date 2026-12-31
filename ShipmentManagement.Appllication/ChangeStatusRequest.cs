using System.ComponentModel.DataAnnotations;
using ShipmentManagement.Domain;

namespace ShipmentManagement.Appllication;

public record ChangeStatusRequest(
    [Required] ShipmentStatus? Status,
    int ChangedByEmployeeId,
    string? Remarks
);