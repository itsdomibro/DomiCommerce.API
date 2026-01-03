using DomiCommerce.API.Enums;
using DomiCommerce.API.Models.User;

namespace DomiCommerce.API.Models.Orders
{
    public class Order
    {
        public Guid OrderId { get; set; }

        public string UserId { get; set; }
        public ApplicationUser User { get; set; }

        public string AddressSnapshot { get; set; }
        public string? CouponCode { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal TotalAmountBeforeDiscount { get; set; }
        public decimal TotalAmountAfterDiscount { get; set; }
        public OrderStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
