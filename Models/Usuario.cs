namespace ChapterApi.Models;

public sealed class Usuario
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;

    // Pode conter a senha legada de demonstração ou o hash PBKDF2.
    // Nunca é retornado pela API.
    public string Senha { get; set; } = string.Empty;
}
