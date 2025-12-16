using System.Text;
using TicTacToeCoursework.Domain.Entities;
using TicTacToeCoursework.Domain.Enums;
using TicTacToeCoursework.Domain.Interfaces;

namespace TicTacToeCoursework.Domain.Services;

public sealed class TicTacToeAppService
{
    private readonly IUserRepository _users;
    private readonly IGameRepository _games;
    private readonly IRatingService _rating;
    private readonly IClock _clock;

    public TicTacToeAppService(IUserRepository users, IGameRepository games, IRatingService rating, IClock clock)
    {
        _users = users;
        _games = games;
        _rating = rating;
        _clock = clock;
    }

    public GameRecord SaveFinishedGame(User user, char playerSymbol, char opponentSymbol, GameResult result,
        IReadOnlyList<(char Symbol, int Index)> moves, string finalBoardSnapshot)
    {
        int before = user.Rating;
        int delta = _rating.GetDelta(result);
        int after = Math.Max(0, before + delta);

        user.Rating = after;
        _users.Update(user);

        var record = new GameRecord
        {
            PlayedAt = _clock.Now,
            Player = user.Username,
            Opponent = "Computer",
            PlayerSymbol = playerSymbol,
            OpponentSymbol = opponentSymbol,
            Result = result,
            RatingBefore = before,
            RatingAfter = after,
            RatingDelta = after - before,
            Moves = SerializeMoves(moves),
            FinalBoard = NormalizeBoard(finalBoardSnapshot)
        };

        _games.Add(record);
        return record;
    }

    private static string SerializeMoves(IReadOnlyList<(char Symbol, int Index)> moves)
    {
        var sb = new StringBuilder();
        for (int i = 0; i < moves.Count; i++)
        {
            var m = moves[i];
            if (i > 0) sb.Append(',');
            sb.Append(m.Symbol);
            sb.Append(':');
            sb.Append(m.Index + 1);
        }
        return sb.ToString();
    }

    private static string NormalizeBoard(string snapshot)
    {
        if (string.IsNullOrWhiteSpace(snapshot) || snapshot.Length < 9) return ".........";
        var chars = snapshot.Take(9).Select(c => c == 'X' || c == 'O' ? c : '.').ToArray();
        return new string(chars);
    }
}
