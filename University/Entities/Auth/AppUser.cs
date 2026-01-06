using Microsoft.AspNetCore.Identity;

namespace University.Entities.Auth
{
    public class AppUser<Guid>:IdentityUser
    {
        public string FullName { get; set; }
    }
}
