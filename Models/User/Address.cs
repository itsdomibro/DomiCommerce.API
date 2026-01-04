namespace DomiCommerce.API.Models
{
    public class Address
    {
        public Guid AddressId { get; set; }

        public string ApplicationUserId { get; set; }
        public ApplicationUser ApplicationUser { get; set; }

        public string RecipientName { get; set; }
        public string PhoneNumber { get; set; }
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        
        public Guid CityId { get; set; }
        public City City { get; set; }
        
        public Guid ProvinceId { get; set; }
        public Province Province { get; set; }

        public string PostalCode { get; set; }
        public bool IsDefault { get; set; }
    }
}
