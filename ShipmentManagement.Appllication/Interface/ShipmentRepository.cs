using Microsoft.EntityFrameworkCore;
using ShipmentManagement.Domain;
using ShipmentManagement.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShipmentManagement.Appllication.Interface
{
    public class ShipmentRepository : IShipmentRepository
    {
        private readonly ShipmentDbContext _db;

        public ShipmentRepository(ShipmentDbContext db)
        {
            _db = db;
        }

        public Task<List<Shipment>> GetAllAsync()
            => _db.Shipments.AsNoTracking().ToListAsync();

        public Task<Shipment> GetByIdAsync(int id)
            => _db.Shipments.FirstOrDefaultAsync(x => x.Id == id);

        public Task<bool> ExistsAsync(string number)
            => _db.Shipments.AnyAsync(x => x.ShipmentNumber == number);

        public async Task AddAsync(Shipment shipment)
        {
            await _db.Shipments.AddAsync(shipment);
        }

        public async Task SaveChangesAsync()
        {
            await _db.SaveChangesAsync();
        }
    }
}
