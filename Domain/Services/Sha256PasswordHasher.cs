using System.Security.Cryptography;
using System.Text;
using TicTacToeCoursework.Domain.Interfaces;

namespace TicTacToeCoursework.Domain.Services;

public sealed class Sha256PasswordHasher : IPasswordHasher
{
    public string Hash(string input)
    {
        input ??= "";
        byte[] bytes = Encoding.UTF8.GetBytes(input);

        using var sha = SHA256.Create();
        byte[] hash = sha.ComputeHash(bytes);

        var sb = new StringBuilder(hash.Length * 2);
        foreach (var b in hash) sb.Append(b.ToString("x2"));
        return sb.ToString();
    }
}
