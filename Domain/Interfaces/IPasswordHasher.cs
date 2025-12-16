namespace TicTacToeCoursework.Domain.Interfaces;

public interface IPasswordHasher
{
    string Hash(string input);
}
