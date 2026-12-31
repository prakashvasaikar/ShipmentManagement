using ShipmentManagement.Domain;
using ShipmentManagement.Application;

namespace ShipmentManagement.Appllication.Interface
{
    public interface IShipmentRepository
    {
        Task<List<Shipment>> GetAllAsync();

        Task<Shipment?> GetByIdAsync(int id);

        Task<bool> ExistsAsync(string number);

        Task AddAsync(Shipment shipment);

        Task SaveChangesAsync();

        Task<PagedResult<Shipment>> SearchAsync(
            ShipmentSearchQuery query);

        Task AddStatusHistoryAsync(
            ShipmentStatusHistory history);

        Task<ShipmentSummaryResponse> GetSummaryAsync();
    }
}