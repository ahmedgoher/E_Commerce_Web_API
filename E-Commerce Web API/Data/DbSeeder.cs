using E_Commerce_Web_API.Models;
using Microsoft.AspNetCore.Identity;

namespace E_Commerce_Web_API.Data
{
    public class DbSeeder
    {
        public static async Task SeedRolesAndAdminAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            // 1. إنشاء الأدوار الأساسية
            if (!await roleManager.RoleExistsAsync("Admin"))
            {
                await roleManager.CreateAsync(new IdentityRole("Admin"));
            }

            if (!await roleManager.RoleExistsAsync("Customer"))
            {
                await roleManager.CreateAsync(new IdentityRole("Customer"));
            }

            // 2. إنشاء حساب Admin افتراضي (لو مش موجود)
            var adminEmail = "admin@shop.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                var newAdmin = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = "System Admin",
                    EmailConfirmed = true
                };

                // كلمة مرور تحقق شروط الـ Identity (حروف كبيرة وصغيرة وأرقام ورموز)
                var result = await userManager.CreateAsync(newAdmin, "Admin@123456");

                if (result.Succeeded)
                {
                    // ربط الأدمن بدور الـ Admin
                    await userManager.AddToRoleAsync(newAdmin, "Admin");
                }
            }
        }
    }
}
