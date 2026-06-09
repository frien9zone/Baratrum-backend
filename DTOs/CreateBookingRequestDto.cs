namespace BaratrumApi.DTOs
{
    public class CreateBookingRequestDto
    {
        public int TripId { get; set; }
        public int PassengerId { get; set; }
        public int SeatsCount { get; set; } = 1;
        public string Comment { get; set; } = string.Empty;
    }
}