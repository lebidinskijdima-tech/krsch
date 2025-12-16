using TicTacToeCoursework.Domain.Enums;
using TicTacToeCoursework.Domain.Interfaces;

namespace TicTacToeCoursework.Domain.Services;

public sealed class RatingService : IRatingService
{
    public int GetDelta(GameResult result)
    {
        return result switch
        {
            GameResult.Win => 25,
            GameResult.Draw => 5,
            GameResult.Loss => -15,
            _ => 0
        };
    }
}
