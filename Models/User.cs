using Microsoft.AspNetCore.Identity;

namespace Instagram.Models
{
    public class User  : IdentityUser<int>
    {
        public string? Name { get; set; }
        public string? Avatar { get; set; }
        public string? Description { get; set; }
        public string? Gender { get; set; }

        public int CountSubscriber { get; set; } 
        public int CountSubscription { get; set; }
        public int CountPublication { get; set; }
    }
}
