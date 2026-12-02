using System.Data;
using ChapterApi.Data;
using ChapterApi.Models;
using Microsoft.Data.SqlClient;

namespace ChapterApi.Repositories;

public sealed class UsuarioRepository(SqlConnectionFactory connectionFactory) : IUsuarioRepository
{
    public async Task<Usuario?> ObterPorEmailAsync(string email, CancellationToken cancellationToken)
    {
        const string sql = """
            SELECT TOP (1) Id, Email, Senha
            FROM dbo.Usuarios
            WHERE Email = @Email;
            """;

        await using var connection = await connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@Email", SqlDbType.VarChar, 255).Value = email;

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
        {
            return null;
        }

        return new Usuario
        {
            Id = reader.GetInt32(0),
            Email = reader.GetString(1),
            Senha = reader.GetString(2)
        };
    }

    public async Task<Usuario> CriarAsync(string email, string senhaHash, CancellationToken cancellationToken)
    {
        const string sql = """
            INSERT INTO dbo.Usuarios (Email, Senha)
            VALUES (@Email, @Senha);
            SELECT CAST(SCOPE_IDENTITY() AS INT);
            """;

        await using var connection = await connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@Email", SqlDbType.VarChar, 255).Value = email;
        command.Parameters.Add("@Senha", SqlDbType.VarChar, 120).Value = senhaHash;

        var id = await command.ExecuteScalarAsync(cancellationToken);
        return new Usuario { Id = Convert.ToInt32(id), Email = email, Senha = senhaHash };
    }

    public async Task AtualizarSenhaAsync(int id, string senhaHash, CancellationToken cancellationToken)
    {
        const string sql = "UPDATE dbo.Usuarios SET Senha = @Senha WHERE Id = @Id;";

        await using var connection = await connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
        command.Parameters.Add("@Senha", SqlDbType.VarChar, 120).Value = senhaHash;
        await command.ExecuteNonQueryAsync(cancellationToken);
    }
}
