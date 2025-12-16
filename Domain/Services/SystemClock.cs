using TicTacToeCoursework.Domain.Interfaces;

namespace TicTacToeCoursework.Domain.Services;

public sealed class SystemClock : IClock
{
    public DateTime Now => DateTime.Now;
}
