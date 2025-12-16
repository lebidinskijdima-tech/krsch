using System.Text.Json;
using TicTacToeCoursework.Domain.Entities;
using TicTacToeCoursework.Domain.Interfaces;

namespace TicTacToeCoursework.Data;

public sealed class JsonGameRepository : IGameRepository
{
    private readonly object _lock = new object();
    private readonly JsonSerializerOptions _opt = new JsonSerializerOptions { WriteIndented = true };

    public void Add(GameRecord record)
    {
        lock (_lock)
        {
            var list = Load();
            list.Add(record);
            Save(list);
        }
    }

    public IReadOnlyList<GameRecord> GetByPlayer(string username)
    {
        username = (username ?? "").Trim();
        if (username.Length == 0) return Array.Empty<GameRecord>();

        lock (_lock)
        {
            var list = Load();
            return list
                .Where(g => g.Player.Equals(username, StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(g => g.PlayedAt)
                .ToList();
        }
    }

    private List<GameRecord> Load()
    {
        Directory.CreateDirectory(JsonPaths.DataDir);

        if (!File.Exists(JsonPaths.GamesFile))
            return new List<GameRecord>();

        try
        {
            string json = File.ReadAllText(JsonPaths.GamesFile);
            if (string.IsNullOrWhiteSpace(json)) return new List<GameRecord>();
            return JsonSerializer.Deserialize<List<GameRecord>>(json, _opt) ?? new List<GameRecord>();
        }
        catch
        {
            return new List<GameRecord>();
        }
    }

    private void Save(List<GameRecord> games)
    {
        Directory.CreateDirectory(JsonPaths.DataDir);
        string json = JsonSerializer.Serialize(games, _opt);
        File.WriteAllText(JsonPaths.GamesFile, json);
    }
}
