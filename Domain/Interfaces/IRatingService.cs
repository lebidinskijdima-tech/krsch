using TicTacToeCoursework.Domain.Enums;

namespace TicTacToeCoursework.Domain.Interfaces;

public interface IRatingService
{
    int GetDelta(GameResult result);
}
