using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OficinaSystem.Application.Estoque;
using OficinaSystem.Contracts;

namespace OficinaSystem.Web.Controllers.Api;

/// <summary>Catálogo de peças com saldo em estoque (usado pelo mecânico ao montar o orçamento).</summary>
[ApiController]
[Route("api/v1/pecas")]
[Produces("application/json")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class PecasApiController : ControllerBase
{
    private readonly PecaService _pecas;

    public PecasApiController(PecaService pecas)
    {
        _pecas = pecas;
    }

    /// <summary>Lista as peças ativas, opcionalmente filtrando por código ou descrição.</summary>
    [HttpGet]
    public async Task<List<PecaDto>> Listar([FromQuery] string? busca) =>
        (await _pecas.ListarAsync(busca, apenasAtivas: true)).Select(Mapeamento.ParaDto).ToList();
}
