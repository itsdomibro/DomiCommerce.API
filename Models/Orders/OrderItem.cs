using DomiCommerce.API.Models.Products;

namespace DomiCommerce.API.Models.Orders
{
    public class OrderItem
    {
        public Guid ItemId { get; set; }

        public Guid OrderId { get; set; }
        public Order Order { get; set; }

        public Guid ProductId { get; set; }
        public Product Product { get; set; }

        public string ProductNameSnapshot { get; set; }
        public decimal PriceSnapshot { get; set; }
        public int Quantity { get; set; }
    }
}
