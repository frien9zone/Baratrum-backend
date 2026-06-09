using System.ComponentModel.DataAnnotations;

namespace BaratrumApi.Models
{
    public class BookingRequest
    {
        [Key]
        public int RequestId { get; set; }

        public int TripId { get; set; }
        public int PassengerId { get; set; }

        public int SeatsCount { get; set; } = 1;

        public string Status { get; set; } = "Pending";
        public DateTime RequestedDate { get; set; } = DateTime.UtcNow;
        public string Comment { get; set; } = string.Empty;

        public Trip? Trip { get; set; }
        public Passenger? Passenger { get; set; }
    }
}