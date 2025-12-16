using System;
using System.Drawing;
using System.Windows.Forms;
using TicTacToeCoursework.Domain.Entities;
using TicTacToeCoursework.Domain.Interfaces;
using TicTacToeCoursework.Domain.Services;

namespace TicTacToeCoursework.Presentation;

public sealed class LoginForm : Form
{
    private readonly AuthService _auth;
    private readonly TicTacToeAppService _app;
    private readonly IUserRepository _users;
    private readonly IGameRepository _games;

    private readonly TextBox _txtUser = new TextBox();
    private readonly TextBox _txtPass = new TextBox();
    private readonly Label _lblInfo = new Label();

    public LoginForm(AuthService auth, TicTacToeAppService app, IUserRepository users, IGameRepository games)
    {
        _auth = auth;
        _app = app;
        _users = users;
        _games = games;

        Text = "Хрестики-нулики — Вхід";
        StartPosition = FormStartPosition.CenterScreen;
        Width = 420;
        Height = 280;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        BuildUi();
    }

    private void BuildUi()
    {
        var title = new Label
        {
            Text = "Хрестики-нулики",
            Font = new Font(FontFamily.GenericSansSerif, 16, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(120, 18)
        };
        Controls.Add(title);

        var lblU = new Label { Text = "Username:", AutoSize = true, Location = new Point(40, 70) };
        Controls.Add(lblU);

        _txtUser.Location = new Point(130, 66);
        _txtUser.Width = 220;
        Controls.Add(_txtUser);

        var lblP = new Label { Text = "Password:", AutoSize = true, Location = new Point(40, 110) };
        Controls.Add(lblP);

        _txtPass.Location = new Point(130, 106);
        _txtPass.Width = 220;
        _txtPass.UseSystemPasswordChar = true;
        Controls.Add(_txtPass);

        var btnLogin = new Button { Text = "Вхід", Location = new Point(130, 150), Width = 105 };
        btnLogin.Click += (_, __) => DoLogin();
        Controls.Add(btnLogin);

        var btnReg = new Button { Text = "Реєстрація", Location = new Point(245, 150), Width = 105 };
        btnReg.Click += (_, __) => DoRegister();
        Controls.Add(btnReg);

        _lblInfo.AutoSize = false;
        _lblInfo.Width = 330;
        _lblInfo.Height = 40;
        _lblInfo.Location = new Point(40, 190);
        _lblInfo.ForeColor = Color.DarkRed;
        Controls.Add(_lblInfo);
    }

    private void DoRegister()
    {
        _lblInfo.Text = "";

        string u = _txtUser.Text.Trim();
        string p = _txtPass.Text;

        if (_auth.Register(u, p, out string err))
        {
            _lblInfo.ForeColor = Color.DarkGreen;
            _lblInfo.Text = " Реєстрація успішна! Тепер натисни 'Вхід'.";
        }
        else
        {
            _lblInfo.ForeColor = Color.DarkRed;
            _lblInfo.Text = "Реєстрація не пройдена " + err;
        }
    }

    private void DoLogin()
    {
        _lblInfo.Text = "";

        string u = _txtUser.Text.Trim();
        string p = _txtPass.Text;

        User? user = _auth.Login(u, p, out string err);
        if (user == null)
        {
            _lblInfo.ForeColor = Color.DarkRed;
            _lblInfo.Text = "Реєстрація не пройдена " + err;
            return;
        }

        Hide();
        using (var main = new MainForm(user, _app, _users, _games))
        {
            main.ShowDialog();
        }
        Show();
    }
}
