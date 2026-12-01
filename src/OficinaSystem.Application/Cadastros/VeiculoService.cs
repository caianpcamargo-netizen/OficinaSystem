using Microsoft.EntityFrameworkCore;
using OficinaSystem.Application.Abstractions;
using OficinaSystem.Application.Common;
using OficinaSystem.Domain.Common;
using OficinaSystem.Domain.Entities;

namespace OficinaSystem.Application.Cadastros;

// Cadastro de veículos e do vínculo N:N com proprietários
public class VeiculoService
{
    private readonly IApplicationDbContext _db;
    private readonly IUsuarioAtual _usuario;

    public VeiculoService(IApplicationDbContext db, IUsuarioAtual usuario)
    {
        _db = db;
        _usuario = usuario;
    }

    public async Task<List<Veiculo>> ListarAsync(string? busca = null)
    {
        GarantirAdmin();
        var query = _db.Veiculos
            .Include(v => v.ProprietariosVinculados).ThenInclude(pv => pv.Proprietario)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(busca))
        {
            busca = busca.Trim();
            query = query.Where(v =>
                (v.Placa != null && v.Placa.Contains(busca)) ||
                (v.Modelo != null && v.Modelo.Contains(busca)) ||
                (v.Marca != null && v.Marca.Contains(busca)));
        }

        return await query.OrderBy(v => v.Placa).ToListAsync();
    }

    public async Task<List<Veiculo>> ListarAtivosAsync()
    {
        GarantirAdmin();
        return await _db.Veiculos.Where(v => v.Ativo).OrderBy(v => v.Placa).ToListAsync();
    }

    public async Task<Veiculo> ObterAsync(int id)
    {
        GarantirAdmin();
        return await _db.Veiculos
            .Include(v => v.ProprietariosVinculados).ThenInclude(pv => pv.Proprietario)
            .FirstOrDefaultAsync(v => v.Id == id)
            ?? throw new NaoEncontradoException("Veículo não encontrado.");
    }

    public async Task<Veiculo> CriarAsync(Veiculo veiculo, int? proprietarioId)
    {
        GarantirAdmin();
        veiculo.NormalizarPlaca();
        await GarantirPlacaUnicaAsync(veiculo.Placa, null);

        _db.Veiculos.Add(veiculo);

        if (proprietarioId is > 0)
        {
            await GarantirProprietarioAtivoAsync(proprietarioId.Value);
            veiculo.ProprietariosVinculados.Add(new VeiculoProprietario { ProprietarioId = proprietarioId.Value });
        }

        await _db.SaveChangesAsync();
        return veiculo;
    }

    public async Task AtualizarAsync(int id, Veiculo dados)
    {
        GarantirAdmin();
        var veiculo = await _db.Veiculos.FindAsync(id) ?? throw new NaoEncontradoException("Veículo não encontrado.");

        dados.NormalizarPlaca();
        await GarantirPlacaUnicaAsync(dados.Placa, id);

        veiculo.Placa = dados.Placa;
        veiculo.Marca = dados.Marca?.Trim();
        veiculo.Modelo = dados.Modelo?.Trim();
        veiculo.Ano = dados.Ano;
        veiculo.Ativo = dados.Ativo;

        await _db.SaveChangesAsync();
    }

    public async Task VincularProprietarioAsync(int veiculoId, int proprietarioId)
    {
        GarantirAdmin();
        if (!await _db.Veiculos.AnyAsync(v => v.Id == veiculoId))
            throw new NaoEncontradoException("Veículo não encontrado.");
        await GarantirProprietarioAtivoAsync(proprietarioId);

        if (await _db.VeiculoProprietarios.AnyAsync(vp => vp.VeiculoId == veiculoId && vp.ProprietarioId == proprietarioId))
            throw new RegraNegocioException("Este proprietário já está vinculado ao veículo.");

        _db.VeiculoProprietarios.Add(new VeiculoProprietario { VeiculoId = veiculoId, ProprietarioId = proprietarioId });
        await _db.SaveChangesAsync();
    }

    public async Task DesvincularProprietarioAsync(int veiculoId, int proprietarioId)
    {
        GarantirAdmin();
        var vinculo = await _db.VeiculoProprietarios.FindAsync(veiculoId, proprietarioId)
            ?? throw new NaoEncontradoException("Vínculo não encontrado.");

        _db.VeiculoProprietarios.Remove(vinculo);
        await _db.SaveChangesAsync();
    }

    // Retorna true se foi excluído de fato, false se foi inativado (possui O.S.)
    public async Task<bool> ExcluirAsync(int id)
    {
        GarantirAdmin();
        var veiculo = await _db.Veiculos.FindAsync(id) ?? throw new NaoEncontradoException("Veículo não encontrado.");

        if (await _db.OrdensServicos.AnyAsync(o => o.VeiculoId == id))
        {
            veiculo.Ativo = false;
            await _db.SaveChangesAsync();
            return false;
        }

        _db.VeiculoProprietarios.RemoveRange(_db.VeiculoProprietarios.Where(vp => vp.VeiculoId == id));
        _db.Veiculos.Remove(veiculo);
        await _db.SaveChangesAsync();
        return true;
    }

    private async Task GarantirPlacaUnicaAsync(string? placa, int? ignorarId)
    {
        if (await _db.Veiculos.AnyAsync(v => v.Placa == placa && v.Id != ignorarId))
            throw new RegraNegocioException($"Já existe um veículo com a placa {placa}.");
    }

    private async Task GarantirProprietarioAtivoAsync(int proprietarioId)
    {
        if (!await _db.Proprietarios.AnyAsync(p => p.Id == proprietarioId && p.Ativo))
            throw new RegraNegocioException("Proprietário não encontrado ou inativo.");
    }

    private void GarantirAdmin()
    {
        if (!_usuario.EhAdmin)
            throw new AcessoNegadoException("Operação permitida somente para a administração.");
    }
}
