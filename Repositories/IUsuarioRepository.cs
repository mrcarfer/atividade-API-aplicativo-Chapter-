using ChapterApi.Models;

namespace ChapterApi.Repositories;

public interface IUsuarioRepository
{
    Task<Usuario?> ObterPorEmailAsync(string email, CancellationToken cancellationToken);
    Task<Usuario> CriarAsync(string email, string senhaHash, CancellationToken cancellationToken);
    Task AtualizarSenhaAsync(int id, string senhaHash, CancellationToken cancellationToken);
}
