using FleetManager.Api.DTOs;
using FleetManager.Api.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FleetManager.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VehiclesController : ControllerBase
    {
        private readonly IVehicleService _service;
        private readonly ILogger<VehiclesController> _logger;

        public VehiclesController(IVehicleService service, ILogger<VehiclesController> logger)
        {
            _service = service;
            _logger = logger;
        }

        // POST /api/vehicles
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateVehicleDto dto)
        {
            try
            {
                await _service.AddVehicleAsync(dto);
                return CreatedAtAction(nameof(Get), new { chassisSeries = dto.ChassisSeries, chassisNumber = dto.ChassisNumber }, dto);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { error = ex.Message });
            }
        }

        // GET /api/vehicles
        [HttpGet]
        public async Task<IActionResult> List()
        {
            var all = await _service.GetAllVehiclesAsync();
            return Ok(all);
        }

        // GET /api/vehicles/{chassisSeries}/{chassisNumber}
        [HttpGet("{chassisSeries}/{chassisNumber:int}")]
        public async Task<IActionResult> Get(string chassisSeries, int chassisNumber)
        {
            var v = await _service.GetVehicleAsync(chassisSeries, (uint)chassisNumber);
            if (v == null) return NotFound();
            return Ok(v);
        }

        // PUT /api/vehicles/{chassisSeries}/{chassisNumber}/color
        [HttpPut("{chassisSeries}/{chassisNumber:int}/color")]
        public async Task<IActionResult> UpdateColor(string chassisSeries, int chassisNumber, [FromBody] UpdateVehicleColorDto dto)
        {
            try
            {
                await _service.UpdateVehicleColorAsync(chassisSeries, (uint)chassisNumber, dto.Color);
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { error = ex.Message });
            }
        }
    }
}
