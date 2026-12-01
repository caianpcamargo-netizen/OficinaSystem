namespace OficinaSystem.Domain.Common;

// Lançada quando uma operação viola uma regra de negócio (ex.: aprovar uma O.S. que não está aguardando aprovação).
// A mensagem é amigável e pode ser exibida diretamente ao usuário.
public class RegraNegocioException : Exception
{
    public RegraNegocioException(string mensagem) : base(mensagem)
    {
    }
}
