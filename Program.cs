using System;
using System.Windows.Forms;
using TicTacToeCoursework.Data;
using TicTacToeCoursework.Domain.Interfaces;
using TicTacToeCoursework.Domain.Services;
using TicTacToeCoursework.Presentation;

namespace TicTacToeCoursework;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        IPasswordHasher hasher = new Sha256PasswordHasher();
        IClock clock = new SystemClock();

        IUserRepository users = new JsonUserRepository();
        IGameRepository games = new JsonGameRepository();

        IRatingService rating = new RatingService();
        var auth = new AuthService(users, hasher);
        var app = new TicTacToeAppService(users, games, rating, clock);

        Application.Run(new LoginForm(auth, app, users, games));
    }
}
