using System.ComponentModel.DataAnnotations;

namespace BaratrumApi.Models
{
    public class Driver
    {
        [Key]
        public int DriverId { get; set; }

        public string DriverName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public double Rating { get; set; }
        public string Password { get; set; } = string.Empty;



        public ICollection<Trip> Trips { get; set; } = new List<Trip>();
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
        public ICollection<Auto> Autos { get; set; } = new List<Auto>();
    }
}