namespace OficinaSystem.Mobile.Services;

// Endereço do servidor (API). Pode ser alterado na tela de login e fica salvo no aparelho.
public class ConfiguracaoApi
{
    private const string Chave = "api_url";

    // No emulador Android, 10.0.2.2 aponta para o computador onde o servidor está rodando
    public static string EnderecoPadrao =>
        DeviceInfo.Platform == DevicePlatform.Android ? "http://10.0.2.2:5255" : "http://localhost:5255";

    public string Endereco
    {
        get => Preferences.Default.Get(Chave, EnderecoPadrao);
        set => Preferences.Default.Set(Chave, value.Trim().TrimEnd('/'));
    }
}
