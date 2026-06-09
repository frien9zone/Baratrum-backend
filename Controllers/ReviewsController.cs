using BaratrumApi.Data;
using BaratrumApi.DTOs;
using BaratrumApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BaratrumApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ReviewsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Review>>> GetReviews()
        {
            return await _context.Reviews
                .Include(r => r.Passenger)
                .Include(r => r.Driver)
                .Include(r => r.Trip)
                .ToListAsync();
        }

        [HttpPost]
        public async Task<ActionResult<Review>> CreateReview(CreateReviewDto dto)
        {
            var review = new Review
            {
                TripId = dto.TripId,
                PassengerId = dto.PassengerId,
                DriverId = dto.DriverId,
                Description = dto.Description,
                Rating = dto.Rating,
                ReviewDate = DateTime.UtcNow
            };

            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();

            return Ok(review);
        }
    }
}