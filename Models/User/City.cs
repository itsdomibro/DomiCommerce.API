namespace DomiCommerce.API.Models
{
    public class City
    {
        public Guid CityId { get; set; }

        public Guid ProvinceId { get; set; }
        public Province Province { get; set; }

        public string Name { get; set; }

        public ICollection<Address> Addresses { get; set; } = new List<Address>();
    }
}
