namespace DomiCommerce.API.Models.Products
{
    public class Product
    {
        public Guid ProductId { get; set; }

        public string Name { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        
        public Guid CategoryId { get; set; }
        public Category Category { get; set; }
        
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
