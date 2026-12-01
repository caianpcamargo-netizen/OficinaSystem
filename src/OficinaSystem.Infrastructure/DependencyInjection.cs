using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OficinaSystem.Application.Abstractions;
using OficinaSystem.Infrastructure.Identity;
using OficinaSystem.Infrastructure.Persistence;

namespace OficinaSystem.Infrastructure;

public static class DependencyInjection
{
    // Registra banco de dados e serviços de infraestrutura.
    // O host (Web ou API) deve registrar sua própria implementação de IUsuarioAtual e o Identity.
    //
    // BancoDeDados:Provedor = "SqlServer" (padrão) ou "InMemory" (demonstração, sem instalar banco)
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var provedor = configuration["BancoDeDados:Provedor"] ?? "SqlServer";

        if (provedor.Equals("InMemory", StringComparison.OrdinalIgnoreCase))
        {
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseInMemoryDatabase("OficinaSystemDemo"));
        }
        else
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' não configurada.");

            services.AddScoped<UsuarioSessionContextInterceptor>();
            services.AddDbContext<ApplicationDbContext>((provider, options) =>
                options.UseSqlServer(connectionString, sql => sql.EnableRetryOnFailure(3))
                       .AddInterceptors(provider.GetRequiredService<UsuarioSessionContextInterceptor>()));
        }

        services.AddScoped<IApplicationDbContext>(provider => provider.GetRequiredService<ApplicationDbContext>());
        services.AddScoped<IIdentityService, IdentityService>();

        return services;
    }
}
