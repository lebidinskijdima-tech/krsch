using TicTacToeCoursework.Domain.Entities;

namespace TicTacToeCoursework.Domain.Interfaces;

public interface IUserRepository
{
    User? FindByUsername(string username);
    IReadOnlyList<User> GetAll();
    void Add(User user);
    void Update(User user);
}
