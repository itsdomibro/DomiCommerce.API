namespace DomiCommerce.API.Models
{
    public class ProductImage
    {
        public Guid ProductImageId { get; set; }

        public Guid ProductId { get; set; }
        public Product Product { get; set; }

        public string ImageUrl { get; set; }
        public bool IsPrimary { get; set; }
    }
}
