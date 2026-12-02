using ChapterApi.DTOs;
using ChapterApi.Exceptions;
using ChapterApi.Models;
using ChapterApi.Repositories;

namespace ChapterApi.Services;

public sealed class LivroService(ILivroRepository livros)
{
    public Task<IReadOnlyList<Livro>> ObterTodosAsync(CancellationToken cancellationToken) =>
        livros.ObterTodosAsync(cancellationToken);

    public async Task<Livro> ObterPorIdAsync(int id, CancellationToken cancellationToken)
    {
        ValidarId(id);
        return await livros.ObterPorIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Livro com id {id} não encontrado.");
    }

    public async Task<Livro> CriarAsync(CriarLivroRequest request, CancellationToken cancellationToken)
    {
        var titulo = ValidarTitulo(request.Titulo);

        var livro = new Livro
        {
            Titulo = titulo,
            QuantidadePaginas = request.QuantidadePaginas,
            Disponivel = request.Disponivel
        };

        return await livros.CriarAsync(livro, cancellationToken);
    }

    public async Task AtualizarAsync(int id, AtualizarLivroRequest request, CancellationToken cancellationToken)
    {
        ValidarId(id);
        var atual = await ObterPorIdAsync(id, cancellationToken);

        atual.Titulo = ValidarTitulo(request.Titulo);
        atual.QuantidadePaginas = request.QuantidadePaginas;
        atual.Disponivel = request.Disponivel;

        if (!await livros.AtualizarAsync(atual, cancellationToken))
        {
            throw new NotFoundException($"Livro com id {id} não encontrado.");
        }
    }

    public async Task AtualizarParcialAsync(
        int id,
        AtualizarParcialLivroRequest request,
        CancellationToken cancellationToken)
    {
        ValidarId(id);

        if (request.Titulo is null &&
            request.QuantidadePaginas is null &&
            request.Disponivel is null)
        {
            throw new BadRequestApiException("Informe pelo menos um campo para atualizar.");
        }

        var atual = await ObterPorIdAsync(id, cancellationToken);

        if (request.Titulo is not null)
        {
            atual.Titulo = ValidarTitulo(request.Titulo);
        }

        if (request.QuantidadePaginas.HasValue)
        {
            atual.QuantidadePaginas = request.QuantidadePaginas.Value;
        }

        if (request.Disponivel.HasValue)
        {
            atual.Disponivel = request.Disponivel.Value;
        }

        if (!await livros.AtualizarAsync(atual, cancellationToken))
        {
            throw new NotFoundException($"Livro com id {id} não encontrado.");
        }
    }

    public async Task ExcluirAsync(int id, CancellationToken cancellationToken)
    {
        ValidarId(id);
        if (!await livros.ExcluirAsync(id, cancellationToken))
        {
            throw new NotFoundException($"Livro com id {id} não encontrado.");
        }
    }

    private static void ValidarId(int id)
    {
        if (id <= 0)
        {
            throw new BadRequestApiException("O id deve ser maior que zero.");
        }
    }

    private static string ValidarTitulo(string titulo)
    {
        var valor = titulo?.Trim();
        if (string.IsNullOrWhiteSpace(valor))
        {
            throw new BadRequestApiException("O título do livro é obrigatório.");
        }

        if (valor.Length > 150)
        {
            throw new BadRequestApiException("O título deve possuir no máximo 150 caracteres.");
        }

        return valor;
    }
}
