namespace DomiCommerce.API.Models.Products
{
    public class InventoryLog
    {
        public Guid LogId { get; set; }

        public Guid ProductId { get; set; }
        public Product Product { get; set; }

        public int ChangeAmount { get; set; }
        public string? Reason { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
