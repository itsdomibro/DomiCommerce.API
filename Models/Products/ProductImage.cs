namespace DomiCommerce.API.Models.Products
{
    public class ProductImage
    {
        public Guid ImageId { get; set; }

        public Guid ProductId { get; set; }
        public Product Product { get; set; }

        public string ImageUrl { get; set; }
        public bool IsPrimary { get; set; }
    }
}
