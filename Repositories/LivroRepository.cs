using System.Data;
using ChapterApi.Data;
using ChapterApi.Models;
using Microsoft.Data.SqlClient;

namespace ChapterApi.Repositories;

public sealed class LivroRepository(SqlConnectionFactory connectionFactory) : ILivroRepository
{
    public async Task<IReadOnlyList<Livro>> ObterTodosAsync(CancellationToken cancellationToken)
    {
        const string sql = """
            SELECT Id, Titulo, QuantidadePaginas, Disponivel
            FROM dbo.Livros
            ORDER BY Id;
            """;

        await using var connection = await connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        await using var command = new SqlCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        var livros = new List<Livro>();
        while (await reader.ReadAsync(cancellationToken))
        {
            livros.Add(Mapear(reader));
        }

        return livros;
    }

    public async Task<Livro?> ObterPorIdAsync(int id, CancellationToken cancellationToken)
    {
        const string sql = """
            SELECT Id, Titulo, QuantidadePaginas, Disponivel
            FROM dbo.Livros
            WHERE Id = @Id;
            """;

        await using var connection = await connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken) ? Mapear(reader) : null;
    }

    public async Task<Livro> CriarAsync(Livro livro, CancellationToken cancellationToken)
    {
        const string sql = """
            INSERT INTO dbo.Livros (Titulo, QuantidadePaginas, Disponivel)
            VALUES (@Titulo, @QuantidadePaginas, @Disponivel);
            SELECT CAST(SCOPE_IDENTITY() AS INT);
            """;

        await using var connection = await connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        await using var command = new SqlCommand(sql, connection);

        command.Parameters.Add("@Titulo", SqlDbType.VarChar, 150).Value = livro.Titulo;
        command.Parameters.Add("@QuantidadePaginas", SqlDbType.Int).Value =
            (object?)livro.QuantidadePaginas ?? DBNull.Value;
        command.Parameters.Add("@Disponivel", SqlDbType.Bit).Value =
            (object?)livro.Disponivel ?? DBNull.Value;

        var id = await command.ExecuteScalarAsync(cancellationToken);
        livro.Id = Convert.ToInt32(id);
        return livro;
    }

    public async Task<bool> AtualizarAsync(Livro livro, CancellationToken cancellationToken)
    {
        const string sql = """
            UPDATE dbo.Livros
            SET Titulo = @Titulo,
                QuantidadePaginas = @QuantidadePaginas,
                Disponivel = @Disponivel
            WHERE Id = @Id;
            """;

        await using var connection = await connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        await using var command = new SqlCommand(sql, connection);

        command.Parameters.Add("@Id", SqlDbType.Int).Value = livro.Id;
        command.Parameters.Add("@Titulo", SqlDbType.VarChar, 150).Value = livro.Titulo;
        command.Parameters.Add("@QuantidadePaginas", SqlDbType.Int).Value =
            (object?)livro.QuantidadePaginas ?? DBNull.Value;
        command.Parameters.Add("@Disponivel", SqlDbType.Bit).Value =
            (object?)livro.Disponivel ?? DBNull.Value;

        return await command.ExecuteNonQueryAsync(cancellationToken) > 0;
    }

    public async Task<bool> ExcluirAsync(int id, CancellationToken cancellationToken)
    {
        const string sql = "DELETE FROM dbo.Livros WHERE Id = @Id;";

        await using var connection = await connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

        return await command.ExecuteNonQueryAsync(cancellationToken) > 0;
    }

    private static Livro Mapear(SqlDataReader reader) => new()
    {
        Id = reader.GetInt32(0),
        Titulo = reader.GetString(1),
        QuantidadePaginas = reader.IsDBNull(2) ? null : reader.GetInt32(2),
        Disponivel = reader.IsDBNull(3) ? null : reader.GetBoolean(3)
    };
}
