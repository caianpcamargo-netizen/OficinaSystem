using Microsoft.EntityFrameworkCore;
using OficinaSystem.Application.Abstractions;
using OficinaSystem.Application.Common;
using OficinaSystem.Domain.Common;
using OficinaSystem.Domain.Entities;

namespace OficinaSystem.Application.Cadastros;

// Cadastro de mecânicos. Cada mecânico recebe um login com perfil "Mecanico".
public class MecanicoService
{
    private readonly IApplicationDbContext _db;
    private readonly IUsuarioAtual _usuario;
    private readonly IIdentityService _identity;

    public MecanicoService(IApplicationDbContext db, IUsuarioAtual usuario, IIdentityService identity)
    {
        _db = db;
        _usuario = usuario;
        _identity = identity;
    }

    public async Task<List<Mecanico>> ListarAsync(string? busca = null)
    {
        GarantirAdmin();
        var query = _db.Mecanicos.AsQueryable();

        if (!string.IsNullOrWhiteSpace(busca))
        {
            busca = busca.Trim();
            query = query.Where(m =>
                (m.Nome != null && m.Nome.Contains(busca)) ||
                (m.Especialidade != null && m.Especialidade.Contains(busca)));
        }

        return await query.OrderBy(m => m.Nome).ToListAsync();
    }

    public async Task<List<Mecanico>> ListarAtivosAsync()
    {
        GarantirAdmin();
        return await _db.Mecanicos.Where(m => m.Ativo).OrderBy(m => m.Nome).ToListAsync();
    }

    public async Task<Mecanico> ObterAsync(int id)
    {
        GarantirAdmin();
        return await _db.Mecanicos.FindAsync(id) ?? throw new NaoEncontradoException("Mecânico não encontrado.");
    }

    // Mecânico logado consultando o próprio cadastro (portal/app)
    public async Task<Mecanico?> ObterDoUsuarioAtualAsync() =>
        await _db.Mecanicos.FirstOrDefaultAsync(m => m.UserId == _usuario.UserId);

    public async Task<string?> ObterEmailAsync(Mecanico mecanico) =>
        string.IsNullOrEmpty(mecanico.UserId) ? null : await _identity.ObterEmailAsync(mecanico.UserId);

    public async Task<Mecanico> CriarAsync(Mecanico dados, string email, string senha)
    {
        GarantirAdmin();

        if (await _identity.EmailEmUsoAsync(email))
            throw new RegraNegocioException("Este e-mail já está cadastrado.");

        var resultado = await _identity.CriarUsuarioAsync(email, senha, Perfis.Mecanico);
        if (!resultado.Sucesso)
            throw new RegraNegocioException(string.Join(" ", resultado.Erros));

        dados.UserId = resultado.UserId;
        _db.Mecanicos.Add(dados);

        try
        {
            await _db.SaveChangesAsync();
        }
        catch
        {
            await _identity.ExcluirUsuarioAsync(resultado.UserId!);
            throw;
        }

        return dados;
    }

    // O novo valor/hora vale só para orçamentos futuros: as O.S. guardam o valor aplicado
    public async Task AtualizarAsync(int id, Mecanico dados)
    {
        GarantirAdmin();
        var mecanico = await _db.Mecanicos.FindAsync(id) ?? throw new NaoEncontradoException("Mecânico não encontrado.");

        mecanico.Nome = dados.Nome?.Trim();
        mecanico.Especialidade = dados.Especialidade?.Trim();
        mecanico.ValorHora = dados.ValorHora;

        if (mecanico.Ativo != dados.Ativo && !string.IsNullOrEmpty(mecanico.UserId))
            await _identity.DefinirBloqueioAsync(mecanico.UserId, bloqueado: !dados.Ativo);
        mecanico.Ativo = dados.Ativo;

        await _db.SaveChangesAsync();
    }

    // Retorna true se foi excluído de fato, false se foi inativado (possui O.S.)
    public async Task<bool> ExcluirAsync(int id)
    {
        GarantirAdmin();
        var mecanico = await _db.Mecanicos.FindAsync(id) ?? throw new NaoEncontradoException("Mecânico não encontrado.");

        if (await _db.OrdensServicos.AnyAsync(o => o.MecanicoId == id))
        {
            mecanico.Ativo = false;
            if (!string.IsNullOrEmpty(mecanico.UserId))
                await _identity.DefinirBloqueioAsync(mecanico.UserId, true);
            await _db.SaveChangesAsync();
            return false;
        }

        _db.Mecanicos.Remove(mecanico);
        await _db.SaveChangesAsync();

        if (!string.IsNullOrEmpty(mecanico.UserId))
            await _identity.ExcluirUsuarioAsync(mecanico.UserId);

        return true;
    }

    private void GarantirAdmin()
    {
        if (!_usuario.EhAdmin)
            throw new AcessoNegadoException("Operação permitida somente para a administração.");
    }
}
