using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VehicleRentalAPI.Data;
using VehicleRentalAPI.Models;

namespace VehicleRentalAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VehiclesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public VehiclesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetVehicles()
        {
            var vehicles = await _context.Vehicles.ToListAsync();
            return Ok(vehicles);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetVehicle(int id)
        {
            var vehicle = await _context.Vehicles.FindAsync(id);
            if (vehicle == null)
            {
                return NotFound(new { message = "Vehicle not found." });
            }

            return Ok(vehicle);
        }

        [HttpPost]
        public async Task<IActionResult> AddVehicle([FromBody] Vehicle vehicle)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            vehicle.Status = string.IsNullOrWhiteSpace(vehicle.Status) ? "Available" : vehicle.Status;
            _context.Vehicles.Add(vehicle);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetVehicle), new { id = vehicle.Id }, vehicle);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateVehicle(int id, [FromBody] Vehicle vehicle)
        {
            if (id != vehicle.Id)
            {
                return BadRequest(new { message = "ID mismatch." });
            }

            var existing = await _context.Vehicles.FindAsync(id);
            if (existing == null)
            {
                return NotFound(new { message = "Vehicle not found." });
            }

            existing.RegistrationNumber = vehicle.RegistrationNumber;
            existing.MakeModel = vehicle.MakeModel;
            existing.Type = vehicle.Type;
            existing.DailyRent = vehicle.DailyRent;
            existing.Status = string.IsNullOrWhiteSpace(vehicle.Status) ? "Available" : vehicle.Status;
            existing.InsuranceExpiry = vehicle.InsuranceExpiry;

            _context.Vehicles.Update(existing);
            await _context.SaveChangesAsync();

            return Ok(existing);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteVehicle(int id)
        {
            var existing = await _context.Vehicles.FindAsync(id);
            if (existing == null)
            {
                return NotFound(new { message = "Vehicle not found." });
            }

            _context.Vehicles.Remove(existing);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
