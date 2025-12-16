namespace TicTacToeCoursework.Data;

internal static class JsonPaths
{
    public static string DataDir => Path.Combine(AppContext.BaseDirectory, "Data");
    public static string UsersFile => Path.Combine(DataDir, "users.json");
    public static string GamesFile => Path.Combine(DataDir, "games.json");
}
