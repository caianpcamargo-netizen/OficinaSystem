using System.ComponentModel.DataAnnotations;
using OficinaSystem.Domain.Common;
using OficinaSystem.Domain.Enums;

namespace OficinaSystem.Domain.Entities;

// Ordem de Serviço: concentra o fluxo de trabalho da oficina.
// O status só muda pelos métodos abaixo, que validam cada transição:
//
//   Aberta ─► AguardandoAprovacao ─┬─► Aprovada ─► EmExecucao ─► Concluida
//     ▲                             └─► Reprovada ─┐
//     └────────────── RefazerOrcamento ◄───────────┘
//   (Aberta / Aguardando / Reprovada / Aprovada) ─► Cancelada
public class OrdemServico
{
    public int Id { get; private set; }

    [Display(Name = "Veículo")]
    public int VeiculoId { get; private set; }
    public Veiculo? Veiculo { get; private set; }

    [Display(Name = "Proprietário")]
    public int ProprietarioId { get; private set; }
    public Proprietario? Proprietario { get; private set; }

    [Display(Name = "Mecânico Responsável")]
    public int? MecanicoId { get; private set; }
    public Mecanico? Mecanico { get; private set; }

    [Display(Name = "Relato do Cliente")]
    public string DescricaoProblema { get; private set; } = string.Empty;

    [Display(Name = "Diagnóstico do Mecânico")]
    public string? DiagnosticoResponsavel { get; private set; }

    public StatusOrdemServico Status { get; private set; } = StatusOrdemServico.Aberta;

    [Display(Name = "Justificativa da Reprovação")]
    public string? JustificativaReprovacao { get; private set; }

    [Display(Name = "Horas Trabalhadas")]
    public decimal HorasTrabalhadas { get; private set; }

    // Valor/hora do mecânico CONGELADO quando o orçamento é enviado
    [Display(Name = "Valor/Hora Aplicado")]
    public decimal ValorHoraAplicado { get; private set; }

    [Display(Name = "Data de Abertura")]
    public DateTime DataAbertura { get; private set; } = DateTime.Now;

    [Display(Name = "Data de Aprovação")]
    public DateTime? DataAprovacao { get; private set; }

    [Display(Name = "Data de Conclusão")]
    public DateTime? DataConclusao { get; private set; }

    [Display(Name = "Avaliação")]
    public int? NotaAvaliacao { get; private set; }

    [Display(Name = "Comentário do Cliente")]
    public string? FeedbackCliente { get; private set; }

    public DateTime? DataAvaliacao { get; private set; }

    public ICollection<OrdemServicoPeca> PecasUsadas { get; private set; } = new List<OrdemServicoPeca>();

    public ICollection<FotoOrdemServico> Fotos { get; private set; } = new List<FotoOrdemServico>();

    public ICollection<HistoricoStatusOS> Historico { get; private set; } = new List<HistoricoStatusOS>();

    // ===== Valores =====

    [Display(Name = "Valor das Peças")]
    public decimal ValorPecas => PecasUsadas.Sum(p => p.Subtotal);

    [Display(Name = "Custo das Peças")]
    public decimal CustoPecas => PecasUsadas.Sum(p => p.CustoTotal);

    [Display(Name = "Mão de Obra")]
    public decimal ValorMaoDeObra => HorasTrabalhadas * ValorHoraAplicado;

    // Total cobrado do cliente: peças (já com a margem de cada peça) + mão de obra
    [Display(Name = "Valor Total")]
    public decimal ValorTotal => ValorPecas + ValorMaoDeObra;

    // Lucro bruto da oficina: o que foi cobrado menos o custo das peças
    [Display(Name = "Lucro Bruto")]
    public decimal LucroBruto => ValorTotal - CustoPecas;

    // ===== Situação =====

    public bool PodeAlterarOrcamento => Status is StatusOrdemServico.Aberta or StatusOrdemServico.AguardandoAprovacao;

    public bool PodeEditarAbertura => Status is StatusOrdemServico.Aberta or StatusOrdemServico.Reprovada;

