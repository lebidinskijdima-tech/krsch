namespace TicTacToeCoursework.Domain.Entities;

public sealed class User
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Username { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public int Rating { get; set; } = 1000;

    public override string ToString() => $"{Username} (rating: {Rating})";
}
