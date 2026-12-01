using OficinaSystem.Mobile.Services;
using OficinaSystem.Mobile.Views;

namespace OficinaSystem.Mobile;

public partial class AppShell : Shell
{
    private readonly SessaoService _sessao;
    private readonly ApiClient _api;
    private bool _iniciado;

    public AppShell(SessaoService sessao, ApiClient api)
    {
        InitializeComponent();
        _sessao = sessao;
        _api = api;

        // Telas abertas por navegação (empilhadas sobre a lista)
        Routing.RegisterRoute("detalhe", typeof(DetalheOrdemPage));
        Routing.RegisterRoute("orcamento", typeof(OrcamentoPage));
    }

    // Se existe uma sessão salva no aparelho e o servidor ainda a reconhece, pula o login.
    // Sem internet, entra mesmo assim (modo offline com os dados salvos).
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (_iniciado)
            return;

        _iniciado = true;
        if (!await _sessao.RestaurarAsync())
            return;

        try
        {
            await _api.ObterUsuarioAsync();
        }
        catch (ApiException)
        {
            _sessao.Sair();
            return;
        }
        catch (SemConexaoException)
        {
        }

        await GoToAsync("//ordens");
    }
}
