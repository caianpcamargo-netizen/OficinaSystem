using OficinaSystem.Mobile.ViewModels;

namespace OficinaSystem.Mobile.Views;

public partial class OrdensPage : ContentPage
{
    private readonly OrdensViewModel _viewModel;

    public OrdensPage(OrdensViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    // Sincroniza toda vez que a tela aparece (ex.: ao voltar do detalhe)
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.CarregarCommand.ExecuteAsync(null);
    }
}
