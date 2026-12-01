using OficinaSystem.Application.Common;

namespace OficinaSystem.Application.Abstractions;

// Quem está executando a operação. A Web lê do cookie de login e a API lê do token JWT.
public interface IUsuarioAtual
{
    string? UserId { get; }

    bool EstaNoPerfil(string perfil);

    bool EhAdmin => EstaNoPerfil(Perfis.Admin);
    bool EhMecanico => EstaNoPerfil(Perfis.Mecanico);
    bool EhCliente => EstaNoPerfil(Perfis.Cliente);
}
