using TicTacToeCoursework.Domain.Enums;
using TicTacToeCoursework.Domain.Game;

namespace TicTacToeCoursework.Domain.Interfaces;

public interface ITicTacToeEngine
{
    TicTacToeBoard Board { get; }
    bool IsFinished { get; }
    char PlayerSymbol { get; }
    char OpponentSymbol { get; }

    void Start(char playerSymbol, bool playerStarts);
    EngineUpdate HumanMove(int index);
    IReadOnlyList<(char Symbol, int Index)> Moves { get; }
    GameResult? FinalResult { get; }
}

public sealed class EngineUpdate
{
    public bool Accepted { get; init; }
    public string Message { get; init; } = "";

    public bool AiMoved { get; init; }
    public int? AiMoveIndex { get; init; }

    public bool Finished { get; init; }
    public GameResult? Result { get; init; }
}
