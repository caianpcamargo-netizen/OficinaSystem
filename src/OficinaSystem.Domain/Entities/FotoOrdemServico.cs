namespace OficinaSystem.Domain.Entities;

// Foto registrada pelo mecânico (ex.: peça danificada) para dar transparência ao orçamento
public class FotoOrdemServico
{
    public int Id { get; private set; }

    public int OrdemServicoId { get; private set; }
    public OrdemServico? OrdemServico { get; private set; }

    public string CaminhoArquivo { get; private set; } = string.Empty;

    public string? Descricao { get; private set; }

    public DateTime DataEnvio { get; private set; } = DateTime.Now;

    public string? UsuarioId { get; private set; }

    // Construtor usado pelo EF Core
    private FotoOrdemServico()
    {
    }

    internal FotoOrdemServico(string caminhoArquivo, string? descricao, string? usuarioId)
    {
        CaminhoArquivo = caminhoArquivo;
        Descricao = descricao;
        UsuarioId = usuarioId;
    }
}
