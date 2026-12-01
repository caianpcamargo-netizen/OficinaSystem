using Microsoft.Extensions.Logging;
using OficinaSystem.Mobile.Services;
using OficinaSystem.Mobile.ViewModels;
using OficinaSystem.Mobile.Views;

namespace OficinaSystem.Mobile;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        // Serviços (uma instância para o app inteiro)
        builder.Services.AddSingleton<ConfiguracaoApi>();
        builder.Services.AddSingleton<SessaoService>();
        builder.Services.AddSingleton<CacheLocal>();
        builder.Services.AddSingleton<ApiClient>();
        builder.Services.AddSingleton<AppShell>();

        // Telas e ViewModels (MVVM)
        builder.Services.AddTransient<LoginViewModel>();
        builder.Services.AddTransient<LoginPage>();
        builder.Services.AddTransient<OrdensViewModel>();
        builder.Services.AddTransient<OrdensPage>();
        builder.Services.AddTransient<DetalheOrdemViewModel>();
        builder.Services.AddTransient<DetalheOrdemPage>();
        builder.Services.AddTransient<OrcamentoViewModel>();
        builder.Services.AddTransient<OrcamentoPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
