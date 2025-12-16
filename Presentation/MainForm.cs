using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using TicTacToeCoursework.Domain.Entities;
using TicTacToeCoursework.Domain.Enums;
using TicTacToeCoursework.Domain.Interfaces;
using TicTacToeCoursework.Domain.Services;

namespace TicTacToeCoursework.Presentation;

public sealed class MainForm : Form
{
    private readonly User _user;
    private readonly TicTacToeAppService _app;
    private readonly IUserRepository _users;
    private readonly IGameRepository _games;

    private readonly ITicTacToeEngine _engine = new TicTacToeEngine();

    private readonly TabControl _tabs = new TabControl();

    private readonly Label _lblUser = new Label();
    private readonly Label _lblStatus = new Label();

    private readonly ComboBox _cmbSymbol = new ComboBox();
    private readonly CheckBox _chkFirst = new CheckBox();

    private readonly Button[] _cells = new Button[9];

    private readonly TextBox _txtMove = new TextBox();
    private readonly Button _btnMove = new Button();

    private readonly DataGridView _gridTop = new DataGridView();
    private readonly DataGridView _gridHistory = new DataGridView();

    public MainForm(User user, TicTacToeAppService app, IUserRepository users, IGameRepository games)
    {
        _user = user;
        _app = app;
        _users = users;
        _games = games;

        Text = "Хрестики-нулики — Головне меню";
        StartPosition = FormStartPosition.CenterScreen;
        Width = 820;
        Height = 560;

        BuildUi();
        RefreshUserHeader();
        RefreshTop();
        RefreshHistory();
        StartNewGame();
    }

    private void BuildUi()
    {
        _tabs.Dock = DockStyle.Fill;
        Controls.Add(_tabs);

        var tabGame = new TabPage("Гра");
        var tabTop = new TabPage("Топ-10");
        var tabHist = new TabPage("Історія");

        _tabs.TabPages.Add(tabGame);
        _tabs.TabPages.Add(tabTop);
        _tabs.TabPages.Add(tabHist);

        BuildGameTab(tabGame);
        BuildTopTab(tabTop);
        BuildHistoryTab(tabHist);

        _tabs.SelectedIndexChanged += (_, __) =>
        {
            if (_tabs.SelectedTab == tabTop) RefreshTop();
            if (_tabs.SelectedTab == tabHist) RefreshHistory();
        };
    }

