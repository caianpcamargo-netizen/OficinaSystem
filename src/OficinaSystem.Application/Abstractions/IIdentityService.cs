namespace OficinaSystem.Application.Abstractions;

public record ResultadoCriacaoUsuario(bool Sucesso, string? UserId, IReadOnlyList<string> Erros);

// Operações de login/usuário. Implementado na Infrastructure com ASP.NET Core Identity.
public interface IIdentityService
{
    Task<ResultadoCriacaoUsuario> CriarUsuarioAsync(string email, string senha, string perfil);

    Task<bool> EmailEmUsoAsync(string email);

    Task<string?> ObterEmailAsync(string userId);

    Task ExcluirUsuarioAsync(string userId);

    // Bloqueia/desbloqueia o login (usado quando um cadastro é inativado)
    Task DefinirBloqueioAsync(string userId, bool bloqueado);
}
