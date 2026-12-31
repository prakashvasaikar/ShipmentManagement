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
        public async Task<PagedResult<Shipment>> SearchAsync(ShipmentSearchQuery query)
        {
            var shipments = _db.Shipments.AsNoTracking();

            // Filters
            if (!string.IsNullOrWhiteSpace(query.ShipmentNumber))
                shipments = shipments.Where(s =>
                    s.ShipmentNumber.Contains(query.ShipmentNumber.Trim()));

            if (!string.IsNullOrWhiteSpace(query.CustomerName))
                shipments = shipments.Where(s =>
                    s.CustomerName.Contains(query.CustomerName.Trim()));

            if (!string.IsNullOrWhiteSpace(query.Origin))
                shipments = shipments.Where(s =>
                    s.Origin.Contains(query.Origin.Trim()));

            if (!string.IsNullOrWhiteSpace(query.Destination))
                shipments = shipments.Where(s =>
                    s.Destination.Contains(query.Destination.Trim()));

            if (query.Mode.HasValue)
                shipments = shipments.Where(s =>
                    s.Mode == query.Mode.Value);

            if (query.Status.HasValue)
                shipments = shipments.Where(s =>
                    s.Status == query.Status.Value);

            if (query.BranchId.HasValue)
                shipments = shipments.Where(s =>
                    s.BranchId == query.BranchId.Value);

            if (query.AssignedEmployeeId.HasValue)
                shipments = shipments.Where(s =>
                    s.AssignedEmployeeId == query.AssignedEmployeeId.Value);

            // Count matching records
            int totalCount = await shipments.CountAsync();

            // Sorting
            var sorted = (query.SortBy.ToLowerInvariant(), query.Descending) switch
            {
                ("customername", false) => shipments.OrderBy(s => s.CustomerName),
                ("customername", true) => shipments.OrderByDescending(s => s.CustomerName),

                ("shipmentnumber", false) => shipments.OrderBy(s => s.ShipmentNumber),
                ("shipmentnumber", true) => shipments.OrderByDescending(s => s.ShipmentNumber),

                ("arrivaldate", false) => shipments.OrderBy(s => s.ExpectedArrivalDate),
                ("arrivaldate", true) => shipments.OrderByDescending(s => s.ExpectedArrivalDate),

                ("revenue", false) => shipments.OrderBy(s => s.EstimatedRevenue),
                ("revenue", true) => shipments.OrderByDescending(s => s.EstimatedRevenue),

                (_, false) => shipments.OrderBy(s => s.Id),
                (_, true) => shipments.OrderByDescending(s => s.Id)
            };

            // Pagination
            var items = await sorted
                .ThenBy(s => s.Id)
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToListAsync();

            return new PagedResult<Shipment>(
                items, totalCount, query.Page, query.PageSize);
        }
        public async Task<ShipmentSummaryResponse> GetSummaryAsync()
        {
            var now = DateTime.UtcNow;

            var totals = await _db.Shipments
                .AsNoTracking()
                .GroupBy(s => 1)
                .Select(g => new
                {
                    TotalShipments = g.Count(),

                    TotalRevenue = g.Sum(s => s.EstimatedRevenue),

                    TotalCost = g.Sum(s => s.EstimatedCost),

                    DelayedCount = g.Count(s =>
                        s.ExpectedArrivalDate < now &&
                        s.Status != ShipmentStatus.Delivered &&
                        s.Status != ShipmentStatus.Closed &&
                        s.Status != ShipmentStatus.Cancelled)
                })
                .FirstOrDefaultAsync();

            var statusCounts = await _db.Shipments
                .AsNoTracking()
                .GroupBy(s => s.Status)
                .Select(g => new
                {
                    Status = g.Key,
                    Count = g.Count()
                })
                .ToListAsync();

            var byStatus = Enum.GetValues<ShipmentStatus>()
                .ToDictionary(
                    status => status.ToString(),
                    status => statusCounts
                        .FirstOrDefault(x => x.Status == status)?.Count ?? 0
                );

            decimal revenue = totals?.TotalRevenue ?? 0;
            decimal cost = totals?.TotalCost ?? 0;

            return new ShipmentSummaryResponse(
                TotalShipments: totals?.TotalShipments ?? 0,
                ShipmentsByStatus: byStatus,
                TotalEstimatedRevenue: revenue,
                TotalEstimatedCost: cost,
                TotalEstimatedProfit: revenue - cost,
                DelayedShipmentCount: totals?.DelayedCount ?? 0
            );
        }

        public async Task AddStatusHistoryAsync(ShipmentStatusHistory history)
        {
            await _db.ShipmentStatusHistories.AddAsync(history);
        }
    }
}
