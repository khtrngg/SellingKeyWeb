using System.ComponentModel.DataAnnotations;

namespace SellingKeysWeb.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        public string Username { get; set; }

        [Required]
        public string Password { get; set; }

        [EmailAddress]
        public string Email { get; set; }

        public string Role { get; set; } = "User"; // hoặc "Admin"

        public ICollection<Order>? Orders { get; set; }
    }
}
