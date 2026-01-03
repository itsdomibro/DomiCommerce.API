using DomiCommerce.API.Models.User;

namespace DomiCommerce.API.Models.Carts
{
    public class Cart
    {
        public Guid CartId { get; set; }

        public string UserId { get; set; }
        public ApplicationUser User { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}
