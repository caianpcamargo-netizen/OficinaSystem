using Microsoft.EntityFrameworkCore;
using OficinaSystem.Application.Abstractions;
using OficinaSystem.Application.Common;
using OficinaSystem.Domain.Common;
using OficinaSystem.Domain.Entities;

namespace OficinaSystem.Application.Cadastros;

// Cadastro de clientes (proprietários). Cada cliente recebe um login com perfil "Cliente".
public class ProprietarioService
{
    private readonly IApplicationDbContext _db;
    private readonly IUsuarioAtual _usuario;
    private readonly IIdentityService _identity;

    public ProprietarioService(IApplicationDbContext db, IUsuarioAtual usuario, IIdentityService identity)
    {
        _db = db;
        _usuario = usuario;
        _identity = identity;
    }

    public async Task<List<Proprietario>> ListarAsync(string? busca = null)
    {
        GarantirAdmin();
        var query = _db.Proprietarios.AsQueryable();

        if (!string.IsNullOrWhiteSpace(busca))
        {
            busca = busca.Trim();
            query = query.Where(p =>
                (p.Nome != null && p.Nome.Contains(busca)) ||
                (p.NomeSocial != null && p.NomeSocial.Contains(busca)) ||
                (p.CPF != null && p.CPF.Contains(busca)) ||
                (p.Contato != null && p.Contato.Contains(busca)));
        }

        return await query.OrderBy(p => p.Nome).ToListAsync();
    }

    public async Task<List<Proprietario>> ListarAtivosAsync()
    {
        GarantirAdmin();
        return await _db.Proprietarios.Where(p => p.Ativo).OrderBy(p => p.Nome).ToListAsync();
    }

    public async Task<Proprietario> ObterAsync(int id)
    {
        GarantirAdmin();
        return await _db.Proprietarios
            .Include(p => p.VeiculosVinculados).ThenInclude(v => v.Veiculo)
            .FirstOrDefaultAsync(p => p.Id == id)
            ?? throw new NaoEncontradoException("Proprietário não encontrado.");
    }

    // Cliente logado consultando o próprio cadastro (portal/app)
    public async Task<Proprietario?> ObterDoUsuarioAtualAsync() =>
        await _db.Proprietarios.FirstOrDefaultAsync(p => p.UserId == _usuario.UserId);

    public async Task<string?> ObterEmailAsync(Proprietario proprietario) =>
        string.IsNullOrEmpty(proprietario.UserId) ? null : await _identity.ObterEmailAsync(proprietario.UserId);

    public async Task<Proprietario> CriarAsync(Proprietario dados, string email, string senha)
    {
        GarantirAdmin();
        dados.CPF = await ValidarCpfAsync(dados.CPF, null);
        dados.RegistrarConsentimento(dados.ConsentimentoLgpd);

        if (await _identity.EmailEmUsoAsync(email))
            throw new RegraNegocioException("Este e-mail já está cadastrado.");

        var resultado = await _identity.CriarUsuarioAsync(email, senha, Perfis.Cliente);
        if (!resultado.Sucesso)
            throw new RegraNegocioException(string.Join(" ", resultado.Erros));

        dados.UserId = resultado.UserId;
        _db.Proprietarios.Add(dados);

        try
        {
            await _db.SaveChangesAsync();
        }
        catch
        {
            // Não deixa login órfão se o cadastro falhar
            await _identity.ExcluirUsuarioAsync(resultado.UserId!);
            throw;
        }

        return dados;
    }

    // Atualiza só os campos editáveis (o vínculo com o login não pode ser alterado pelo formulário)
    public async Task AtualizarAsync(int id, Proprietario dados)
    {
        GarantirAdmin();
        var proprietario = await _db.Proprietarios.FindAsync(id)
            ?? throw new NaoEncontradoException("Proprietário não encontrado.");

        proprietario.Nome = dados.Nome?.Trim();
        proprietario.NomeSocial = string.IsNullOrWhiteSpace(dados.NomeSocial) ? null : dados.NomeSocial.Trim();
        proprietario.CPF = await ValidarCpfAsync(dados.CPF, id);
        proprietario.Contato = dados.Contato?.Trim();
        proprietario.RegistrarConsentimento(dados.ConsentimentoLgpd);

        if (proprietario.Ativo != dados.Ativo && !string.IsNullOrEmpty(proprietario.UserId))
            await _identity.DefinirBloqueioAsync(proprietario.UserId, bloqueado: !dados.Ativo);
        proprietario.Ativo = dados.Ativo;

        await _db.SaveChangesAsync();
    }

    // Com O.S. no histórico, o cliente é apenas inativado (e o login bloqueado).
    // Retorna true se foi excluído de fato, false se foi inativado.
    public async Task<bool> ExcluirAsync(int id)
    {
        GarantirAdmin();
        var proprietario = await _db.Proprietarios.FindAsync(id)
            ?? throw new NaoEncontradoException("Proprietário não encontrado.");

        if (await _db.OrdensServicos.AnyAsync(o => o.ProprietarioId == id))
        {
            proprietario.Ativo = false;
            if (!string.IsNullOrEmpty(proprietario.UserId))
                await _identity.DefinirBloqueioAsync(proprietario.UserId, true);
            await _db.SaveChangesAsync();
            return false;
        }

        _db.VeiculoProprietarios.RemoveRange(_db.VeiculoProprietarios.Where(vp => vp.ProprietarioId == id));
        _db.Proprietarios.Remove(proprietario);
        await _db.SaveChangesAsync();

        if (!string.IsNullOrEmpty(proprietario.UserId))
            await _identity.ExcluirUsuarioAsync(proprietario.UserId);

        return true;
    }

    private async Task<string> ValidarCpfAsync(string? cpf, int? ignorarId)
    {
        var numeros = ValidadorCpf.SomenteNumeros(cpf);
        if (!ValidadorCpf.EhValido(numeros))
            throw new RegraNegocioException("CPF inválido.");
        if (await _db.Proprietarios.AnyAsync(p => p.CPF == numeros && p.Id != ignorarId))
            throw new RegraNegocioException("Já existe um proprietário com este CPF.");
        return numeros;
    }

    private void GarantirAdmin()
    {
        if (!_usuario.EhAdmin)
            throw new AcessoNegadoException("Operação permitida somente para a administração.");
    }
}
