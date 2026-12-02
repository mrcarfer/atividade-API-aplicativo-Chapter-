using System.ComponentModel.DataAnnotations;

namespace ChapterApi.DTOs;

public sealed class CriarLivroRequest
{
    [Required]
    [StringLength(150, MinimumLength = 1)]
    public string Titulo { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int? QuantidadePaginas { get; set; }

    [Required]
    public bool? Disponivel { get; set; }
}

public sealed class AtualizarLivroRequest
{
    [Required]
    [StringLength(150, MinimumLength = 1)]
    public string Titulo { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int? QuantidadePaginas { get; set; }

    [Required]
    public bool? Disponivel { get; set; }
}

public sealed class AtualizarParcialLivroRequest
{
    [StringLength(150, MinimumLength = 1)]
    public string? Titulo { get; set; }

    [Range(1, int.MaxValue)]
    public int? QuantidadePaginas { get; set; }

    public bool? Disponivel { get; set; }
}
