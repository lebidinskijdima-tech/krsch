using TicTacToeCoursework.Domain.Game;

namespace TicTacToeCoursework.Domain.Players;

public sealed class ComputerPlayer : PlayerBase
{
    private static readonly Random Rng = new Random();
    private readonly char _opponentSymbol;

    public ComputerPlayer(string name, char symbol, char opponentSymbol) : base(name, symbol)
    {
        _opponentSymbol = opponentSymbol;
    }

    public override int ChooseMove(TicTacToeBoard board)
    {
        int win = FindWinningMove(board, Symbol);
        if (win != -1) return win;

        int block = FindWinningMove(board, _opponentSymbol);
        if (block != -1) return block;

        if (board.IsFree(4)) return 4;

        int[] corners = [0, 2, 6, 8];
        var freeCorners = corners.Where(board.IsFree).ToList();
        if (freeCorners.Count > 0) return freeCorners[Rng.Next(freeCorners.Count)];

        int[] sides = [1, 3, 5, 7];
        var freeSides = sides.Where(board.IsFree).ToList();
        if (freeSides.Count > 0) return freeSides[Rng.Next(freeSides.Count)];

        var free = board.FreeCells();
        return free.Count == 0 ? 0 : free[Rng.Next(free.Count)];
    }

    private static int FindWinningMove(TicTacToeBoard board, char symbol)
    {
        foreach (var cell in board.FreeCells())
        {
            var test = new TicTacToeBoard(board.Snapshot());
            test.Place(cell, symbol);
            if (test.Winner() == symbol) return cell;
        }

        return -1;
    }
}
