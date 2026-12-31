using ShipmentManagement.Appllication;
using ShipmentManagement.Appllication.Interface;
using ShipmentManagement.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShipmentManagement.Tests
{
    public class FakeShipmentRepository : IShipmentRepository
    {
        public List<Shipment> Shipments { get; } = new();

        public Task<List<Shipment>> GetAllAsync()
            => Task.FromResult(Shipments);

        public Task<Shipment?> GetByIdAsync(int id)
            => Task.FromResult(
                Shipments.FirstOrDefault(s => s.Id == id));

        public Task<bool> ExistsAsync(string number)
            => Task.FromResult(
                Shipments.Any(s => s.ShipmentNumber == number));

        public Task AddAsync(Shipment shipment)
        {
            shipment.Id = Shipments.Count + 1;
            Shipments.Add(shipment);

            return Task.CompletedTask;
        }

        public Task SaveChangesAsync()
            => Task.CompletedTask;

        public Task<PagedResult<Shipment>> SearchAsync(ShipmentSearchQuery query)
            => throw new NotSupportedException();

        public Task AddStatusHistoryAsync(
            ShipmentStatusHistory history)
            => throw new NotSupportedException();

        public Task<ShipmentSummaryResponse> GetSummaryAsync()
            => throw new NotSupportedException();
    }
}
