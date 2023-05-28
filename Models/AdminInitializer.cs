using Microsoft.AspNetCore.Identity;

namespace Instagram.Models
{
    public class AdminInitializer
    {
        public static async Task SeedAdminUser(RoleManager<IdentityRole<int>> roleManager, UserManager<User> userManager)
        {
            string adminEmail = "admin@admin.com";
            string adminPassword = "1QWE@qwe";
            string adminLogin = "admin";

            var roles = new[] { "admin", "user" };

            foreach (var role in roles)
            {
                if(await roleManager.FindByNameAsync(role) is null)
                {
                    await roleManager.CreateAsync(new IdentityRole<int>(role));
                }
            }

            if(await userManager.FindByNameAsync(adminEmail) == null)
            {
                User admin = new User
                {
                    Email = adminEmail,
                    UserName = adminLogin,
                    Avatar = "/Avatars/admin.jpg"
                };

                var result = await userManager.CreateAsync(admin, adminPassword);

                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(admin, "admin");
                }
            }
        }
    }
}
