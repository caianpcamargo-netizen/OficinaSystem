namespace OficinaSystem.Contracts;

// Objetos trocados entre a API REST e o aplicativo mobile.
// O mesmo projeto é referenciado pelos dois lados, garantindo que falem "a mesma língua".

// ===== Autenticação =====

public record LoginRequest(string Email, string Senha);

public record LoginResponse(string Token, DateTime ExpiraEm, string Nome, string Email, string Perfil);

public record UsuarioDto(string Nome, string Email, string Perfil);

// ===== Ordens de serviço =====

public record OrdemServicoResumoDto(
    int Id,
    DateTime DataAbertura,
    string Status,
    string StatusDescricao,
    string Veiculo,
    string Placa,
    string Cliente,
    string? Mecanico,
    decimal ValorTotal);

public record OrdemServicoDetalheDto(
    int Id,
    DateTime DataAbertura,
    DateTime? DataAprovacao,
    DateTime? DataConclusao,
    string Status,
    string StatusDescricao,
    string Veiculo,
    string Placa,
    string Cliente,
    string? Mecanico,
    string DescricaoProblema,
    string? Diagnostico,
    string? JustificativaReprovacao,
    decimal HorasTrabalhadas,
    decimal ValorHoraAplicado,
    decimal ValorPecas,
    decimal ValorMaoDeObra,
    decimal ValorTotal,
    int? NotaAvaliacao,
    string? FeedbackCliente,
    List<ItemPecaDto> Pecas,
    List<HistoricoDto> Historico,
    AcoesDto Acoes);

public record ItemPecaDto(int Id, int PecaId, string Codigo, string Descricao, int Quantidade, decimal PrecoUnitario, decimal Subtotal);

public record HistoricoDto(string Status, string StatusDescricao, DateTime Data);

// O que o usuário logado pode fazer nesta O.S. (o app mostra só os botões permitidos)
public record AcoesDto(
    bool PodeAprovar,
    bool PodeReprovar,
    bool PodeAvaliar,
    bool PodeEditarOrcamento,
    bool PodeRefazerOrcamento,
    bool PodeIniciar,
    bool PodeConcluir);

// ===== Requisições =====

public record OrcamentoRequest(string Diagnostico, decimal HorasTrabalhadas);

public record AdicionarPecaRequest(int PecaId, int Quantidade);

public record ReprovarRequest(string Justificativa);

public record AvaliacaoRequest(int Nota, string? Comentario);

// ===== Peças =====

public record PecaDto(int Id, string Codigo, string Descricao, decimal PrecoVenda, int Estoque);

// ===== Erros =====

public record ErroDto(string Mensagem);
