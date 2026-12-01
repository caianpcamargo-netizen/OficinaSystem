using System.Globalization;

namespace OficinaSystem.Mobile;

public partial class App : Application
{
    private readonly AppShell _shell;

    public App(AppShell shell)
    {
        // Datas e valores no padrão brasileiro (R$, dd/MM/yyyy)
        var ptBr = new CultureInfo("pt-BR");
        CultureInfo.DefaultThreadCurrentCulture = ptBr;
        CultureInfo.DefaultThreadCurrentUICulture = ptBr;

        InitializeComponent();
        _shell = shell;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var janela = new Window(_shell) { Title = "OficinaSystem" };

#if WINDOWS
        // No Windows (demonstração), a janela simula o tamanho de um celular
        janela.Width = 430;
        janela.Height = 860;
#endif
        return janela;
    }
}
