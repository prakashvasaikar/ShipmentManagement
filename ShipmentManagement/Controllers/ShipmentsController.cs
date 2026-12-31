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
            var shipment = await _service.SaveShipmentDetail(request);

            return CreatedAtAction(
                nameof(GetShipmentById),
                new { id = shipment.Id },
                shipment);
        }

        [HttpPatch("updateShipmentStatusById{id:int}")]
        public async Task<IActionResult> ChangeStatus(int id, ChangeStatusRequest request)
        {
            var shipment = await _service.ChangeStatus(id, request);

            if (shipment is null)
                return NotFound();

            return Ok(shipment);
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] ShipmentSearchQuery query)
        {
            try
            {
                var result = await _service.SearchAsync(query);

                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        [HttpGet("summary")]
        public async Task<IActionResult> GetSummary()
        {
            var summary = await _service.GetSummaryAsync();

            return Ok(summary);
        }
    }
}
