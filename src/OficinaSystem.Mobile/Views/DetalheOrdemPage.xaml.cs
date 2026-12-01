using OficinaSystem.Mobile.ViewModels;

namespace OficinaSystem.Mobile.Views;

public partial class DetalheOrdemPage : ContentPage
{
    private readonly DetalheOrdemViewModel _viewModel;

    public DetalheOrdemPage(DetalheOrdemViewModel viewModel)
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
