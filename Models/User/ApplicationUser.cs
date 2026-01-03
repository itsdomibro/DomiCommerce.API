using Microsoft.AspNetCore.Identity;

namespace DomiCommerce.API.Models.User
{
    public class ApplicationUser : IdentityUser
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
    }
}
