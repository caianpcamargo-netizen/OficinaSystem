using System.Data.Common;
using Microsoft.EntityFrameworkCore.Diagnostics;
using OficinaSystem.Application.Abstractions;

namespace OficinaSystem.Infrastructure.Persistence;

// Ao abrir a conexão, grava o Id do usuário logado no SESSION_CONTEXT do SQL Server.
// Assim a trigger de histórico (trg_OS_HistoricoStatus) sabe QUEM alterou o status da O.S.
public class UsuarioSessionContextInterceptor : DbConnectionInterceptor
{
    private readonly IUsuarioAtual _usuario;

    public UsuarioSessionContextInterceptor(IUsuarioAtual usuario)
    {
        _usuario = usuario;
    }

    public override void ConnectionOpened(DbConnection connection, ConnectionEndEventData eventData)
    {
        using var comando = CriarComando(connection);
        comando?.ExecuteNonQuery();
    }

    public override async Task ConnectionOpenedAsync(DbConnection connection, ConnectionEndEventData eventData, CancellationToken cancellationToken = default)
    {
        await using var comando = CriarComando(connection);
        if (comando != null)
            await comando.ExecuteNonQueryAsync(cancellationToken);
    }

    private DbCommand? CriarComando(DbConnection connection)
    {
        if (string.IsNullOrEmpty(_usuario.UserId))
            return null;

        var comando = connection.CreateCommand();
        comando.CommandText = "EXEC sp_set_session_context @key = N'UserId', @value = @UserId;";

        var parametro = comando.CreateParameter();
        parametro.ParameterName = "@UserId";
        parametro.Value = _usuario.UserId;
        comando.Parameters.Add(parametro);

        return comando;
    }
}
