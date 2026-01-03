using DomiCommerce.API.Enums;

namespace DomiCommerce.API.Models.Products
{
    public class Coupon
    {
        public Guid CouponId { get; set; }

        public string Code { get; set; }
        public DiscountType Type { get; set; }
        public decimal DiscountValue { get; set; }
        public decimal? MaxDiscountAmount { get; set; }
        public decimal? MinOrderAmount { get; set; }
        public int? UsageLimit { get; set; }
        public int UsedCount { get; set; }
        public DateTime ExpiryDate { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
