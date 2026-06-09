using BaratrumApi.Data;
using BaratrumApi.DTOs;
using BaratrumApi.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BaratrumApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly PasswordHashService _passwordHashService;

        public AuthController(ApplicationDbContext context, PasswordHashService passwordHashService)
        {
            _context = context;
            _passwordHashService = passwordHashService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            if (dto.Role == "Passenger")
            {
                var passenger = await _context.Passengers
                    .FirstOrDefaultAsync(p => p.Email == dto.Email);

                if (passenger == null ||
                    !_passwordHashService.VerifyPassword(dto.Password, passenger.Password))
                    return Unauthorized();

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

            if (dto.Role == "Driver")
            {
                var driver = await _context.Drivers
                    .FirstOrDefaultAsync(d => d.Email == dto.Email);

                if (driver == null ||
                    !_passwordHashService.VerifyPassword(dto.Password, driver.Password))
                    return Unauthorized();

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

            if (dto.Role == "Admin")
            {
                var admin = await _context.Admins
                    .FirstOrDefaultAsync(a => a.Email == dto.Email);

                if (admin == null ||
                    !_passwordHashService.VerifyPassword(dto.Password, admin.Password))
                    return Unauthorized();

                return Ok(new
                {
                    userId = admin.AdminId,
                    name = admin.AdminName,
                    email = admin.Email,
                    role = "Admin"
                });
            }

            return Unauthorized();
        }
    }
}