using ShipmentManagement.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShipmentManagement.Appllication.Interface
{
    public interface IShipmentRepository
    {
        Task<List<Shipment>> GetAllAsync();
        Task<Shipment?> GetByIdAsync(int id);
        Task<bool> ExistsAsync(string number);
        Task AddAsync(Shipment shipment);
        Task SaveChangesAsync();
    }
}
