using System.ComponentModel.DataAnnotations;

namespace ChapterApi.DTOs;

public sealed class RegistrarUsuarioRequest
{
    [Required]
    [EmailAddress]
    [StringLength(255)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [StringLength(72, MinimumLength = 8)]
    public string Senha { get; set; } = string.Empty;
}

public sealed class LoginRequest
{
    [Required]
    [EmailAddress]
    [StringLength(255)]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Senha { get; set; } = string.Empty;
}

public sealed record UsuarioResponse(int Id, string Email);

public sealed record LoginResponse(string Token, DateTimeOffset ExpiraEm, string Tipo);
