using TicTacToeCoursework.Domain.Entities;
using TicTacToeCoursework.Domain.Interfaces;

namespace TicTacToeCoursework.Domain.Services;

public sealed class AuthService
{
    private readonly IUserRepository _users;
    private readonly IPasswordHasher _hasher;

    public AuthService(IUserRepository users, IPasswordHasher hasher)
    {
        _users = users;
        _hasher = hasher;
    }

    public bool Register(string username, string password, out string error)
    {
        error = "";

        username = (username ?? "").Trim();
        password ??= "";

        if (username.Length < 3)
        {
            error = "Username має бути мінімум 3 символи.";
            return false;
        }

        if (password.Length < 4)
        {
            error = "Password має бути мінімум 4 символи.";
            return false;
        }

        if (_users.FindByUsername(username) != null)
        {
            error = "Такий користувач вже існує.";
            return false;
        }

        var user = new User
        {
            Username = username,
            PasswordHash = _hasher.Hash(password),
            Rating = 1000
        };

        _users.Add(user);
        return true;
    }

    public User? Login(string username, string password, out string error)
    {
        error = "";

        username = (username ?? "").Trim();
        password ??= "";

        var user = _users.FindByUsername(username);
        if (user == null)
        {
            error = "Користувача не знайдено.";
            return null;
        }

        var hash = _hasher.Hash(password);
        if (!string.Equals(user.PasswordHash, hash, StringComparison.OrdinalIgnoreCase))
        {
            error = "Невірний пароль.";
            return null;
        }

        return user;
    }
}
