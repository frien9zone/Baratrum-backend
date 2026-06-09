namespace BaratrumApi.DTOs
{
    public class CreatePassengerDto
    {
        public string PassengerName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public double Rating { get; set; }
        public string Password { get; set; } = string.Empty;
    }
}