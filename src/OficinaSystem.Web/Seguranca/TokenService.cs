using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;

namespace OficinaSystem.Web.Seguranca;

public class JwtOptions
{
    public string Emissor { get; set; } = "OficinaSystem";
    public string Publico { get; set; } = "OficinaSystem.Mobile";

    // Em produção a chave vem de variável de ambiente / Key Vault (nunca do código)
    public string Chave { get; set; } = string.Empty;
    public int ExpiracaoHoras { get; set; } = 8;

    public SymmetricSecurityKey ObterChave() => new(Encoding.UTF8.GetBytes(Chave));
}

// Gera o token JWT usado pelo aplicativo mobile para chamar a API
public class TokenService
{
    private readonly JwtOptions _options;

    public TokenService(JwtOptions options)
    {
        _options = options;
    }

    public (string Token, DateTime ExpiraEm) Gerar(IdentityUser usuario, IEnumerable<string> perfis)
    {
        var expiraEm = DateTime.UtcNow.AddHours(_options.ExpiracaoHoras);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, usuario.Id),
            new(ClaimTypes.Name, usuario.UserName ?? usuario.Email ?? usuario.Id),
            new(ClaimTypes.Email, usuario.Email ?? string.Empty),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };
        claims.AddRange(perfis.Select(p => new Claim(ClaimTypes.Role, p)));

        var token = new JwtSecurityToken(
            issuer: _options.Emissor,
            audience: _options.Publico,
            claims: claims,
            expires: expiraEm,
            signingCredentials: new SigningCredentials(_options.ObterChave(), SecurityAlgorithms.HmacSha256));

        return (new JwtSecurityTokenHandler().WriteToken(token), expiraEm);
    }
}
