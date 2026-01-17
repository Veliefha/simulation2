using Microsoft.AspNetCore.Identity;

namespace cctv.Models.Base
{
    public class AppUser : IdentityUser
    {
        public string Name { get; set; }
        public string Surname { get; set; }
    }
}

