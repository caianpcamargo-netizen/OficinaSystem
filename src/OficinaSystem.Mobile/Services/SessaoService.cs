using System.Text.Json;
using OficinaSystem.Contracts;

namespace OficinaSystem.Mobile.Services;

// Guarda o usuário logado e o token. O token fica no armazenamento seguro do sistema
// (Keystore no Android); se não estiver disponível, usa as preferências do app.
public class SessaoService
{
    private const string Chave = "sessao";

    public LoginResponse? Usuario { get; private set; }

    public bool Logado => Usuario != null && Usuario.ExpiraEm > DateTime.UtcNow;
    public bool EhCliente => Usuario?.Perfil == "Cliente";
    public bool EhMecanico => Usuario?.Perfil == "Mecanico";

    public async Task SalvarAsync(LoginResponse usuario)
    {
        Usuario = usuario;
        var json = JsonSerializer.Serialize(usuario);
        try
        {
            await SecureStorage.Default.SetAsync(Chave, json);
        }
        catch
        {
            Preferences.Default.Set(Chave, json);
        }
    }

    public async Task<bool> RestaurarAsync()
    {
        string? json;
        try
        {
            json = await SecureStorage.Default.GetAsync(Chave);
        }
        catch
        {
            json = null;
        }
        json ??= Preferences.Default.Get<string?>(Chave, null);

        if (string.IsNullOrEmpty(json))
            return false;

        Usuario = JsonSerializer.Deserialize<LoginResponse>(json);
        return Logado;
    }

    public void Sair()
    {
        Usuario = null;
        try { SecureStorage.Default.Remove(Chave); } catch { }
        Preferences.Default.Remove(Chave);
    }
}
