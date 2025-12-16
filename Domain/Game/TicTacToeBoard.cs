namespace TicTacToeCoursework.Domain.Game;

public sealed class TicTacToeBoard
{
    private readonly char[] _cells = new char[9];

    public TicTacToeBoard()
    {
        for (int i = 0; i < 9; i++) _cells[i] = '.';
    }

    public TicTacToeBoard(string snapshot)
    {
        for (int i = 0; i < 9; i++) _cells[i] = '.';

        if (string.IsNullOrWhiteSpace(snapshot) || snapshot.Length < 9) return;

        for (int i = 0; i < 9; i++)
        {
            char c = snapshot[i];
            _cells[i] = (c == 'X' || c == 'O') ? c : '.';
        }
    }

    public char this[int index] => _cells[index];

    public bool IsFree(int index) => _cells[index] == '.';

    public bool Place(int index, char symbol)
    {
        if (index < 0 || index > 8) return false;
        if (!IsFree(index)) return false;
        _cells[index] = symbol;
        return true;
    }

    public IReadOnlyList<int> FreeCells()
    {
        var list = new List<int>();
        for (int i = 0; i < 9; i++)
            if (_cells[i] == '.') list.Add(i);
        return list;
    }

    public bool IsFull() => FreeCells().Count == 0;

    public string Snapshot() => new string(_cells);

    public char? Winner()
    {
        int[][] lines =
        [
            [0,1,2],[3,4,5],[6,7,8],
            [0,3,6],[1,4,7],[2,5,8],
            [0,4,8],[2,4,6]
        ];

        foreach (var l in lines)
        {
            char a = _cells[l[0]];
            if (a == '.') continue;
            if (a == _cells[l[1]] && a == _cells[l[2]]) return a;
        }

        return null;
    }
}
