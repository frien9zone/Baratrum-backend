namespace BaratrumApi.DTOs
{
    public class UpdatePassengerDto
    {
        public string PassengerName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}