namespace BaratrumApi.DTOs
{
    public class CreateTripDto
    {
        public int DriverId { get; set; }
        public int? AutoId { get; set; }

        public string Origin { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public DateTime DepartureDate { get; set; }

        public int AvailableSeats { get; set; }
        public decimal Price { get; set; }

        public string Description { get; set; } = string.Empty;
    }
}