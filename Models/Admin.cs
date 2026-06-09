using System.ComponentModel.DataAnnotations;

namespace BaratrumApi.Models
{
    public class Admin
    {
        [Key]
        public int AdminId { get; set; }

        public string AdminName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;

        public ICollection<AdminAction> AdminActions { get; set; } = new List<AdminAction>();
    }
}