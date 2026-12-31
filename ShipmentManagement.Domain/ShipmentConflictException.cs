namespace ShipmentManagement.Domain;

public class ShipmentConflictException : Exception
{
    public ShipmentConflictException(string message)
        : base(message)
    {
    }
}