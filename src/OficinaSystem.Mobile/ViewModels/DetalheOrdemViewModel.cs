using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OficinaSystem.Contracts;
using OficinaSystem.Mobile.Services;

namespace OficinaSystem.Mobile.ViewModels;

// Detalhe da O.S.: os botões exibidos dependem do perfil e do status (vêm da API em "Acoes")
public partial class DetalheOrdemViewModel : ViewModelBase, IQueryAttributable
{
    private readonly ApiClient _api;
    private readonly CacheLocal _cache;
    private int _id;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TemPecas), nameof(TemDiagnostico), nameof(TemJustificativa), nameof(TemAvaliacao), nameof(Estrelas), nameof(TemAcoes))]
    private OrdemServicoDetalheDto? _ordem;

    [ObservableProperty] private bool _modoOffline;

    public bool TemPecas => Ordem?.Pecas.Count > 0;
    public bool TemDiagnostico => !string.IsNullOrWhiteSpace(Ordem?.Diagnostico);
    public bool TemJustificativa => !string.IsNullOrWhiteSpace(Ordem?.JustificativaReprovacao);
    public bool TemAvaliacao => Ordem?.NotaAvaliacao != null;
    public string Estrelas => Ordem?.NotaAvaliacao is int n ? new string('★', n) + new string('☆', 5 - n) : string.Empty;

    public bool TemAcoes => Ordem?.Acoes is { } a && !ModoOffline &&
        (a.PodeAprovar || a.PodeReprovar || a.PodeAvaliar || a.PodeEditarOrcamento || a.PodeRefazerOrcamento || a.PodeIniciar || a.PodeConcluir);

    public DetalheOrdemViewModel(ApiClient api, CacheLocal cache)
    {
        _api = api;
        _cache = cache;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("id", out var valor) && int.TryParse(valor?.ToString(), out var id))
            _id = id;
    }

    [RelayCommand]
    private async Task CarregarAsync()
    {
        try
        {
            Ordem = await _api.ObterOrdemAsync(_id);
            await _cache.SalvarAsync($"ordem_{_id}", Ordem);
            ModoOffline = false;
        }
        catch (SemConexaoException)
        {
            ModoOffline = true;
            Ordem = (await _cache.LerAsync<OrdemServicoDetalheDto>($"ordem_{_id}")).Dados;
        }
        catch (ApiException ex)
        {
            await AlertaAsync("Atenção", ex.Message);
            await Shell.Current.GoToAsync("..");
        }
        OnPropertyChanged(nameof(TemAcoes));
    }

    // ===== Cliente =====

    [RelayCommand]
    private async Task AprovarAsync()
    {
        if (Ordem == null || !await ConfirmarAsync("Aprovar orçamento", $"Confirma a aprovação do orçamento de {Ordem.ValorTotal:C}?"))
            return;

        await ExecutarAsync(async () =>
        {
            Ordem = await _api.AprovarAsync(_id);
            await AlertaAsync("Orçamento aprovado", "A oficina já pode executar o serviço.");
        });
    }

    [RelayCommand]
    private async Task ReprovarAsync()
    {
        var motivo = await Shell.Current.DisplayPromptAsync("Não aprovar", "Conte o motivo para a oficina preparar um orçamento melhor:", "Enviar", "Voltar", maxLength: 500);
        if (string.IsNullOrWhiteSpace(motivo))
            return;

        await ExecutarAsync(async () => Ordem = await _api.ReprovarAsync(_id, motivo));
    }

    [RelayCommand]
    private async Task AvaliarAsync()
    {
        var escolha = await Shell.Current.DisplayActionSheetAsync("Como foi o atendimento?", "Cancelar", null,
            "★★★★★ Excelente", "★★★★ Bom", "★★★ Regular", "★★ Ruim", "★ Péssimo");
        if (escolha == null || escolha == "Cancelar")
            return;

        var nota = escolha.Count(c => c == '★');
        var comentario = await Shell.Current.DisplayPromptAsync("Comentário", "Quer deixar um comentário? (opcional)", "Enviar", "Pular", maxLength: 500);

        await ExecutarAsync(async () =>
        {
            Ordem = await _api.AvaliarAsync(_id, nota, comentario);
            await AlertaAsync("Obrigado!", "Sua avaliação ajuda a oficina a melhorar.");
        });
    }

    // ===== Mecânico =====

    [RelayCommand]
    private Task MontarOrcamentoAsync() => Shell.Current.GoToAsync($"orcamento?id={_id}");

    [RelayCommand]
    private Task RefazerOrcamentoAsync() =>
        ExecutarAsync(async () =>
        {
            Ordem = await _api.RefazerOrcamentoAsync(_id);
            await Shell.Current.GoToAsync($"orcamento?id={_id}");
        });

    [RelayCommand]
    private Task IniciarAsync() => ExecutarAsync(async () => Ordem = await _api.IniciarAsync(_id));

    [RelayCommand]
    private async Task ConcluirAsync()
    {
        if (!await ConfirmarAsync("Concluir serviço", "Confirma que o serviço foi finalizado?"))
            return;

        await ExecutarAsync(async () => Ordem = await _api.ConcluirAsync(_id));
    }
}
