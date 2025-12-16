using TicTacToeCoursework.Domain.Enums;

namespace TicTacToeCoursework.Domain.Entities;

public sealed class GameRecord
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime PlayedAt { get; set; }

    public string Player { get; set; } = "";
    public string Opponent { get; set; } = "Computer";

    public char PlayerSymbol { get; set; } = 'X';
    public char OpponentSymbol { get; set; } = 'O';

    public GameResult Result { get; set; }

    public int RatingBefore { get; set; }
    public int RatingAfter { get; set; }
    public int RatingDelta { get; set; }

    public string Moves { get; set; } = "";
    public string FinalBoard { get; set; } = "";
}
