using System.ComponentModel.DataAnnotations;

namespace BaratrumApi.Models
{
    public class AdminAction
    {
        [Key]
        public int ActionId { get; set; }

        public int AdminId { get; set; }
        public int? TripId { get; set; }
        public int? ReviewId { get; set; }
        public int? PassengerId { get; set; }
        public int? DriverId { get; set; }

        public string ActionType { get; set; } = string.Empty;

        public Admin? Admin { get; set; }
        public Trip? Trip { get; set; }
        public Review? Review { get; set; }
        public Passenger? Passenger { get; set; }
        public Driver? Driver { get; set; }
    }
}