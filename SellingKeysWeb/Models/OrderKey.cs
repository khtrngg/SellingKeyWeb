namespace SellingKeysWeb.Models
{
    public class OrderKey
    {
        public int Id { get; set; }

        public int OrderId { get; set; }
        public Order? Order { get; set; }

        public int ProductKeyId { get; set; }
        public ProductKey? ProductKey { get; set; }
    }
}
