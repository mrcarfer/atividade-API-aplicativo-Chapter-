namespace ChapterApi.Models;

public sealed class Livro
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public int? QuantidadePaginas { get; set; }
    public bool? Disponivel { get; set; }
}
