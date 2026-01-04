namespace DomiCommerce.API.Models
{
    public class Province
    {
        public Guid ProvinceId { get; set; }
        public string Name { get; set; }

        public ICollection<City> Cities { get; set; } = new List<City>();
        public ICollection<Address> Addresses { get; set; } = new List<Address>();
    }
}
