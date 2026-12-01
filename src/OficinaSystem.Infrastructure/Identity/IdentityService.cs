using Microsoft.AspNetCore.Identity;
using OficinaSystem.Application.Abstractions;

namespace OficinaSystem.Infrastructure.Identity;

public class IdentityService : IIdentityService
{
    private readonly UserManager<IdentityUser> _userManager;

    public IdentityService(UserManager<IdentityUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<ResultadoCriacaoUsuario> CriarUsuarioAsync(string email, string senha, string perfil)
    {
        var usuario = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };

        var resultado = await _userManager.CreateAsync(usuario, senha);
        if (!resultado.Succeeded)
            return new ResultadoCriacaoUsuario(false, null, resultado.Errors.Select(e => e.Description).ToList());

        await _userManager.AddToRoleAsync(usuario, perfil);
        return new ResultadoCriacaoUsuario(true, usuario.Id, Array.Empty<string>());
    }

    public async Task<bool> EmailEmUsoAsync(string email) =>
        await _userManager.FindByEmailAsync(email) != null;

    public async Task<string?> ObterEmailAsync(string userId) =>
        (await _userManager.FindByIdAsync(userId))?.Email;

    public async Task ExcluirUsuarioAsync(string userId)
    {
        var usuario = await _userManager.FindByIdAsync(userId);
        if (usuario != null)
            await _userManager.DeleteAsync(usuario);
    }

    public async Task DefinirBloqueioAsync(string userId, bool bloqueado)
    {
        var usuario = await _userManager.FindByIdAsync(userId);
        if (usuario == null)
            return;

        await _userManager.SetLockoutEnabledAsync(usuario, true);
        await _userManager.SetLockoutEndDateAsync(usuario, bloqueado ? DateTimeOffset.MaxValue : null);
    }
}
