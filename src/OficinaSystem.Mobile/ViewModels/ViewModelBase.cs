using System.Net;
using CommunityToolkit.Mvvm.ComponentModel;
using OficinaSystem.Mobile.Services;

namespace OficinaSystem.Mobile.ViewModels;

// Base das telas: controle de "carregando" e tratamento padrão de erros
public partial class ViewModelBase : ObservableObject
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Livre))]
    private bool _ocupado;

    public bool Livre => !Ocupado;

    protected static Task AlertaAsync(string titulo, string mensagem) =>
        Shell.Current.DisplayAlertAsync(titulo, mensagem, "OK");

    protected static Task<bool> ConfirmarAsync(string titulo, string mensagem) =>
        Shell.Current.DisplayAlertAsync(titulo, mensagem, "Sim", "Não");

    // Executa uma ação mostrando o indicador de carregamento e mensagens amigáveis em caso de erro
    protected async Task ExecutarAsync(Func<Task> acao)
    {
        if (Ocupado)
            return;

        Ocupado = true;
        try
        {
            await acao();
        }
        catch (ApiException ex) when (ex.Status == HttpStatusCode.Unauthorized)
        {
            await AlertaAsync("Sessão expirada", ex.Message);
            Application.Current!.Handler!.MauiContext!.Services.GetRequiredService<SessaoService>().Sair();
            await Shell.Current.GoToAsync("//login");
        }
        catch (ApiException ex)
        {
            await AlertaAsync("Atenção", ex.Message);
        }
        catch (SemConexaoException ex)
        {
            await AlertaAsync("Sem conexão", ex.Message);
        }
        finally
        {
            Ocupado = false;
        }
    }
}
