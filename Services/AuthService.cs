using ChapterApi.DTOs;
using ChapterApi.Exceptions;
using ChapterApi.Repositories;
using Microsoft.Data.SqlClient;

namespace ChapterApi.Services;

public sealed class AuthService(
    IUsuarioRepository usuarios,
    IPasswordService passwords,
    ITokenService tokens)
{
    public async Task<UsuarioResponse> RegistrarAsync(
        RegistrarUsuarioRequest request,
        CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        if (await usuarios.ObterPorEmailAsync(email, cancellationToken) is not null)
        {
            throw new ConflictException("Já existe um usuário cadastrado com este e-mail.");
        }

        var senhaHash = passwords.Hash(request.Senha);

        try
        {
            var usuario = await usuarios.CriarAsync(email, senhaHash, cancellationToken);
            return new UsuarioResponse(usuario.Id, usuario.Email);
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            throw new ConflictException("Já existe um usuário cadastrado com este e-mail.");
        }
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var usuario = await usuarios.ObterPorEmailAsync(email, cancellationToken);

        if (usuario is null)
        {
            throw new UnauthorizedApiException("E-mail ou senha inválidos.");
        }

        if (!passwords.Verify(usuario.Senha, request.Senha, out var needsUpgrade))
        {
            throw new UnauthorizedApiException("E-mail ou senha inválidos.");
        }

        if (needsUpgrade)
        {
            await usuarios.AtualizarSenhaAsync(usuario.Id, passwords.Hash(request.Senha), cancellationToken);
        }

        var (token, expiresAt) = tokens.CreateToken(usuario);
        return new LoginResponse(token, expiresAt, "Bearer");
    }
}
