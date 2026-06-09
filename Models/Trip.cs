using System.ComponentModel.DataAnnotations;

namespace BaratrumApi.Models
{
    public class Trip
    {
        [Key]
        public int TripId { get; set; }

        public int DriverId { get; set; }
        public int? AutoId { get; set; }

        public string Origin { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public DateTime DepartureDate { get; set; }

        public int AvailableSeats { get; set; }
        public decimal Price { get; set; }

        public string Description { get; set; } = string.Empty;
        public string Status { get; set; } = "Open";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Driver? Driver { get; set; }
        public Auto? Auto { get; set; }

        public ICollection<BookingRequest> BookingRequests { get; set; } = new List<BookingRequest>();
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
    }
}