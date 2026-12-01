using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OficinaSystem.Application.Abstractions;
using OficinaSystem.Application.Cadastros;
using OficinaSystem.Application.Common;
using OficinaSystem.Contracts;
using OficinaSystem.Web.Seguranca;

namespace OficinaSystem.Web.Controllers.Api;

/// <summary>Autenticação do aplicativo mobile (token JWT).</summary>
[ApiController]
[Route("api/v1/auth")]
[Produces("application/json")]
public class AuthController : ControllerBase
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly SignInManager<IdentityUser> _signInManager;
    private readonly TokenService _tokens;
    private readonly IServiceProvider _services;

    public AuthController(UserManager<IdentityUser> userManager, SignInManager<IdentityUser> signInManager, TokenService tokens, IServiceProvider services)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _tokens = tokens;
        _services = services;
    }

    /// <summary>Faz login com e-mail e senha e devolve o token de acesso.</summary>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType<LoginResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ErroDto>(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login(LoginRequest requisicao)
    {
        var usuario = await _userManager.FindByEmailAsync(requisicao.Email.Trim());
        if (usuario == null)
            return Unauthorized(new ErroDto("E-mail ou senha inválidos."));

        // Mesma regra do site: bloqueio após 5 tentativas erradas
        var resultado = await _signInManager.CheckPasswordSignInAsync(usuario, requisicao.Senha, lockoutOnFailure: true);
        if (resultado.IsLockedOut)
            return Unauthorized(new ErroDto("Acesso bloqueado. Tente novamente mais tarde ou procure a oficina."));
        if (!resultado.Succeeded)
            return Unauthorized(new ErroDto("E-mail ou senha inválidos."));

        var perfis = await _userManager.GetRolesAsync(usuario);
        var perfil = perfis.FirstOrDefault() ?? string.Empty;
        var (token, expiraEm) = _tokens.Gerar(usuario, perfis);

        return Ok(new LoginResponse(token, expiraEm, await ObterNomeAsync(usuario, perfil), usuario.Email ?? "", perfil));
    }

    /// <summary>Dados do usuário dono do token.</summary>
    [HttpGet("me")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<ActionResult<UsuarioDto>> Me()
    {
        var usuario = await _userManager.GetUserAsync(User);
        if (usuario == null)
            return Unauthorized();

        var perfil = (await _userManager.GetRolesAsync(usuario)).FirstOrDefault() ?? string.Empty;
        return new UsuarioDto(await ObterNomeAsync(usuario, perfil), usuario.Email ?? "", perfil);
    }

    // Nome amigável: nome social/nome do cliente ou nome do mecânico
    private async Task<string> ObterNomeAsync(IdentityUser usuario, string perfil)
    {
        var db = _services.GetRequiredService<IApplicationDbContext>();

        if (perfil == Perfis.Cliente)
        {
            var proprietario = await db.Proprietarios.FirstOrDefaultAsync(p => p.UserId == usuario.Id);
            if (proprietario != null) return proprietario.NomeExibicao;
        }
        else if (perfil == Perfis.Mecanico)
        {
            var mecanico = await db.Mecanicos.FirstOrDefaultAsync(m => m.UserId == usuario.Id);
            if (mecanico?.Nome != null) return mecanico.Nome;
        }

        return usuario.Email ?? "Usuário";
    }
}
