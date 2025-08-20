using System.ComponentModel.DataAnnotations;

namespace SellingKeysWeb.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; } // 👉 EF sẽ tự sinh ID

        [Required]
        [Display(Name = "Tên danh mục")]
        public string Name { get; set; }

        public ICollection<Product>? Products { get; set; }
    }
}
