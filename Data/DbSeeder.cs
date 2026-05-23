using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace OficinaSystem.Data
{
    public static class DbSeeder
    {
        // Executa o seed quando a aplicação sobe
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();

            // Garante que o banco está criado e migrado
            await context.Database.MigrateAsync();

            // 1) Cria as roles se não existirem
            string[] roles = { "Admin", "Mecanico", "Cliente" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // 2) Cria o primeiro usuário admin se não existir
            const string adminEmail = "admin@oficina.com";
            const string adminSenha = "Admin@123";

            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                adminUser = new IdentityUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(adminUser, adminSenha);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }
            else
            {
                // Garante que o admin tem a role (caso o seed seja rodado depois)
                if (!await userManager.IsInRoleAsync(adminUser, "Admin"))
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }
        }
    }
}