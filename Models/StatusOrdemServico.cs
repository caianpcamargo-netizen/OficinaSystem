using System.ComponentModel.DataAnnotations;

namespace OficinaSystem.Models
{
    public enum StatusOrdemServico
    {
        [Display(Name = "Aberta")]
        Aberta = 0,

        [Display(Name = "Aguardando Aprovação")]
        AguardandoAprovacao = 1,

        [Display(Name = "Aprovada")]
        Aprovada = 2,

        [Display(Name = "Reprovada")]
        Reprovada = 3,

        [Display(Name = "Em Execução")]
        EmExecucao = 4,

        [Display(Name = "Concluída")]
        Concluida = 5,

        [Display(Name = "Cancelada")]
        Cancelada = 6
    }
}