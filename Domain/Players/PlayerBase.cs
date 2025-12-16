using TicTacToeCoursework.Domain.Game;

namespace TicTacToeCoursework.Domain.Players;

public abstract class PlayerBase
{
    public string Name { get; }
    public char Symbol { get; }

    protected PlayerBase(string name, char symbol)
    {
        Name = name;
        Symbol = symbol;
    }

    public abstract int ChooseMove(TicTacToeBoard board);
}
