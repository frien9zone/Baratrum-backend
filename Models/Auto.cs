using System.ComponentModel.DataAnnotations;

namespace BaratrumApi.Models
{
    public class Auto
    {
        [Key]
        public int AutoId { get; set; }

        public int DriverId { get; set; }

        public string Model { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
        public int Year { get; set; }
        public string LicensePlate { get; set; } = string.Empty;

        public Driver? Driver { get; set; }
    }
}