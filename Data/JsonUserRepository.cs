using System.Text.Json;
using TicTacToeCoursework.Domain.Entities;
using TicTacToeCoursework.Domain.Interfaces;

namespace TicTacToeCoursework.Data;

public sealed class JsonUserRepository : IUserRepository
{
    private readonly object _lock = new object();
    private readonly JsonSerializerOptions _opt = new JsonSerializerOptions { WriteIndented = true };

    public User? FindByUsername(string username)
    {
        username = (username ?? "").Trim();
        if (username.Length == 0) return null;

        lock (_lock)
        {
            var list = Load();
            return list.FirstOrDefault(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
        }
    }

    public IReadOnlyList<User> GetAll()
    {
        lock (_lock)
        {
            return Load();
        }
    }

    public void Add(User user)
    {
        lock (_lock)
        {
            var list = Load();

            if (list.Any(u => u.Username.Equals(user.Username, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException("User already exists.");

            list.Add(user);
            Save(list);
        }
    }

    public void Update(User user)
    {
        lock (_lock)
        {
            var list = Load();
            int idx = list.FindIndex(u => u.Id == user.Id);

            if (idx == -1)
                idx = list.FindIndex(u => u.Username.Equals(user.Username, StringComparison.OrdinalIgnoreCase));

            if (idx == -1)
                list.Add(user);
            else
                list[idx] = user;

            Save(list);
        }
    }

    private List<User> Load()
    {
        Directory.CreateDirectory(JsonPaths.DataDir);

        if (!File.Exists(JsonPaths.UsersFile))
            return new List<User>();

        try
        {
            string json = File.ReadAllText(JsonPaths.UsersFile);
            if (string.IsNullOrWhiteSpace(json)) return new List<User>();
            return JsonSerializer.Deserialize<List<User>>(json, _opt) ?? new List<User>();
        }
        catch
        {
            return new List<User>();
        }
    }

    private void Save(List<User> users)
    {
        Directory.CreateDirectory(JsonPaths.DataDir);
        string json = JsonSerializer.Serialize(users, _opt);
        File.WriteAllText(JsonPaths.UsersFile, json);
    }
}
