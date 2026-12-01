namespace OficinaSystem.Application.Common;

// Registro não existe (ou o usuário não tem permissão para saber que existe)
public class NaoEncontradoException : Exception
{
    public NaoEncontradoException(string mensagem) : base(mensagem)
    {
    }
}

// Usuário autenticado, mas sem permissão para a operação
public class AcessoNegadoException : Exception
{
    public AcessoNegadoException(string mensagem = "Você não tem permissão para realizar esta operação.") : base(mensagem)
    {
    }
}
