
using AITicket.Models.Entities;
using Microsoft.AspNetCore.Identity;

namespace AITicket.API.Data
{
    public static class AdminSeeder
    {
        public static async Task CreateAdminAsync(
            IServiceProvider services,
            IConfiguration configuration)
        {
            using var scope = services.CreateScope();

            var roleManager = scope.ServiceProvider
                .GetRequiredService<RoleManager<IdentityRole>>();

            var userManager = scope.ServiceProvider
                .GetRequiredService<UserManager<User>>();

            const string roleName = "Admin";

            if (!await roleManager.RoleExistsAsync(roleName))
            {
                var roleResult = await roleManager.CreateAsync(
                    new IdentityRole(roleName));

                if (!roleResult.Succeeded)
                    throw new Exception(string.Join(", ",
                        roleResult.Errors.Select(e => e.Description)));
            }

            var email = configuration["AdminSetup:Email"];
            var password = configuration["AdminSetup:Password"];
            var fullName = configuration["AdminSetup:FullName"];

            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(fullName))
            {
                throw new InvalidOperationException(
                    "Admin setup configuration is missing.");
            }

            var admin = await userManager.FindByEmailAsync(email);

            if (admin == null)
            {
                admin = new User
                {
                    UserName = email,
                    Email = email,
                    FullName = fullName,
                    EmailConfirmed = true,
                    IsActive = true
                };

                var createResult = await userManager.CreateAsync(
                    admin, password);

                if (!createResult.Succeeded)
                    throw new Exception(string.Join(", ",
                        createResult.Errors.Select(e => e.Description)));
            }

            if (!await userManager.IsInRoleAsync(admin, roleName))
            {
                var roleResult = await userManager.AddToRoleAsync(
                    admin, roleName);

                if (!roleResult.Succeeded)
                    throw new Exception(string.Join(", ",
                        roleResult.Errors.Select(e => e.Description)));
            }
        }
    }
}
