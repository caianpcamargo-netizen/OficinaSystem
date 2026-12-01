using OficinaSystem.Domain.Enums;

namespace OficinaSystem.Domain.Entities;

// Linha do tempo da O.S. Os registros são gravados pela trigger trg_OS_HistoricoStatus no banco,
// a cada mudança de status — a aplicação apenas lê.
public class HistoricoStatusOS
{
    public int Id { get; set; }

    public int OrdemServicoId { get; set; }
    public OrdemServico? OrdemServico { get; set; }

    public StatusOrdemServico? StatusAnterior { get; set; }

    public StatusOrdemServico StatusNovo { get; set; }

    public DateTime DataAlteracao { get; set; }

    public string? UsuarioId { get; set; }
}
