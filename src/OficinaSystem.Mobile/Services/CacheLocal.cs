using System.Text.Json;

namespace OficinaSystem.Mobile.Services;

// Sincronização/offline: guarda no aparelho a última versão recebida da API.
// Sem internet, o app continua mostrando as O.S. (modo offline) e avisa a data da última sincronização.
public class CacheLocal
{
    private readonly string _pasta = Path.Combine(FileSystem.AppDataDirectory, "cache");

    public async Task SalvarAsync<T>(string chave, T dados)
    {
        Directory.CreateDirectory(_pasta);
        await File.WriteAllTextAsync(Arquivo(chave), JsonSerializer.Serialize(dados));
    }

    public async Task<(T? Dados, DateTime? AtualizadoEm)> LerAsync<T>(string chave)
    {
        var arquivo = Arquivo(chave);
        if (!File.Exists(arquivo))
            return (default, null);

        try
        {
            var dados = JsonSerializer.Deserialize<T>(await File.ReadAllTextAsync(arquivo));
            return (dados, File.GetLastWriteTime(arquivo));
        }
        catch
        {
            return (default, null);
        }
    }

    public void Limpar()
    {
        if (Directory.Exists(_pasta))
            Directory.Delete(_pasta, recursive: true);
    }

    private string Arquivo(string chave) => Path.Combine(_pasta, $"{chave}.json");
}