    // Peças saem do estoque na aprovação; enquanto a O.S. está nestes status, elas estão "consumidas"
    public bool EstoqueBaixado => Status is StatusOrdemServico.Aprovada or StatusOrdemServico.EmExecucao or StatusOrdemServico.Concluida;

    public bool PodeCancelar => Status is not (StatusOrdemServico.EmExecucao or StatusOrdemServico.Concluida or StatusOrdemServico.Cancelada);

    // Só pode excluir O.S. que nunca movimentou estoque
    public bool PodeExcluir => DataAprovacao == null;

    // Construtor usado pelo EF Core
    private OrdemServico()
    {
    }

    public OrdemServico(int veiculoId, int proprietarioId, int? mecanicoId, string descricaoProblema, DateTime? dataAbertura = null)
    {
        if (string.IsNullOrWhiteSpace(descricaoProblema))
            throw new RegraNegocioException("O relato do problema é obrigatório.");

        VeiculoId = veiculoId;
        ProprietarioId = proprietarioId;
        MecanicoId = mecanicoId;
        DescricaoProblema = descricaoProblema.Trim();
        DataAbertura = dataAbertura ?? DateTime.Now;
    }

    // ===== Dados da abertura =====

    public void AtualizarAbertura(int veiculoId, int proprietarioId, int? mecanicoId, string descricaoProblema)
    {
        if (!PodeEditarAbertura)
            throw new RegraNegocioException("Os dados da abertura só podem ser alterados enquanto a O.S. está aberta ou reprovada.");
        if (string.IsNullOrWhiteSpace(descricaoProblema))
            throw new RegraNegocioException("O relato do problema é obrigatório.");

        VeiculoId = veiculoId;
        ProprietarioId = proprietarioId;
        MecanicoId = mecanicoId;
        DescricaoProblema = descricaoProblema.Trim();
    }

    // ===== Orçamento (etapa do mecânico) =====

    public void AdicionarPeca(Peca peca, int quantidade)
    {
        GarantirOrcamentoEditavel();

        if (!peca.Ativo)
            throw new RegraNegocioException($"A peça \"{peca.Descricao}\" está inativa.");

        var existente = PecasUsadas.FirstOrDefault(p => p.PecaId == peca.Id);
        var totalNaOS = (existente?.Quantidade ?? 0) + quantidade;
        peca.GarantirDisponivel(totalNaOS);

        if (existente != null)
            existente.Acrescentar(quantidade);
        else
            PecasUsadas.Add(new OrdemServicoPeca(peca, quantidade));

        VoltarParaAbertaSeAguardando();
    }

    public OrdemServicoPeca RemoverPeca(int itemId)
    {
        GarantirOrcamentoEditavel();

        var item = PecasUsadas.FirstOrDefault(p => p.Id == itemId)
            ?? throw new RegraNegocioException("Peça não encontrada nesta O.S.");

        PecasUsadas.Remove(item);
        VoltarParaAbertaSeAguardando();
        return item;
    }

    public void EnviarOrcamento(string? diagnostico, decimal horasTrabalhadas, decimal valorHoraMecanico)
    {
        GarantirOrcamentoEditavel();

        if (MecanicoId == null)
            throw new RegraNegocioException("Atribua um mecânico responsável antes de enviar o orçamento.");
        if (string.IsNullOrWhiteSpace(diagnostico))
            throw new RegraNegocioException("Descreva o diagnóstico antes de enviar o orçamento.");
        if (horasTrabalhadas < 0)
            throw new RegraNegocioException("As horas trabalhadas não podem ser negativas.");
        if (horasTrabalhadas == 0 && PecasUsadas.Count == 0)
            throw new RegraNegocioException("O orçamento precisa ter horas de mão de obra ou peças.");

        DiagnosticoResponsavel = diagnostico.Trim();
        HorasTrabalhadas = horasTrabalhadas;
        ValorHoraAplicado = valorHoraMecanico;
        JustificativaReprovacao = null;
        Status = StatusOrdemServico.AguardandoAprovacao;
    }

