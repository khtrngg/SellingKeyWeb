using System.ComponentModel.DataAnnotations.Schema;

namespace SellingKeysWeb.Models
{
    public class Order
    {
        public int Id { get; set; }

        public string UserId { get; set; } = null!;
        public ApplicationUser? User { get; set; }

        public DateTime OrderDate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalPrice { get; set; }

        public List<OrderDetail> OrderDetails { get; set; } = new();

        // ✅ THÊM DÒNG NÀY để ánh xạ các key của đơn hàng
        public List<OrderKey> OrderKeys { get; set; } = new();
    }
}
