using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OficinaSystem.Mobile.Services;

namespace OficinaSystem.Mobile.ViewModels;

public partial class LoginViewModel : ViewModelBase
{
    private readonly ApiClient _api;
    private readonly SessaoService _sessao;
    private readonly ConfiguracaoApi _config;
    private readonly CacheLocal _cache;

    [ObservableProperty] private string _email = string.Empty;
    [ObservableProperty] private string _senha = string.Empty;
    [ObservableProperty] private string _servidor;
    [ObservableProperty] private bool _mostrarServidor;

    // Contas criadas pelos dados de demonstração do servidor
    public List<string> ContasDemo { get; } = new()
    {
        "cliente1@teste.com", "cliente2@teste.com", "cliente3@teste.com",
        "mecanico1@teste.com", "mecanico2@teste.com", "mecanico4@teste.com"
    };

    public LoginViewModel(ApiClient api, SessaoService sessao, ConfiguracaoApi config, CacheLocal cache)
    {
        _api = api;
        _sessao = sessao;
        _config = config;
        _cache = cache;
        _servidor = config.Endereco;
    }

    [RelayCommand]
    private void UsarContaDemo(string email)
    {
        Email = email;
        Senha = "Oficina@123";
    }

    [RelayCommand]
    private void AlternarServidor() => MostrarServidor = !MostrarServidor;

    [RelayCommand]
    private async Task EntrarAsync()
    {
        if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Senha))
        {
            await AlertaAsync("Login", "Informe o e-mail e a senha.");
            return;
        }

        await ExecutarAsync(async () =>
        {
            _config.Endereco = Servidor;
            var usuario = await _api.LoginAsync(Email.Trim(), Senha);

            if (usuario.Perfil is not ("Cliente" or "Mecanico"))
            {
                await AlertaAsync("Login", "O aplicativo é para clientes e mecânicos. A administração usa o sistema web.");
                return;
            }

            _cache.Limpar();
            await _sessao.SalvarAsync(usuario);
            Senha = string.Empty;
            await Shell.Current.GoToAsync("//ordens");
        });
    }
}
