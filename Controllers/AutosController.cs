using BaratrumApi.Data;
using BaratrumApi.DTOs;
using BaratrumApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BaratrumApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AutosController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AutosController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Auto>>> GetAutos()
        {
            return await _context.Autos
                .Include(a => a.Driver)
                .ToListAsync();
        }

        [HttpGet("driver/{driverId}")]
        public async Task<ActionResult<IEnumerable<Auto>>> GetAutosByDriver(int driverId)
        {
            return await _context.Autos
                .Where(a => a.DriverId == driverId)
                .ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Auto>> GetAuto(int id)
        {
            var auto = await _context.Autos
                .Include(a => a.Driver)
                .FirstOrDefaultAsync(a => a.AutoId == id);

            if (auto == null)
                return NotFound();

            return auto;
        }

        [HttpPost]
        public async Task<ActionResult<Auto>> CreateAuto(CreateAutoDto dto)
        {
            var driverExists = await _context.Drivers.AnyAsync(d => d.DriverId == dto.DriverId);

            if (!driverExists)
                return BadRequest("Driver with this ID does not exist.");

            var auto = new Auto
            {
                DriverId = dto.DriverId,
                Model = dto.Model,
                Color = dto.Color,
                Year = dto.Year,
                LicensePlate = dto.LicensePlate
            };

            _context.Autos.Add(auto);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetAuto), new { id = auto.AutoId }, auto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAuto(int id, CreateAutoDto dto)
        {
            var auto = await _context.Autos.FindAsync(id);

            if (auto == null)
                return NotFound();

            var driverExists = await _context.Drivers.AnyAsync(d => d.DriverId == dto.DriverId);

            if (!driverExists)
                return BadRequest("Driver with this ID does not exist.");

            if (auto.DriverId != dto.DriverId)
                return BadRequest("This auto does not belong to this driver.");

            auto.Model = dto.Model;
            auto.Color = dto.Color;
            auto.Year = dto.Year;
            auto.LicensePlate = dto.LicensePlate;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAuto(int id)
        {
            var auto = await _context.Autos.FindAsync(id);

            if (auto == null)
                return NotFound();

            _context.Autos.Remove(auto);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}