using OficinaSystem.Mobile.ViewModels;

namespace OficinaSystem.Mobile.Views;

public partial class OrcamentoPage : ContentPage
{
    private readonly OrcamentoViewModel _viewModel;

    public OrcamentoPage(OrcamentoViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.CarregarCommand.ExecuteAsync(null);
    }
}
