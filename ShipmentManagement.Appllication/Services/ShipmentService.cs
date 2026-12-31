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
                throw new ArgumentException("Required text fields cannot be empty.");

            if (request.EstimatedRevenue < 0 || request.EstimatedCost < 0)
                throw new ArgumentException("Amounts cannot be negative.");

            if (request.ExpectedArrivalDate < request.ExpectedDepartureDate)
                throw new ArgumentException("Arrival must be after departure.");

            if (!Enum.IsDefined(request.Mode))
                throw new ArgumentException("Invalid shipment mode.");

            if (await _repository.ExistsAsync(request.ShipmentNumber))
                throw new InvalidOperationException("Shipment number already exists.");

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

        public Task<Shipment?> GetShipmentById(int id) => _repository.GetByIdAsync(id);

        public async Task<Shipment> ChangeStatus(int id, ChangeStatusRequest request)
        {
            var shipment = await _repository.GetByIdAsync(id);

            if (shipment is null)
                return null;

            shipment.ChangeStatus(request.Status);

            var options = new JsonSerializerOptions(JsonSerializerDefaults.Web);
            options.Converters.Add(new JsonStringEnumConverter());

            await _repository.SaveChangesAsync();

            return shipment;
        }
    }
}
