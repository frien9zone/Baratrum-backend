using System.ComponentModel.DataAnnotations;

namespace BaratrumApi.Models
{
    public class Passenger
    {
        [Key]
        public int PassengerId { get; set; }

        public string PassengerName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public double Rating { get; set; }
        public string Password { get; set; } = string.Empty;

        public ICollection<BookingRequest> BookingRequests { get; set; } = new List<BookingRequest>();
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
    }
}