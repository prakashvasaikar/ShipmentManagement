using ShipmentManagement.Application;
using ShipmentManagement.Appllication.Interface;
using ShipmentManagement.Domain;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ShipmentManagement.Appllication.Services
{
    public class ShipmentService
    {
        private readonly IShipmentRepository _repository;

        public ShipmentService(IShipmentRepository repository)
        {
            _repository = repository;
        }

        public async Task<Shipment> SaveShipmentDetail(CreateShipmentRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.ShipmentNumber) ||
                string.IsNullOrWhiteSpace(request.CustomerName) ||
                string.IsNullOrWhiteSpace(request.Origin) ||
                string.IsNullOrWhiteSpace(request.Destination))
            {
                throw new ArgumentException("Required fields cannot be empty.");
            }

            if (request.ShipmentNumber.Length > 50)
                throw new ArgumentException("Shipment number cannot exceed 50 characters.");

            if (request.CustomerName.Length > 150)
                throw new ArgumentException("Customer name cannot exceed 150 characters.");

            if (request.Origin.Length > 100)
                throw new ArgumentException("Origin cannot exceed 100 characters.");

            if (request.Destination.Length > 100)
                throw new ArgumentException("Destination cannot exceed 100 characters.");

            if (request.EstimatedRevenue < 0 || request.EstimatedCost < 0)
                throw new ArgumentException("Amounts cannot be negative.");

            if (request.ExpectedArrivalDate <= request.ExpectedDepartureDate)
                throw new ArgumentException(
                    "Arrival must be later than departure.");

            if (!Enum.IsDefined(request.Mode))
                throw new ArgumentException("Invalid shipment mode.");

            if (await _repository.ExistsAsync(request.ShipmentNumber))
            {
                throw new ShipmentConflictException(
                    "Shipment number already exists.");
            }

            var shipment = new Shipment
            {
                ShipmentNumber = request.ShipmentNumber,
                CustomerName = request.CustomerName,
                Origin = request.Origin,
                Destination = request.Destination,
                Mode = request.Mode,
                EstimatedRevenue = request.EstimatedRevenue,
                EstimatedCost = request.EstimatedCost,
                BranchId = request.BranchId,
                AssignedEmployeeId = request.AssignedEmployeeId,
                ExpectedDepartureDate = request.ExpectedDepartureDate,
                ExpectedArrivalDate = request.ExpectedArrivalDate
            };

            await _repository.AddAsync(shipment);
            await _repository.SaveChangesAsync();

            return shipment;
        }

        public Task<List<Shipment>> GetShipmentList() => _repository.GetAllAsync();

        public Task<Shipment> GetShipmentById(int id) => _repository.GetByIdAsync(id);

        public async Task<Shipment> ChangeStatus(int id, ChangeStatusRequest request)
        {
            if (request.Status is null ||
                !Enum.IsDefined(request.Status.Value))
                throw new ArgumentException("Invalid status.");

            if (request.ChangedByEmployeeId <= 0)
                throw new ArgumentException("Employee ID is required.");

            if (request.Remarks?.Length > 500)
                throw new ArgumentException(
                    "Remarks cannot exceed 500 characters.");

            var shipment = await _repository.GetByIdAsync(id);

            if (shipment is null)
                return null;

            var previousStatus = shipment.Status;

            shipment.ChangeStatus(request.Status.Value);

            var history = new ShipmentStatusHistory
            {
                ShipmentId = shipment.Id,

                PreviousStatus = previousStatus,

                NewStatus = shipment.Status,

                ChangedAt = DateTime.UtcNow,

                ChangedByEmployeeId = request.ChangedByEmployeeId,

                Remarks = request.Remarks
            };

            await _repository.AddStatusHistoryAsync(history);

            await _repository.SaveChangesAsync();

            return shipment;
        }
        public async Task<PagedResult<Shipment>> SearchAsync(ShipmentSearchQuery query)
        {
            if (query.Page < 1 || query.Page > 1000000)
                throw new ArgumentException("Invalid page number.");

            if (query.PageSize < 1 || query.PageSize > 100)
                throw new ArgumentException(
                    "Page size must be between 1 and 100.");

            if (query.Mode.HasValue && !Enum.IsDefined(query.Mode.Value))
                throw new ArgumentException("Invalid mode.");

            if (query.Status.HasValue && !Enum.IsDefined(query.Status.Value))
                throw new ArgumentException("Invalid status.");

            query.SortBy ??= "id";

            return await _repository.SearchAsync(query);
        }
        public Task<ShipmentSummaryResponse> GetSummaryAsync()
        {
            return _repository.GetSummaryAsync();
        }
    }
}
