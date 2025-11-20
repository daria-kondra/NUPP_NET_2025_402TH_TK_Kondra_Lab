using Microsoft.AspNetCore.Identity;

namespace StadiumSystem.Infrastructure.Models
{
   
    public class StadiumUser : IdentityUser
    {
        public string? FullName { get; set; }
    }
}