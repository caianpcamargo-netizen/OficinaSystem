using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OficinaSystem.Contracts;
using OficinaSystem.Mobile.Services;

namespace OficinaSystem.Mobile.ViewModels;

// Item da lista de peças disponíveis (texto pronto para o seletor)
public record PecaOpcao(PecaDto Peca)
{
    public string Texto => $"{Peca.Codigo} · {Peca.Descricao} — {Peca.PrecoVenda:C} (estoque: {Peca.Estoque})";
}

// Montagem do orçamento pelo mecânico: peças (com estoque), diagnóstico e horas
public partial class OrcamentoViewModel : ViewModelBase, IQueryAttributable
{
    private readonly ApiClient _api;
    private int _id;

    public ObservableCollection<PecaOpcao> PecasDisponiveis { get; } = new();

    [ObservableProperty] private OrdemServicoDetalheDto? _ordem;
    [ObservableProperty] private PecaOpcao? _pecaSelecionada;
    [ObservableProperty] private int _quantidade = 1;
    [ObservableProperty] private string _diagnostico = string.Empty;
    [ObservableProperty] private string _horas = "1";

    public OrcamentoViewModel(ApiClient api)
    {
        _api = api;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("id", out var valor) && int.TryParse(valor?.ToString(), out var id))
            _id = id;
    }

    [RelayCommand]
    private Task CarregarAsync() =>
        ExecutarAsync(async () =>
        {
            Ordem = await _api.ObterOrdemAsync(_id);
            Diagnostico = Ordem.Diagnostico ?? string.Empty;
            if (Ordem.HorasTrabalhadas > 0)
                Horas = Ordem.HorasTrabalhadas.ToString("0.#", CultureInfo.CurrentCulture);

            PecasDisponiveis.Clear();
            foreach (var peca in await _api.ListarPecasAsync())
                PecasDisponiveis.Add(new PecaOpcao(peca));
        });

    [RelayCommand]
    private async Task AdicionarPecaAsync()
    {
        if (PecaSelecionada == null)
        {
            await AlertaAsync("Peças", "Selecione uma peça.");
            return;
        }

        await ExecutarAsync(async () =>
        {
            Ordem = await _api.AdicionarPecaAsync(_id, PecaSelecionada.Peca.Id, Quantidade);
            PecaSelecionada = null;
            Quantidade = 1;
        });
    }

    [RelayCommand]
    private Task RemoverPecaAsync(ItemPecaDto item) =>
        ExecutarAsync(async () => Ordem = await _api.RemoverPecaAsync(_id, item.Id));

    [RelayCommand]
    private async Task EnviarAsync()
    {
        if (!decimal.TryParse(Horas.Replace('.', ','), NumberStyles.Number, new CultureInfo("pt-BR"), out var horas))
        {
            await AlertaAsync("Orçamento", "Informe as horas em número (ex.: 1,5).");
            return;
        }

        await ExecutarAsync(async () =>
        {
            Ordem = await _api.EnviarOrcamentoAsync(_id, Diagnostico, horas);
            await AlertaAsync("Orçamento enviado", $"O cliente já pode aprovar pelo aplicativo. Total: {Ordem.ValorTotal:C}");
            await Shell.Current.GoToAsync("..");
        });
    }
}
