using TicTacToeCoursework.Domain.Enums;
using TicTacToeCoursework.Domain.Game;
using TicTacToeCoursework.Domain.Interfaces;
using TicTacToeCoursework.Domain.Players;

namespace TicTacToeCoursework.Domain.Services;

public sealed class TicTacToeEngine : ITicTacToeEngine
{
    private TicTacToeBoard _board = new TicTacToeBoard();
    private readonly List<(char Symbol, int Index)> _moves = new List<(char Symbol, int Index)>();

    private bool _playerTurn;
    private PlayerBase? _ai;

    public TicTacToeBoard Board => _board;
    public bool IsFinished { get; private set; }

    public char PlayerSymbol { get; private set; }
    public char OpponentSymbol { get; private set; }

    public IReadOnlyList<(char Symbol, int Index)> Moves => _moves;
    public GameResult? FinalResult { get; private set; }

    public void Start(char playerSymbol, bool playerStarts)
    {
        PlayerSymbol = playerSymbol == 'O' ? 'O' : 'X';
        OpponentSymbol = PlayerSymbol == 'X' ? 'O' : 'X';

        _board = new TicTacToeBoard();
        _moves.Clear();
        IsFinished = false;
        FinalResult = null;

        _playerTurn = playerStarts;
        _ai = new ComputerPlayer("Computer", OpponentSymbol, PlayerSymbol);

        if (!_playerTurn)
        {
            int aiMove = _ai.ChooseMove(_board);
            _board.Place(aiMove, OpponentSymbol);
            _moves.Add((OpponentSymbol, aiMove));
            _playerTurn = true;
        }
    }

    public EngineUpdate HumanMove(int index)
    {
        if (IsFinished)
            return new EngineUpdate { Accepted = false, Message = "Гра вже завершена.", Finished = true, Result = FinalResult };

        if (index < 0 || index > 8)
            return new EngineUpdate { Accepted = false, Message = "Невірна клітинка." };

        if (!_playerTurn)
            return new EngineUpdate { Accepted = false, Message = "Зараз хід комп'ютера." };

        if (!_board.IsFree(index))
            return new EngineUpdate { Accepted = false, Message = "Клітинка зайнята." };

        _board.Place(index, PlayerSymbol);
        _moves.Add((PlayerSymbol, index));

        var w = _board.Winner();
        if (w != null || _board.IsFull())
        {
            Finish(w);
            return new EngineUpdate { Accepted = true, Message = "Хід прийнято.", Finished = true, Result = FinalResult };
        }

        _playerTurn = false;

        int aiMove = _ai!.ChooseMove(_board);
        _board.Place(aiMove, OpponentSymbol);
        _moves.Add((OpponentSymbol, aiMove));

        w = _board.Winner();
        if (w != null || _board.IsFull())
        {
            Finish(w);
            return new EngineUpdate { Accepted = true, Message = "Комп'ютер зробив хід.", AiMoved = true, AiMoveIndex = aiMove, Finished = true, Result = FinalResult };
        }

        _playerTurn = true;
        return new EngineUpdate { Accepted = true, Message = "Комп'ютер зробив хід.", AiMoved = true, AiMoveIndex = aiMove };
    }

    private void Finish(char? winnerSymbol)
    {
        IsFinished = true;

        if (winnerSymbol == null)
        {
            FinalResult = GameResult.Draw;
            return;
        }

        FinalResult = winnerSymbol == PlayerSymbol ? GameResult.Win : GameResult.Loss;
    }
}
