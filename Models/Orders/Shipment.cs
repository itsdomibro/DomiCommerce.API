using DomiCommerce.API.Enums;

namespace DomiCommerce.API.Models.Orders
{
    public class Shipment
    {
        public Guid ShipmentId { get; set; }

        public Guid OrderId { get; set; }
        public Order Order { get; set; }
        
        public string Courier { get; set; }
        public string TrackingNumber { get; set; }
        public ShipmentStatus Status { get; set; }
    }
}
