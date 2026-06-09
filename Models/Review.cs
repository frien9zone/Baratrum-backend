using System.ComponentModel.DataAnnotations;

namespace BaratrumApi.Models
{
    public class Review
    {
        [Key]
        public int ReviewId { get; set; }

        public int TripId { get; set; }
        public int PassengerId { get; set; }
        public int DriverId { get; set; }

        public string Description { get; set; } = string.Empty;
        public DateTime ReviewDate { get; set; } = DateTime.UtcNow;
        public int Rating { get; set; }

        public Trip? Trip { get; set; }
        public Passenger? Passenger { get; set; }
        public Driver? Driver { get; set; }
    }
}