    // ===== Decisão do cliente =====

    public void Aprovar(DateTime? data = null)
    {
        GarantirStatus(StatusOrdemServico.AguardandoAprovacao, "Esta O.S. não está aguardando aprovação.");

        Status = StatusOrdemServico.Aprovada;
        DataAprovacao = data ?? DateTime.Now;
        JustificativaReprovacao = null;
    }

    public void Reprovar(string? justificativa)
    {
        GarantirStatus(StatusOrdemServico.AguardandoAprovacao, "Esta O.S. não está aguardando aprovação.");

        if (string.IsNullOrWhiteSpace(justificativa))
            throw new RegraNegocioException("A justificativa da reprovação é obrigatória.");

        Status = StatusOrdemServico.Reprovada;
        JustificativaReprovacao = justificativa.Trim();
    }

    public void RefazerOrcamento()
    {
        GarantirStatus(StatusOrdemServico.Reprovada, "Só é possível refazer o orçamento de uma O.S. reprovada.");
        Status = StatusOrdemServico.Aberta;
    }

    // ===== Execução =====

    public void IniciarExecucao()
    {
        GarantirStatus(StatusOrdemServico.Aprovada, "Só é possível iniciar a execução de uma O.S. aprovada.");
        Status = StatusOrdemServico.EmExecucao;
    }

    public void Concluir(DateTime? data = null)
    {
        GarantirStatus(StatusOrdemServico.EmExecucao, "Só é possível concluir uma O.S. em execução.");
        Status = StatusOrdemServico.Concluida;
        DataConclusao = data ?? DateTime.Now;
    }

    // Retorna true quando as peças já tinham saído do estoque e precisam ser estornadas
    public bool Cancelar()
    {
        if (!PodeCancelar)
            throw new RegraNegocioException("Não é possível cancelar uma O.S. em execução, concluída ou já cancelada.");

        var precisaEstornar = EstoqueBaixado;
        Status = StatusOrdemServico.Cancelada;
        return precisaEstornar;
    }

    // ===== Pós-serviço =====

    public void Avaliar(int nota, string? comentario)
    {
        GarantirStatus(StatusOrdemServico.Concluida, "Só é possível avaliar um serviço concluído.");

        if (NotaAvaliacao != null)
            throw new RegraNegocioException("Este serviço já foi avaliado.");
        if (nota is < 1 or > 5)
            throw new RegraNegocioException("A nota deve ser de 1 a 5.");

        NotaAvaliacao = nota;
        FeedbackCliente = string.IsNullOrWhiteSpace(comentario) ? null : comentario.Trim();
        DataAvaliacao = DateTime.Now;
    }

    public FotoOrdemServico AdicionarFoto(string caminhoArquivo, string? descricao, string? usuarioId)
    {
        if (Status == StatusOrdemServico.Cancelada)
            throw new RegraNegocioException("Não é possível anexar fotos a uma O.S. cancelada.");
        if (string.IsNullOrWhiteSpace(caminhoArquivo))
            throw new RegraNegocioException("Arquivo da foto inválido.");

        var foto = new FotoOrdemServico(caminhoArquivo, descricao, usuarioId);
        Fotos.Add(foto);
        return foto;
    }

    // ===== Auxiliares =====

    private void GarantirOrcamentoEditavel()
    {
        if (!PodeAlterarOrcamento)
            throw new RegraNegocioException("O orçamento não pode mais ser alterado nesta etapa da O.S.");
    }

    private void GarantirStatus(StatusOrdemServico esperado, string mensagem)
    {
        if (Status != esperado)
            throw new RegraNegocioException(mensagem);
    }

    // Se o orçamento mudar enquanto o cliente analisa, ele volta para "Aberta" e precisa ser reenviado
    private void VoltarParaAbertaSeAguardando()
    {
        if (Status == StatusOrdemServico.AguardandoAprovacao)
            Status = StatusOrdemServico.Aberta;
    }
}
