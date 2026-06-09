namespace BaratrumApi.DTOs
{
    public class CreateReviewDto
    {
        public int TripId { get; set; }
        public int PassengerId { get; set; }
        public int DriverId { get; set; }
        public string Description { get; set; } = string.Empty;
        public int Rating { get; set; }
    }
}