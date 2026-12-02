using ChapterApi.DTOs;
using ChapterApi.Models;
using ChapterApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChapterApi.Controllers;

[ApiController]
[Route("api/livros")]
[Produces("application/json")]
public sealed class LivrosController(LivroService service) : ControllerBase
{
    /// <summary>Lista todos os livros.</summary>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IReadOnlyList<Livro>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<Livro>>> ObterTodos(CancellationToken cancellationToken)
    {
        var resultado = await service.ObterTodosAsync(cancellationToken);
        return Ok(resultado);
    }

    /// <summary>Consulta um livro pelo identificador.</summary>
    [HttpGet("{id:int}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(Livro), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Livro>> ObterPorId(int id, CancellationToken cancellationToken)
    {
        var livro = await service.ObterPorIdAsync(id, cancellationToken);
        return Ok(livro);
    }

    /// <summary>Cadastra um livro. Requer autenticação JWT.</summary>
    [HttpPost]
    [Authorize]
    [ProducesResponseType(typeof(Livro), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<Livro>> Criar(
        [FromBody] CriarLivroRequest request,
        CancellationToken cancellationToken)
    {
        var livro = await service.CriarAsync(request, cancellationToken);
        return CreatedAtAction(nameof(ObterPorId), new { id = livro.Id }, livro);
    }

    /// <summary>Atualiza todos os campos de um livro. Requer autenticação JWT.</summary>
    [HttpPut("{id:int}")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Atualizar(
        int id,
        [FromBody] AtualizarLivroRequest request,
        CancellationToken cancellationToken)
    {
        await service.AtualizarAsync(id, request, cancellationToken);
        return NoContent();
    }

    /// <summary>Atualiza parcialmente um livro. Requer autenticação JWT.</summary>
    [HttpPatch("{id:int}")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> AtualizarParcial(
        int id,
        [FromBody] AtualizarParcialLivroRequest request,
        CancellationToken cancellationToken)
    {
        await service.AtualizarParcialAsync(id, request, cancellationToken);
        return NoContent();
    }

    /// <summary>Exclui um livro. Requer autenticação JWT.</summary>
    [HttpDelete("{id:int}")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Excluir(int id, CancellationToken cancellationToken)
    {
        await service.ExcluirAsync(id, cancellationToken);
        return NoContent();
    }
}
