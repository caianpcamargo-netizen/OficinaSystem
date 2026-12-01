using Microsoft.Extensions.DependencyInjection;
using OficinaSystem.Application.Analise;
using OficinaSystem.Application.Cadastros;
using OficinaSystem.Application.Estoque;
using OficinaSystem.Application.OrdensServico;

namespace OficinaSystem.Application;

public static class DependencyInjection
{
    // Registra os serviços da camada de aplicação (usado pela Web e pela API)
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<OrdemServicoService>();
        services.AddScoped<PecaService>();
        services.AddScoped<EstoqueService>();
        services.AddScoped<ProprietarioService>();
        services.AddScoped<VeiculoService>();
        services.AddScoped<MecanicoService>();
        services.AddScoped<AnaliseService>();
        return services;
    }
}
