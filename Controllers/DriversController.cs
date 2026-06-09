using BaratrumApi.Data;
using BaratrumApi.DTOs;
using BaratrumApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BaratrumApi.Services;

namespace BaratrumApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DriversController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly PasswordHashService _passwordHashService;

        public DriversController(ApplicationDbContext context, PasswordHashService passwordHashService)
        {
            _context = context;
            _passwordHashService = passwordHashService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetDrivers()
        {
            var drivers = await _context.Drivers
                .Select(d => new
                {
                    d.DriverId,
                    d.DriverName,
                    d.Email,
                    d.PhoneNumber,
                    d.Rating
                })
                .ToListAsync();

            return Ok(drivers);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Driver>> GetDriver(int id)
        {
            var driver = await _context.Drivers
                .Include(d => d.Autos)
                .Include(d => d.Trips)
                .FirstOrDefaultAsync(d => d.DriverId == id);

            if (driver == null)
                return NotFound();

            return driver;
        }

        [HttpPost]
        public async Task<ActionResult<Driver>> CreateDriver(CreateDriverDto dto)
        {
            var driver = new Driver
            {
                DriverName = dto.DriverName,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                Rating = dto.Rating,
                Password = _passwordHashService.HashPassword(dto.Password)
            };

            _context.Drivers.Add(driver);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetDriver), new { id = driver.DriverId }, driver);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDriver(int id, UpdateDriverDto dto)
        {
            var driver = await _context.Drivers.FindAsync(id);

            if (driver == null)
                return NotFound();

            driver.DriverName = dto.DriverName;
            driver.Email = dto.Email;
            driver.PhoneNumber = dto.PhoneNumber;

            if (!string.IsNullOrWhiteSpace(dto.Password))
            {
                driver.Password = _passwordHashService.HashPassword(dto.Password);
            }

            await _context.SaveChangesAsync();

            return Ok(new
            {
                userId = driver.DriverId,
                name = driver.DriverName,
                email = driver.Email,
                phoneNumber = driver.PhoneNumber,
                rating = driver.Rating,
                role = "Driver"
            });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDriver(int id)
        {
            var driver = await _context.Drivers.FindAsync(id);

            if (driver == null)
                return NotFound();

            _context.Drivers.Remove(driver);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}