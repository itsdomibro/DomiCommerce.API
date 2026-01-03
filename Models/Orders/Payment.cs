using DomiCommerce.API.Enums;

namespace DomiCommerce.API.Models.Orders
{
    public class Payment
    {
        public Guid PaymentId { get; set; }

        public Guid OrderId { get; set; }
        public Order Order { get; set; }

        public string Provider { get; set; }
        public decimal Amount { get; set; }
        public PaymentStatus Status { get; set; }
        public string? TransactionId { get; set; }
        public DateTime? PaidAt { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
