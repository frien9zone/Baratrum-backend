using BaratrumApi.Data;
using BaratrumApi.DTOs;
using BaratrumApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BaratrumApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TripsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public TripsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetTrips()
        {
            var trips = await _context.Trips
                .Include(t => t.Driver)
                .Include(t => t.Auto)
                .Include(t => t.BookingRequests)
                .Select(t => new
                {
                    t.TripId,
                    t.DriverId,
                    t.AutoId,
                    t.Origin,
                    t.Destination,
                    t.DepartureDate,
                    t.AvailableSeats,
                    t.Price,
                    t.Description,
                    t.Status,
                    t.CreatedAt,

                    Driver = t.Driver == null ? null : new
                    {
                        t.Driver.DriverId,
                        t.Driver.DriverName,
                        t.Driver.Email,
                        t.Driver.PhoneNumber,
                        t.Driver.Rating
                    },

                    Auto = t.Auto == null ? null : new
                    {
                        t.Auto.AutoId,
                        t.Auto.Model,
                        t.Auto.Color,
                        t.Auto.Year,
                        t.Auto.LicensePlate
                    }
                })
                .ToListAsync();

            return Ok(trips);
        }

        [HttpGet("driver/{driverId}")]
        public async Task<ActionResult<IEnumerable<object>>> GetTripsByDriver(int driverId)
        {
            var trips = await _context.Trips
                .Where(t => t.DriverId == driverId)
                .Include(t => t.Auto)
                .Select(t => new
                {
                    t.TripId,
                    t.DriverId,
                    t.AutoId,
                    t.Origin,
                    t.Destination,
                    t.DepartureDate,
                    t.AvailableSeats,
                    t.Price,
                    t.Description,
                    t.Status,
                    t.CreatedAt,

                    Auto = t.Auto == null ? null : new
                    {
                        t.Auto.AutoId,
                        t.Auto.Model,
                        t.Auto.Color,
                        t.Auto.Year,
                        t.Auto.LicensePlate
                    }
                })
                .ToListAsync();

            return Ok(trips);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<object>> GetTrip(int id)
        {
            var trip = await _context.Trips
                .Include(t => t.Driver)
                .Include(t => t.Auto)
                .Include(t => t.BookingRequests)
                .Where(t => t.TripId == id)
                .Select(t => new
                {
                    t.TripId,
                    t.DriverId,
                    t.AutoId,
                    t.Origin,
                    t.Destination,
                    t.DepartureDate,
                    t.AvailableSeats,
                    t.Price,
                    t.Description,
                    t.Status,
                    t.CreatedAt,

                    Driver = t.Driver == null ? null : new
                    {
                        t.Driver.DriverId,
                        t.Driver.DriverName,
                        t.Driver.Email,
                        t.Driver.PhoneNumber,
                        t.Driver.Rating
                    },

                    Auto = t.Auto == null ? null : new
                    {
                        t.Auto.AutoId,
                        t.Auto.Model,
                        t.Auto.Color,
                        t.Auto.Year,
                        t.Auto.LicensePlate
                    }
                })
                .FirstOrDefaultAsync();

            if (trip == null)
                return NotFound();

            return Ok(trip);
        }

        [HttpPost]
        public async Task<ActionResult<Trip>> CreateTrip(CreateTripDto dto)
        {
            var driverExists = await _context.Drivers.AnyAsync(d => d.DriverId == dto.DriverId);

            if (!driverExists)
                return BadRequest("Driver does not exist.");

            if (dto.AutoId != null)
            {
                var autoBelongsToDriver = await _context.Autos
                    .AnyAsync(a => a.AutoId == dto.AutoId && a.DriverId == dto.DriverId);

                if (!autoBelongsToDriver)
                    return BadRequest("Selected auto does not belong to this driver.");
            }

            var trip = new Trip
            {
                DriverId = dto.DriverId,
                AutoId = dto.AutoId,
                Origin = dto.Origin,
                Destination = dto.Destination,
                DepartureDate = dto.DepartureDate,
                AvailableSeats = dto.AvailableSeats,
                Price = dto.Price,
                Description = dto.Description,
                Status = "Open",
                CreatedAt = DateTime.UtcNow
            };

            _context.Trips.Add(trip);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetTrip), new { id = trip.TripId }, trip);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTrip(int id, CreateTripDto dto)
        {
            var trip = await _context.Trips.FindAsync(id);

            if (trip == null)
                return NotFound();

            if (dto.AutoId != null)
            {
                var autoBelongsToDriver = await _context.Autos
                    .AnyAsync(a => a.AutoId == dto.AutoId && a.DriverId == dto.DriverId);

                if (!autoBelongsToDriver)
                    return BadRequest("Selected auto does not belong to this driver.");
            }

            trip.DriverId = dto.DriverId;
            trip.AutoId = dto.AutoId;
            trip.Origin = dto.Origin;
            trip.Destination = dto.Destination;
            trip.DepartureDate = dto.DepartureDate;
            trip.AvailableSeats = dto.AvailableSeats;
            trip.Price = dto.Price;
            trip.Description = dto.Description;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpPatch("{id}/cancel")]
        public async Task<IActionResult> CancelTrip(int id)
        {
            var trip = await _context.Trips.FindAsync(id);

            if (trip == null)
                return NotFound();

            trip.Status = "Canceled";
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTrip(int id)
        {
            var trip = await _context.Trips.FindAsync(id);

            if (trip == null)
                return NotFound();

            _context.Trips.Remove(trip);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}