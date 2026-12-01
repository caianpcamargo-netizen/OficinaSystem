using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using OficinaSystem.Contracts;

namespace OficinaSystem.Mobile.Services;

// Erro devolvido pela API com mensagem amigável (regra de negócio, permissão, etc.)
public class ApiException : Exception
{
    public HttpStatusCode Status { get; }

    public ApiException(string mensagem, HttpStatusCode status) : base(mensagem)
    {
        Status = status;
    }
}

// Sem conexão com o servidor
public class SemConexaoException : Exception
{
    public SemConexaoException() : base("Não foi possível conectar ao servidor. Verifique a internet e o endereço do servidor.")
    {
    }
}

// Cliente da API REST do OficinaSystem (mesmos contratos usados pelo servidor)
public class ApiClient
{
    private readonly HttpClient _http = new() { Timeout = TimeSpan.FromSeconds(15) };
    private readonly ConfiguracaoApi _config;
    private readonly SessaoService _sessao;

    public ApiClient(ConfiguracaoApi config, SessaoService sessao)
    {
        _config = config;
        _sessao = sessao;
    }

    // ===== Autenticação =====

    public Task<LoginResponse> LoginAsync(string email, string senha) =>
        EnviarAsync<LoginResponse>(HttpMethod.Post, "auth/login", new LoginRequest(email, senha), autenticado: false);

    public Task<UsuarioDto> ObterUsuarioAsync() =>
        EnviarAsync<UsuarioDto>(HttpMethod.Get, "auth/me");

    // ===== Ordens de serviço =====

    public Task<List<OrdemServicoResumoDto>> ListarOrdensAsync() =>
        EnviarAsync<List<OrdemServicoResumoDto>>(HttpMethod.Get, "ordens");

    public Task<OrdemServicoDetalheDto> ObterOrdemAsync(int id) =>
        EnviarAsync<OrdemServicoDetalheDto>(HttpMethod.Get, $"ordens/{id}");

    public Task<OrdemServicoDetalheDto> AprovarAsync(int id) =>
        EnviarAsync<OrdemServicoDetalheDto>(HttpMethod.Post, $"ordens/{id}/aprovar");

    public Task<OrdemServicoDetalheDto> ReprovarAsync(int id, string justificativa) =>
        EnviarAsync<OrdemServicoDetalheDto>(HttpMethod.Post, $"ordens/{id}/reprovar", new ReprovarRequest(justificativa));

    public Task<OrdemServicoDetalheDto> AvaliarAsync(int id, int nota, string? comentario) =>
        EnviarAsync<OrdemServicoDetalheDto>(HttpMethod.Post, $"ordens/{id}/avaliacao", new AvaliacaoRequest(nota, comentario));

    public Task<OrdemServicoDetalheDto> AdicionarPecaAsync(int id, int pecaId, int quantidade) =>
        EnviarAsync<OrdemServicoDetalheDto>(HttpMethod.Post, $"ordens/{id}/pecas", new AdicionarPecaRequest(pecaId, quantidade));

    public Task<OrdemServicoDetalheDto> RemoverPecaAsync(int id, int itemId) =>
        EnviarAsync<OrdemServicoDetalheDto>(HttpMethod.Delete, $"ordens/{id}/pecas/{itemId}");

    public Task<OrdemServicoDetalheDto> EnviarOrcamentoAsync(int id, string diagnostico, decimal horas) =>
        EnviarAsync<OrdemServicoDetalheDto>(HttpMethod.Put, $"ordens/{id}/orcamento", new OrcamentoRequest(diagnostico, horas));

    public Task<OrdemServicoDetalheDto> RefazerOrcamentoAsync(int id) =>
        EnviarAsync<OrdemServicoDetalheDto>(HttpMethod.Post, $"ordens/{id}/refazer-orcamento");

    public Task<OrdemServicoDetalheDto> IniciarAsync(int id) =>
        EnviarAsync<OrdemServicoDetalheDto>(HttpMethod.Post, $"ordens/{id}/iniciar");

    public Task<OrdemServicoDetalheDto> ConcluirAsync(int id) =>
        EnviarAsync<OrdemServicoDetalheDto>(HttpMethod.Post, $"ordens/{id}/concluir");

    // ===== Peças =====

    public Task<List<PecaDto>> ListarPecasAsync(string? busca = null) =>
        EnviarAsync<List<PecaDto>>(HttpMethod.Get, string.IsNullOrWhiteSpace(busca) ? "pecas" : $"pecas?busca={Uri.EscapeDataString(busca)}");

    // ===== Envio genérico =====

    private async Task<T> EnviarAsync<T>(HttpMethod metodo, string rota, object? corpo = null, bool autenticado = true)
    {
        using var requisicao = new HttpRequestMessage(metodo, $"{_config.Endereco}/api/v1/{rota}");
        if (corpo != null)
            requisicao.Content = JsonContent.Create(corpo);
        if (autenticado && _sessao.Usuario != null)
            requisicao.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _sessao.Usuario.Token);

        HttpResponseMessage resposta;
        try
        {
            resposta = await _http.SendAsync(requisicao);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            throw new SemConexaoException();
        }

        if (resposta.IsSuccessStatusCode)
            return (await resposta.Content.ReadFromJsonAsync<T>())!;

        if (resposta.StatusCode == HttpStatusCode.Unauthorized && autenticado)
            throw new ApiException("Sua sessão expirou. Entre novamente.", resposta.StatusCode);

        ErroDto? erro = null;
        try { erro = await resposta.Content.ReadFromJsonAsync<ErroDto>(); } catch { }
        throw new ApiException(erro?.Mensagem ?? $"Erro {(int)resposta.StatusCode} ao falar com o servidor.", resposta.StatusCode);
    }
}
