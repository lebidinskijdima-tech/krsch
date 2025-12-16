using TicTacToeCoursework.Domain.Entities;

namespace TicTacToeCoursework.Domain.Interfaces;

public interface IGameRepository
{
    void Add(GameRecord record);
    IReadOnlyList<GameRecord> GetByPlayer(string username);
}
