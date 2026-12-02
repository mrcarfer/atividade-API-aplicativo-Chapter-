using ChapterApi.Models;

namespace ChapterApi.Repositories;

public interface ILivroRepository
{
    Task<IReadOnlyList<Livro>> ObterTodosAsync(CancellationToken cancellationToken);
    Task<Livro?> ObterPorIdAsync(int id, CancellationToken cancellationToken);
    Task<Livro> CriarAsync(Livro livro, CancellationToken cancellationToken);
    Task<bool> AtualizarAsync(Livro livro, CancellationToken cancellationToken);
    Task<bool> ExcluirAsync(int id, CancellationToken cancellationToken);
}
