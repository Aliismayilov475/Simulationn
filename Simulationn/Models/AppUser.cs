using Microsoft.AspNetCore.Identity;

namespace Mpa201.Models
{
    public class AppUser : IdentityUser
    {
        public string Fullname { get; set; } = string.Empty;
    }
}
