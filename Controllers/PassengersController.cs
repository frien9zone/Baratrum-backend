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
    public class PassengersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly PasswordHashService _passwordHashService;

        public PassengersController(ApplicationDbContext context, PasswordHashService passwordHashService)
        {
            _context = context;
            _passwordHashService = passwordHashService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Passenger>>> GetPassengers()
        {
            return await _context.Passengers.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Passenger>> GetPassenger(int id)
        {
            var passenger = await _context.Passengers.FindAsync(id);

            if (passenger == null)
                return NotFound();

            return passenger;
        }

        [HttpPost]
        public async Task<ActionResult<Passenger>> CreatePassenger(CreatePassengerDto dto)
        {
            var passenger = new Passenger
            {
                PassengerName = dto.PassengerName,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                Rating = dto.Rating,
                Password = _passwordHashService.HashPassword(dto.Password)
            };

            _context.Passengers.Add(passenger);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetPassenger), new { id = passenger.PassengerId }, passenger);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePassenger(int id, UpdatePassengerDto dto)
        {
            var passenger = await _context.Passengers.FindAsync(id);

            if (passenger == null)
                return NotFound();

            passenger.PassengerName = dto.PassengerName;
            passenger.Email = dto.Email;
            passenger.PhoneNumber = dto.PhoneNumber;

            if (!string.IsNullOrWhiteSpace(dto.Password))
            {
                passenger.Password = _passwordHashService.HashPassword(dto.Password);
            }

            await _context.SaveChangesAsync();

            return Ok(new
            {
                userId = passenger.PassengerId,
                name = passenger.PassengerName,
                email = passenger.Email,
                phoneNumber = passenger.PhoneNumber,
                rating = passenger.Rating,
                role = "Passenger"
            });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePassenger(int id)
        {
            var passenger = await _context.Passengers.FindAsync(id);

            if (passenger == null)
                return NotFound();

            _context.Passengers.Remove(passenger);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}