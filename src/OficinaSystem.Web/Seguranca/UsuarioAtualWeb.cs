using System.Security.Claims;
using OficinaSystem.Application.Abstractions;

namespace OficinaSystem.Web.Seguranca;

// Usuário logado na aplicação Web (dados vêm do cookie de autenticação)
public class UsuarioAtualWeb : IUsuarioAtual
{
    private readonly IHttpContextAccessor _accessor;

    public UsuarioAtualWeb(IHttpContextAccessor accessor)
    {
        _accessor = accessor;
    }

    private ClaimsPrincipal? Principal => _accessor.HttpContext?.User;

    public string? UserId => Principal?.FindFirstValue(ClaimTypes.NameIdentifier);

    public bool EstaNoPerfil(string perfil) => Principal?.IsInRole(perfil) ?? false;
}
