using BaratrumApi.Data;
using BaratrumApi.DTOs;
using BaratrumApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BaratrumApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingRequestsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public BookingRequestsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetBookingRequests()
        {
            var requests = await _context.BookingRequests
                .Include(br => br.Passenger)
                .Include(br => br.Trip)
                .ThenInclude(t => t.Driver)
                .Select(br => new
                {
                    br.RequestId,
                    br.TripId,
                    br.PassengerId,
                    br.SeatsCount,
                    br.Status,
                    br.RequestedDate,
                    br.Comment,

                    Passenger = br.Passenger == null ? null : new
                    {
                        br.Passenger.PassengerId,
                        br.Passenger.PassengerName,
                        br.Passenger.Email,
                        br.Passenger.PhoneNumber,
                        br.Passenger.Rating
                    },

                    Trip = br.Trip == null ? null : new
                    {
                        br.Trip.TripId,
                        br.Trip.DriverId,
                        br.Trip.AutoId,
                        br.Trip.Origin,
                        br.Trip.Destination,
                        br.Trip.DepartureDate,
                        br.Trip.AvailableSeats,
                        br.Trip.Price,
                        br.Trip.Description,
                        br.Trip.Status,

                        Driver = br.Trip.Driver == null ? null : new
                        {
                            br.Trip.Driver.DriverId,
                            br.Trip.Driver.DriverName,
                            br.Trip.Driver.Email,
                            br.Trip.Driver.PhoneNumber,
                            br.Trip.Driver.Rating
                        }
                    }
                })
                .ToListAsync();

            return Ok(requests);
        }

        [HttpGet("driver/{driverId}")]
        public async Task<ActionResult<IEnumerable<object>>> GetRequestsByDriver(int driverId)
        {
            var requests = await _context.BookingRequests
                .Include(br => br.Passenger)
                .Include(br => br.Trip)
                .Where(br => br.Trip != null && br.Trip.DriverId == driverId)
                .Select(br => new
                {
                    br.RequestId,
                    br.TripId,
                    br.PassengerId,
                    br.SeatsCount,
                    br.Status,
                    br.RequestedDate,
                    br.Comment,

                    Passenger = br.Passenger == null ? null : new
                    {
                        br.Passenger.PassengerId,
                        br.Passenger.PassengerName,
                        br.Passenger.Email,
                        br.Passenger.PhoneNumber,
                        br.Passenger.Rating
                    },

                    Trip = br.Trip == null ? null : new
                    {
                        br.Trip.TripId,
                        br.Trip.Origin,
                        br.Trip.Destination,
                        br.Trip.DepartureDate,
                        br.Trip.AvailableSeats,
                        br.Trip.Price,
                        br.Trip.Description,
                        br.Trip.Status
                    }
                })
                .ToListAsync();

            return Ok(requests);
        }

        [HttpGet("passenger/{passengerId}")]
        public async Task<ActionResult<IEnumerable<object>>> GetRequestsByPassenger(int passengerId)
        {
            var requests = await _context.BookingRequests
                .Include(br => br.Trip)
                .ThenInclude(t => t.Driver)
                .Include(br => br.Trip)
                .ThenInclude(t => t.Auto)
                .Where(br => br.PassengerId == passengerId)
                .Select(br => new
                {
                    br.RequestId,
                    br.TripId,
                    br.PassengerId,
                    br.SeatsCount,
                    br.Status,
                    br.RequestedDate,
                    br.Comment,

                    Trip = br.Trip == null ? null : new
                    {
                        br.Trip.TripId,
                        br.Trip.DriverId,
                        br.Trip.AutoId,
                        br.Trip.Origin,
                        br.Trip.Destination,
                        br.Trip.DepartureDate,
                        br.Trip.AvailableSeats,
                        br.Trip.Price,
                        br.Trip.Description,
                        br.Trip.Status,

                        Driver = br.Trip.Driver == null ? null : new
                        {
                            br.Trip.Driver.DriverId,
                            br.Trip.Driver.DriverName,
                            br.Trip.Driver.Email,
                            br.Trip.Driver.PhoneNumber,
                            br.Trip.Driver.Rating
                        },

                        Auto = br.Trip.Auto == null ? null : new
                        {
                            br.Trip.Auto.AutoId,
                            br.Trip.Auto.Model,
                            br.Trip.Auto.Color,
                            br.Trip.Auto.Year,
                            br.Trip.Auto.LicensePlate
                        }
                    }
                })
                .ToListAsync();

            return Ok(requests);
        }

        [HttpPost]
        public async Task<ActionResult<BookingRequest>> CreateBookingRequest(CreateBookingRequestDto dto)
        {
            var trip = await _context.Trips.FindAsync(dto.TripId);

            if (trip == null)
                return BadRequest("Trip does not exist.");

            if (trip.AvailableSeats < dto.SeatsCount)
                return BadRequest("Not enough available seats.");

            var alreadyExists = await _context.BookingRequests.AnyAsync(br =>
                br.TripId == dto.TripId &&
                br.PassengerId == dto.PassengerId &&
                br.Status != "Rejected" &&
                br.Status != "Canceled");

            if (alreadyExists)
                return BadRequest("Booking request already exists.");

            var request = new BookingRequest
            {
                TripId = dto.TripId,
                PassengerId = dto.PassengerId,
                SeatsCount = dto.SeatsCount,
                Comment = dto.Comment,
                Status = "Pending",
                RequestedDate = DateTime.UtcNow
            };

            _context.BookingRequests.Add(request);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                request.RequestId,
                request.TripId,
                request.PassengerId,
                request.SeatsCount,
                request.Status,
                request.RequestedDate,
                request.Comment
            });
        }

        [HttpPatch("{id}/approve")]
        public async Task<IActionResult> ApproveRequest(int id)
        {
            var request = await _context.BookingRequests
                .Include(br => br.Trip)
                .FirstOrDefaultAsync(br => br.RequestId == id);

            if (request == null)
                return NotFound();

            if (request.Trip == null)
                return BadRequest("Trip not found.");

            if (request.Status != "Pending")
                return BadRequest("Only pending requests can be approved.");

            if (request.Trip.AvailableSeats < request.SeatsCount)
                return BadRequest("Not enough available seats.");

            request.Status = "Approved";
            request.Trip.AvailableSeats -= request.SeatsCount;

            if (request.Trip.AvailableSeats == 0)
                request.Trip.Status = "Filled";

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpPatch("{id}/reject")]
        public async Task<IActionResult> RejectRequest(int id)
        {
            var request = await _context.BookingRequests.FindAsync(id);

            if (request == null)
                return NotFound();

            request.Status = "Rejected";
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpPatch("{id}/cancel")]
        public async Task<IActionResult> CancelRequest(int id)
        {
            var request = await _context.BookingRequests
                .Include(br => br.Trip)
                .FirstOrDefaultAsync(br => br.RequestId == id);

            if (request == null)
                return NotFound();

            if (request.Status == "Canceled")
                return BadRequest("Request is already canceled.");

            if (request.Status == "Approved" && request.Trip != null)
            {
                request.Trip.AvailableSeats += request.SeatsCount;

                if (request.Trip.Status == "Filled")
                    request.Trip.Status = "Open";
            }

            request.Status = "Canceled";
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}