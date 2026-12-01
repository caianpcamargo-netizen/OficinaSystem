using System.ComponentModel.DataAnnotations;

namespace OficinaSystem.Domain.Enums;

public enum TipoMovimentacaoEstoque
{
    [Display(Name = "Entrada")]
    Entrada = 0,

    [Display(Name = "Saída para O.S.")]
    SaidaOrdemServico = 1,

    [Display(Name = "Estorno de O.S.")]
    EstornoOrdemServico = 2,

    [Display(Name = "Ajuste de Inventário")]
    Ajuste = 3
}
