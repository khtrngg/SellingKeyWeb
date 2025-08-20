using System.ComponentModel.DataAnnotations;

namespace SellingKeysWeb.Models
{
    public class ProductKey
    {
        public int Id { get; set; }

        [Required]
        public string KeyCode { get; set; } = string.Empty; // ✅ Khắc phục CS8618

        public bool IsUsed { get; set; } = false; // ✅ Đồng bộ đúng tên property

        public int ProductId { get; set; }
        public Product? Product { get; set; }

        public bool IsDeleted { get; set; } = false;
    }
}