    private void BuildGameTab(TabPage tab)
    {
        var header = new Panel { Dock = DockStyle.Top, Height = 70 };
        tab.Controls.Add(header);

        _lblUser.AutoSize = true;
        _lblUser.Font = new Font(FontFamily.GenericSansSerif, 12, FontStyle.Bold);
        _lblUser.Location = new Point(12, 12);
        header.Controls.Add(_lblUser);

        var lblSymbol = new Label { Text = "Символ:", AutoSize = true, Location = new Point(12, 44) };
        header.Controls.Add(lblSymbol);

        _cmbSymbol.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbSymbol.Items.AddRange(new object[] { "X", "O" });
        _cmbSymbol.SelectedIndex = 0;
        _cmbSymbol.Location = new Point(70, 40);
        _cmbSymbol.Width = 60;
        header.Controls.Add(_cmbSymbol);

        _chkFirst.Text = "Я ходжу першим";
        _chkFirst.Checked = true;
        _chkFirst.AutoSize = true;
        _chkFirst.Location = new Point(150, 42);
        header.Controls.Add(_chkFirst);

        var btnNew = new Button { Text = "Нова гра", Location = new Point(300, 38), Width = 110 };
        btnNew.Click += (_, __) => StartNewGame();
        header.Controls.Add(btnNew);

        var btnLogout = new Button { Text = "Вийти", Location = new Point(420, 38), Width = 90 };
        btnLogout.Click += (_, __) => Close();
        header.Controls.Add(btnLogout);

        var content = new Panel { Dock = DockStyle.Fill, Padding = new Padding(12) };
        tab.Controls.Add(content);

        var left = new Panel { Dock = DockStyle.Left, Width = 380 };
        content.Controls.Add(left);

        var grid = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Width = 360,
            Height = 360,
            ColumnCount = 3,
            RowCount = 3
        };
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
        grid.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33f));
        grid.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33f));
        grid.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33f));
        left.Controls.Add(grid);

        for (int i = 0; i < 9; i++)
        {
            var b = new Button
            {
                Dock = DockStyle.Fill,
                Font = new Font(FontFamily.GenericSansSerif, 22, FontStyle.Bold),
                Tag = i
            };
            b.Click += CellClick;
            _cells[i] = b;
            grid.Controls.Add(b, i % 3, i / 3);
        }

        var movePanel = new GroupBox
        {
            Text = "Ввід ходу числом (1-9)",
            Dock = DockStyle.Top,
            Height = 90,
            Padding = new Padding(10),
            Top = 370
        };
        left.Controls.Add(movePanel);

        _txtMove.Width = 80;
        _txtMove.Location = new Point(14, 35);
        movePanel.Controls.Add(_txtMove);

        _btnMove.Text = "Зробити хід";
        _btnMove.Location = new Point(110, 33);
        _btnMove.Width = 120;
        _btnMove.Click += (_, __) => MoveByNumber();
        movePanel.Controls.Add(_btnMove);

        var hint = new Label
        {
            AutoSize = true,
            Text = @"На пустих клітинках показані числа.
Можна клікнути або ввести число 1–9.",
            Location = new Point(14, 60)
        };
        movePanel.Controls.Add(hint);

        var right = new Panel { Dock = DockStyle.Fill, Padding = new Padding(12, 0, 0, 0) };
        content.Controls.Add(right);

        _lblStatus.Dock = DockStyle.Top;
        _lblStatus.Height = 120;
        _lblStatus.Font = new Font(FontFamily.GenericSansSerif, 11, FontStyle.Regular);
        _lblStatus.Text = "";
        right.Controls.Add(_lblStatus);

        var rules = new Label
        {
            Dock = DockStyle.Fill,

 Text = @"Функції:
- Реєстрація/вхід
- Гра проти комп'ютера
- Оновлення рейтингу після гри
- Топ-10 рейтингу
- Історія ігор (JSON)",
            Font = new Font(FontFamily.GenericSansSerif, 10, FontStyle.Regular)
        };
        right.Controls.Add(rules);
    }

    private void BuildTopTab(TabPage tab)
    {
        _gridTop.Dock = DockStyle.Fill;
        _gridTop.ReadOnly = true;
        _gridTop.AllowUserToAddRows = false;
        _gridTop.AllowUserToDeleteRows = false;
        _gridTop.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        tab.Controls.Add(_gridTop);
    }

    private void BuildHistoryTab(TabPage tab)
    {
        _gridHistory.Dock = DockStyle.Fill;
        _gridHistory.ReadOnly = true;
        _gridHistory.AllowUserToAddRows = false;
        _gridHistory.AllowUserToDeleteRows = false;
        _gridHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        tab.Controls.Add(_gridHistory);
    }

    private void RefreshUserHeader()
    {
        _lblUser.Text = $"👤 {_user.Username}   ⭐ Rating: {_user.Rating}";
    }

    private void StartNewGame()
    {
        char ps = _cmbSymbol.SelectedItem?.ToString() == "O" ? 'O' : 'X';
        bool playerStarts = _chkFirst.Checked;

        _engine.Start(ps, playerStarts);
        _lblStatus.Text = "Нова гра почалась 🙂";

        UpdateBoardButtons();
    }

    private void UpdateBoardButtons()
    {
        for (int i = 0; i < 9; i++)
        {
            char c = _engine.Board[i];
            _cells[i].Text = c == '.' ? (i + 1).ToString() : c.ToString();
            _cells[i].Enabled = (c == '.' && !_engine.IsFinished);
        }

        if (_engine.IsFinished)
        {
            foreach (var b in _cells) b.Enabled = false;
        }
    }

    private void CellClick(object? sender, EventArgs e)
    {
        if (sender is not Button btn) return;
        int idx = (int)btn.Tag;
        ApplyHumanMove(idx);
    }

    private void MoveByNumber()
    {
        string s = _txtMove.Text.Trim();
        if (!int.TryParse(s, out int pos) || pos < 1 || pos > 9)
        {
            MessageBox.Show("Введи число від 1 до 9.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        ApplyHumanMove(pos - 1);
    }

    private void ApplyHumanMove(int idx)
    {
        var upd = _engine.HumanMove(idx);

        if (!upd.Accepted)
        {
            _lblStatus.Text = upd.Message;
            UpdateBoardButtons();
            return;
        }

        UpdateBoardButtons();

        if (upd.Finished && upd.Result != null)
        {
            FinishGame(upd.Result.Value);
            return;
        }

        _lblStatus.Text = upd.Message;
        UpdateBoardButtons();
    }

    private void FinishGame(GameResult result)
    {
        var record = _app.SaveFinishedGame(
            _user,
            _engine.PlayerSymbol,
            _engine.OpponentSymbol,
            result,
            _engine.Moves,
            _engine.Board.Snapshot()
        );

        RefreshUserHeader();
        RefreshTop();
        RefreshHistory();

        string text = result switch
        {
            GameResult.Win => " Перемога!",
            GameResult.Loss => " Поразка.",
            _ => " Нічия."
        };

        _lblStatus.Text = $"{text}\nРейтинг: {record.RatingBefore} → {record.RatingAfter} ({record.RatingDelta:+#;-#;0})";
        UpdateBoardButtons();
    }

    private void RefreshTop()
    {
        var top = _users.GetAll()
            .OrderByDescending(u => u.Rating)
            .ThenBy(u => u.Username)
            .Take(10)
            .Select((u, i) => new { Place = i + 1, Username = u.Username, Rating = u.Rating })
            .ToList();

        _gridTop.DataSource = top;
    }

    private void RefreshHistory()
    {
        var hist = _games.GetByPlayer(_user.Username)
            .OrderByDescending(g => g.PlayedAt)
            .Take(50)
            .Select(g => new
            {
                PlayedAt = g.PlayedAt.ToString("yyyy-MM-dd HH:mm"),
                Result = g.Result.ToString(),
                RatingDelta = g.RatingDelta,
                Symbols = $"{g.PlayerSymbol}/{g.OpponentSymbol}",
                Moves = g.Moves
            })
            .ToList();

        _gridHistory.DataSource = hist;
    }
}
