using Microsoft.AspNetCore.Mvc;
using ShipmentManagement.Application;
using ShipmentManagement.Appllication;
using ShipmentManagement.Appllication.Services;

namespace ShipmentManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ShipmentsController : ControllerBase
    {
        private readonly ShipmentService _service;
        public ShipmentsController(ShipmentService service)
        {
            _service = service;
        }

        [HttpGet("getShipmentList")]
        public async Task<IActionResult> GetShipmentList() => Ok(await _service.GetShipmentList());

        [HttpGet("getShipmentById{id:int}")]
        public async Task<IActionResult> GetShipmentById(int id)
        {
            var shipment = await _service.GetShipmentById(id);
            return shipment is null ? NotFound() : Ok(shipment);
        }

        [HttpPost("saveShipmentDetail")]
        public async Task<IActionResult> SaveShipmentDetail(CreateShipmentRequest request)
        {
            try
            {
                var shipment = await _service.SaveShipmentDetail(request);

                return CreatedAtAction(nameof(GetShipmentById), new { id = shipment.Id }, shipment);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        [HttpPatch("updateShipmentStatusById{id:int}")]
        public async Task<IActionResult> ChangeStatus(int id, ChangeStatusRequest request)
        {
            try
            {
                var shipment = await _service.ChangeStatus(id, request);
                return shipment is null ? NotFound() : Ok(shipment);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }
    }
}
