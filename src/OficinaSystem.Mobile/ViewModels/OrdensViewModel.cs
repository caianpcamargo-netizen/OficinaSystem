using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OficinaSystem.Contracts;
using OficinaSystem.Mobile.Services;

namespace OficinaSystem.Mobile.ViewModels;

// Lista de O.S. do usuário (cliente: os próprios serviços; mecânico: as O.S. atribuídas)
public partial class OrdensViewModel : ViewModelBase
{
    private const string ChaveCache = "ordens";

    private readonly ApiClient _api;
    private readonly SessaoService _sessao;
    private readonly CacheLocal _cache;

    public ObservableCollection<OrdemServicoResumoDto> Ordens { get; } = new();

    [ObservableProperty] private bool _atualizando;
    [ObservableProperty] private bool _modoOffline;
    [ObservableProperty] private string _sincronizacao = string.Empty;
    [ObservableProperty] private string _destaque = string.Empty;

    public string Saudacao => $"Olá, {_sessao.Usuario?.Nome?.Split(' ')[0]}!";

    public string Subtitulo => _sessao.EhMecanico
        ? "Ordens de serviço atribuídas a você"
        : "Acompanhe os serviços do seu veículo";

    public OrdensViewModel(ApiClient api, SessaoService sessao, CacheLocal cache)
    {
        _api = api;
        _sessao = sessao;
        _cache = cache;
    }

    [RelayCommand]
    private async Task CarregarAsync()
    {
        OnPropertyChanged(nameof(Saudacao));
        OnPropertyChanged(nameof(Subtitulo));

        try
        {
            var ordens = await _api.ListarOrdensAsync();
            await _cache.SalvarAsync(ChaveCache, ordens);
            Exibir(ordens);
            ModoOffline = false;
            Sincronizacao = $"Atualizado às {DateTime.Now:HH:mm}";
        }
        catch (SemConexaoException)
        {
            // Sem internet: mostra a última versão sincronizada
            var (ordens, quando) = await _cache.LerAsync<List<OrdemServicoResumoDto>>(ChaveCache);
            ModoOffline = true;
            Sincronizacao = quando.HasValue ? $"Modo offline · última sincronização {quando:dd/MM HH:mm}" : "Modo offline · sem dados salvos";
            if (ordens != null)
                Exibir(ordens);
        }
        catch (ApiException ex)
        {
            await AlertaAsync("Atenção", ex.Message);
            if (ex.Status == System.Net.HttpStatusCode.Unauthorized)
                await SairAsync();
        }
        finally
        {
            Atualizando = false;
        }
    }

    [RelayCommand]
    private Task AbrirAsync(OrdemServicoResumoDto ordem) =>
        Shell.Current.GoToAsync($"detalhe?id={ordem.Id}");

    [RelayCommand]
    private async Task SairAsync()
    {
        _sessao.Sair();
        _cache.Limpar();
        Ordens.Clear();
        await Shell.Current.GoToAsync("//login");
    }

    private void Exibir(List<OrdemServicoResumoDto> ordens)
    {
        Ordens.Clear();
        foreach (var ordem in ordens)
            Ordens.Add(ordem);

        if (_sessao.EhCliente)
        {
            var aguardando = ordens.Count(o => o.Status == "AguardandoAprovacao");
            Destaque = aguardando switch
            {
                0 => string.Empty,
                1 => "🔔 1 orçamento esperando a sua aprovação",
                _ => $"🔔 {aguardando} orçamentos esperando a sua aprovação"
            };
        }
        else
        {
            var pendentes = ordens.Count(o => o.Status is "Aberta" or "Aprovada" or "EmExecucao");
            Destaque = pendentes == 0 ? string.Empty : $"🔧 {pendentes} O.S. precisam da sua atenção";
        }
    }
}
