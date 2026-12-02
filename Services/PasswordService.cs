using System.Security.Cryptography;
using System.Text;

namespace ChapterApi.Services;

public interface IPasswordService
{
    string Hash(string password);
    bool Verify(string storedValue, string providedPassword, out bool needsUpgrade);
}

public sealed class PasswordService : IPasswordService
{
    private const int Iterations = 210_000;
    private const int SaltSize = 16;
    private const int HashSize = 32;
    private const string Prefix = "PBKDF2";

    public string Hash(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(SaltSize);
        var hash = Rfc2898DeriveBytes.Pbkdf2(
            password, salt, Iterations, HashAlgorithmName.SHA256, HashSize);

        // O formato gerado cabe no campo Senha VARCHAR(120) do db.sql do SENAI.
        return $"{Prefix}${Iterations}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
    }

    public bool Verify(string storedValue, string providedPassword, out bool needsUpgrade)
    {
        needsUpgrade = false;

        if (!storedValue.StartsWith(Prefix + "$", StringComparison.Ordinal))
        {
            // Compatibilidade somente com o usuário de demonstração criado pelo db.sql.
            var storedBytes = Encoding.UTF8.GetBytes(storedValue);
            var providedBytes = Encoding.UTF8.GetBytes(providedPassword);

            if (storedBytes.Length != providedBytes.Length)
            {
                return false;
            }

            var legacyMatch = CryptographicOperations.FixedTimeEquals(storedBytes, providedBytes);
            needsUpgrade = legacyMatch;
            return legacyMatch;
        }

        var parts = storedValue.Split('$');
        if (parts.Length != 4 ||
            !int.TryParse(parts[1], out var iterations) ||
            iterations < 100_000 ||
            iterations > 1_000_000)
        {
            return false;
        }

        try
        {
            var salt = Convert.FromBase64String(parts[2]);
            var expectedHash = Convert.FromBase64String(parts[3]);
            if (salt.Length != SaltSize || expectedHash.Length != HashSize)
            {
                return false;
            }

            var actualHash = Rfc2898DeriveBytes.Pbkdf2(
                providedPassword, salt, iterations, HashAlgorithmName.SHA256, HashSize);

            return CryptographicOperations.FixedTimeEquals(expectedHash, actualHash);
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
