using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using OficinaSystem.Application.Common;

namespace OficinaSystem.Infrastructure.Persistence.Seed;

public static class DbSeeder
{
    // Executado na inicialização: aplica migrations, cria perfis, o admin inicial e (só em desenvolvimento) dados de demonstração
    public static async Task SeedAsync(IServiceProvider services)
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        var configuration = services.GetRequiredService<IConfiguration>();
        var environment = services.GetRequiredService<IHostEnvironment>();
        var logger = services.GetRequiredService<ILoggerFactory>().CreateLogger("DbSeeder");

        // SQL Server: aplica as migrations. Banco em memória (demonstração): só cria a estrutura.
        if (context.Database.IsRelational())
            await context.Database.MigrateAsync();
        else
            await context.Database.EnsureCreatedAsync();

        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var perfil in Perfis.Todos)
        {
            if (!await roleManager.RoleExistsAsync(perfil))
                await roleManager.CreateAsync(new IdentityRole(perfil));
        }

        await CriarAdminAsync(services, configuration, environment, logger);

        var seedDemo = configuration.GetValue("Seed:DadosDemo", environment.IsDevelopment());
        if (seedDemo)
            await DadosDemoSeeder.SeedAsync(services);
    }

    // Credenciais vêm da configuração (appsettings / User Secrets / variáveis de ambiente).
    // Valores padrão só existem em desenvolvimento.
    private static async Task CriarAdminAsync(IServiceProvider services, IConfiguration configuration, IHostEnvironment environment, ILogger logger)
    {
        var email = configuration["AdminPadrao:Email"] ?? (environment.IsDevelopment() ? "admin@oficina.com" : null);
        var senha = configuration["AdminPadrao:Senha"] ?? (environment.IsDevelopment() ? "Admin@123" : null);

        var userManager = services.GetRequiredService<UserManager<IdentityUser>>();

        if (email == null || senha == null)
        {
            if (!(await userManager.GetUsersInRoleAsync(Perfis.Admin)).Any())
                logger.LogWarning("Nenhum administrador cadastrado. Configure AdminPadrao:Email e AdminPadrao:Senha.");
            return;
        }

        var admin = await userManager.FindByEmailAsync(email);
        if (admin == null)
        {
            admin = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
            var resultado = await userManager.CreateAsync(admin, senha);
            if (!resultado.Succeeded)
            {
                logger.LogError("Falha ao criar admin: {Erros}", string.Join("; ", resultado.Errors.Select(e => e.Description)));
                return;
            }
        }

        if (!await userManager.IsInRoleAsync(admin, Perfis.Admin))
            await userManager.AddToRoleAsync(admin, Perfis.Admin);
    }
}
