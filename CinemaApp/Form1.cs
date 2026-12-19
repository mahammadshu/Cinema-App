using CinemaApp.BLL.DTOs;
using CinemaApp.BLL.Services;

namespace CinemaApp;

public partial class Form1 : Form
{
    private readonly MovieService _movieService;
    private readonly SessionService _sessionService;
    private readonly TicketService _ticketService;
    private readonly ReportService _reportService;

    // Rəng palitrası (Modern Dark Cinema Theme)
    private readonly Color _bgDark = Color.FromArgb(18, 18, 30);
    private readonly Color _panelDark = Color.FromArgb(28, 28, 45);
    private readonly Color _cardDark = Color.FromArgb(36, 36, 58);
    private readonly Color _accentCyan = Color.FromArgb(0, 194, 203);
    private readonly Color _accentPurple = Color.FromArgb(124, 92, 255);
    private readonly Color _seatFree = Color.FromArgb(46, 204, 113);
    private readonly Color _seatTaken = Color.FromArgb(231, 76, 60);
    private readonly Color _seatSelected = Color.FromArgb(52, 152, 219);
    private readonly Color _textLight = Color.FromArgb(240, 240, 245);
    private readonly Color _textMuted = Color.FromArgb(160, 165, 185);

    private DataGridView _dgvMovies = new();
    private DataGridView _dgvSessions = new();
    private DataGridView _dgvTickets = new();
    private ComboBox _cmbSessionsForTicket = new();
    private FlowLayoutPanel _seatPanel = new();
    private Label _lblSelectedSeat = new();
    private TextBox _txtCustomerName = new();
    private NumericUpDown _numCustomerAge = new();

    // Hesabat kartları
    private Label _lblTotalMoviesVal = new();
    private Label _lblTotalSessionsVal = new();
    private Label _lblTotalTicketsVal = new();
    private Label _lblTotalRevenueVal = new();

    private int _selectedSeatNumber = 0;

    public Form1()
    {
        var storage = AppStorageType.File;
        _movieService = ServiceFactory.CreateMovieService(storage);
        _sessionService = ServiceFactory.CreateSessionService(storage);
        _ticketService = ServiceFactory.CreateTicketService(storage);
        _reportService = ServiceFactory.CreateReportService(storage);

        SeedInitialData();
        BuildUI();
        RefreshAllData();
    }

    private void SeedInitialData()
    {
        if (_movieService.GetAll().Count > 0) return;

        _movieService.Add(new MovieDto { Title = "Inception", Genre = "Sci-Fi", DurationMinutes = 148, AgeLimit = 16 });
        _movieService.Add(new MovieDto { Title = "Interstellar", Genre = "Sci-Fi", DurationMinutes = 169, AgeLimit = 12 });
        _movieService.Add(new MovieDto { Title = "Toy Story", Genre = "Animasiya", DurationMinutes = 81, AgeLimit = 0 });

        var movies = _movieService.GetAll();
        if (_sessionService.GetAll().Count == 0 && movies.Count >= 3)
        {
            _sessionService.Add(new SessionDto { MovieId = movies[0].Id, HallName = "Zal 1", StartTime = DateTime.Now.Date.AddDays(1).AddHours(18), TicketPrice = 12.50m, TotalSeats = 30 });
            _sessionService.Add(new SessionDto { MovieId = movies[1].Id, HallName = "Zal 2", StartTime = DateTime.Now.Date.AddDays(1).AddHours(20), TicketPrice = 14.00m, TotalSeats = 24 });
            _sessionService.Add(new SessionDto { MovieId = movies[2].Id, HallName = "Zal 1", StartTime = DateTime.Now.Date.AddDays(2).AddHours(14), TicketPrice = 8.00m, TotalSeats = 30 });
        }
    }

    private void BuildUI()
    {
        Text = "CinemaApp — Kinoteatr İdarəetmə Sistemi";
        Width = 1040;
        Height = 700;
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = _bgDark;
        ForeColor = _textLight;
        Font = new Font("Segoe UI", 9.5f);

        // Yuxarı Header paneli
        var header = new Panel
        {
            Dock = DockStyle.Top,
            Height = 62,
            BackColor = _panelDark,
            Padding = new Padding(20, 0, 20, 0)
        };
        var lblTitle = new Label
        {
            Text = "🎬  CINEMA APP — KİNOTEATR KASSASI",
            Dock = DockStyle.Left,
            Width = 500,
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Segoe UI", 14, FontStyle.Bold),
            ForeColor = _accentCyan
        };
        var lblBadge = new Label
        {
            Text = "●  JSON Yaddaş Aktivdir",
            Dock = DockStyle.Right,
            Width = 220,
            TextAlign = ContentAlignment.MiddleRight,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            ForeColor = _seatFree
        };
        header.Controls.Add(lblTitle);
        header.Controls.Add(lblBadge);

        // TabControl
        var tabs = new TabControl
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            Padding = new Point(16, 8)
        };

        // 1. Filmlər
        var tabMovies = CreateStyledTab("🎞  Filmlər");
        _dgvMovies = CreateStyledGrid();
        tabMovies.Controls.Add(_dgvMovies);
        tabs.TabPages.Add(tabMovies);

        // 2. Seanslar
        var tabSessions = CreateStyledTab("🕒  Seanslar");
        _dgvSessions = CreateStyledGrid();
        tabSessions.Controls.Add(_dgvSessions);
        tabs.TabPages.Add(tabSessions);

        // 3. Bilet Kassası
        var tabTickets = CreateStyledTab("🎟  Bilet Kassası");
        BuildTicketTab(tabTickets);
        tabs.TabPages.Add(tabTickets);

        // 4. Satılmış Biletlər
        var tabSold = CreateStyledTab("🧾  Satılmış Biletlər");
        _dgvTickets = CreateStyledGrid();
        tabSold.Controls.Add(_dgvTickets);
        tabs.TabPages.Add(tabSold);

        // 5. Hesabatlar
        var tabReports = CreateStyledTab("📊  Hesabatlar");
        BuildReportsTab(tabReports);
        tabs.TabPages.Add(tabReports);

        Controls.Add(tabs);
        Controls.Add(header);
    }

    private TabPage CreateStyledTab(string title) => new(title)
    {
        BackColor = _bgDark,
        ForeColor = _textLight,
        Padding = new Padding(12)
    };

    private DataGridView CreateStyledGrid()
    {
        var dgv = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            BackgroundColor = _panelDark,
            BorderStyle = BorderStyle.None,
            GridColor = Color.FromArgb(45, 45, 68),
            EnableHeadersVisualStyles = false,
            RowHeadersVisible = false,
            RowTemplate = { Height = 34 }
        };

        dgv.ColumnHeadersDefaultCellStyle.BackColor = _accentPurple;
        dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        dgv.ColumnHeadersHeight = 38;

        dgv.DefaultCellStyle.BackColor = _panelDark;
        dgv.DefaultCellStyle.ForeColor = _textLight;
        dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(65, 65, 110);
        dgv.DefaultCellStyle.SelectionForeColor = Color.White;
        dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f);

        dgv.AlternatingRowsDefaultCellStyle.BackColor = _cardDark;
        return dgv;
    }

    private void BuildTicketTab(TabPage tab)
    {
        var topPanel = new Panel { Dock = DockStyle.Top, Height = 58, BackColor = _panelDark, Padding = new Padding(15, 12, 15, 10) };

        var lblSession = new Label { Text = "Seans seçin:", Left = 15, Top = 18, AutoSize = true, ForeColor = _textLight, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
        _cmbSessionsForTicket = new ComboBox
        {
            Left = 115,
            Top = 14,
            Width = 360,
            DropDownStyle = ComboBoxStyle.DropDownList,
            BackColor = _cardDark,
            ForeColor = _textLight,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10)
        };
        _cmbSessionsForTicket.SelectedIndexChanged += (s, e) => RenderSeats();

        // Rəng izahı (Legend)
        var lblLegend = new Label
        {
            Text = "■ Boş    ■ Dolu    ■ Seçilmiş",
            Dock = DockStyle.Right,
            Width = 260,
            TextAlign = ContentAlignment.MiddleRight,
            ForeColor = _textMuted,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
        };

        topPanel.Controls.AddRange(new Control[] { lblSession, _cmbSessionsForTicket, lblLegend });

        var lblScreen = new Label
        {
            Text = "▲   E K R A N   ▲",
            Dock = DockStyle.Top,
            Height = 36,
            TextAlign = ContentAlignment.MiddleCenter,
            BackColor = Color.FromArgb(45, 50, 75),
            ForeColor = _accentCyan,
            Font = new Font("Segoe UI", 11, FontStyle.Bold)
        };

        _seatPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = _bgDark,
            Padding = new Padding(50, 24, 50, 20),
            AutoScroll = true
        };

        var bottomPanel = new Panel { Dock = DockStyle.Bottom, Height = 76, BackColor = _panelDark, Padding = new Padding(15) };

        _lblSelectedSeat = new Label
        {
            Text = "Seçilmiş yer: yoxdur",
            Left = 18,
            Top = 26,
            Width = 175,
            ForeColor = _accentCyan,
            Font = new Font("Segoe UI", 10, FontStyle.Bold)
        };

        var lblName = new Label { Text = "Müştəri:", Left = 205, Top = 27, AutoSize = true, ForeColor = _textLight };
        _txtCustomerName = new TextBox
        {
            Left = 270,
            Top = 23,
            Width = 200,
            BackColor = _cardDark,
            ForeColor = _textLight,
            BorderStyle = BorderStyle.FixedSingle,
            Font = new Font("Segoe UI", 10)
        };

        var lblAge = new Label { Text = "Yaş:", Left = 490, Top = 27, AutoSize = true, ForeColor = _textLight };
        _numCustomerAge = new NumericUpDown
        {
            Left = 530,
            Top = 23,
            Width = 70,
            Minimum = 1,
            Maximum = 120,
            Value = 18,
            BackColor = _cardDark,
            ForeColor = _textLight,
            Font = new Font("Segoe UI", 10)
        };

        var btnSell = new Button
        {
            Text = "✓  BİLET SAT",
            Left = 630,
            Top = 17,
            Width = 165,
            Height = 40,
            BackColor = _accentPurple,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnSell.FlatAppearance.BorderSize = 0;
        btnSell.Click += BtnSell_Click;

        bottomPanel.Controls.AddRange(new Control[] { _lblSelectedSeat, lblName, _txtCustomerName, lblAge, _numCustomerAge, btnSell });

        tab.Controls.Add(_seatPanel);
        tab.Controls.Add(lblScreen);
        tab.Controls.Add(topPanel);
        tab.Controls.Add(bottomPanel);
    }

    private void BuildReportsTab(TabPage tab)
    {
        var cardsPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(30, 40, 30, 30),
            BackColor = _bgDark
        };

        cardsPanel.Controls.Add(CreateStatCard("ÜMUMİ FİLM SAYI", _lblTotalMoviesVal, Color.FromArgb(52, 152, 219)));
        cardsPanel.Controls.Add(CreateStatCard("ÜMUMİ SEANS SAYI", _lblTotalSessionsVal, _accentPurple));
        cardsPanel.Controls.Add(CreateStatCard("SATILMIŞ BİLETLƏR", _lblTotalTicketsVal, Color.FromArgb(241, 196, 15)));
        cardsPanel.Controls.Add(CreateStatCard("ÜMUMİ KASSA GƏLİRİ", _lblTotalRevenueVal, _seatFree));

        tab.Controls.Add(cardsPanel);
    }

    private Panel CreateStatCard(string title, Label valueLabel, Color accentColor)
    {
        var card = new Panel
        {
            Width = 215,
            Height = 140,
            BackColor = _cardDark,
            Margin = new Padding(14),
            Padding = new Padding(15)
        };

        var topBar = new Panel { Dock = DockStyle.Top, Height = 5, BackColor = accentColor };

        var lblTitle = new Label
        {
            Text = title,
            Dock = DockStyle.Top,
            Height = 40,
            TextAlign = ContentAlignment.BottomLeft,
            ForeColor = _textMuted,
            Font = new Font("Segoe UI", 9, FontStyle.Bold)
        };

        valueLabel.Text = "0";
        valueLabel.Dock = DockStyle.Fill;
        valueLabel.TextAlign = ContentAlignment.MiddleLeft;
        valueLabel.ForeColor = _textLight;
        valueLabel.Font = new Font("Segoe UI", 22, FontStyle.Bold);

        card.Controls.Add(valueLabel);
        card.Controls.Add(lblTitle);
        card.Controls.Add(topBar);
        return card;
    }

    private void RefreshAllData()
    {
        _dgvMovies.DataSource = _movieService.GetAll();
        var sessions = _sessionService.GetAll();
        _dgvSessions.DataSource = sessions;
        _dgvTickets.DataSource = _ticketService.GetAll();

        _cmbSessionsForTicket.DataSource = null;
        _cmbSessionsForTicket.DataSource = sessions;
        _cmbSessionsForTicket.DisplayMember = "MovieTitle";
        _cmbSessionsForTicket.ValueMember = "Id";

        var summary = _reportService.GetSummary();
        _lblTotalMoviesVal.Text = summary.TotalMovies.ToString();
        _lblTotalSessionsVal.Text = summary.TotalSessions.ToString();
        _lblTotalTicketsVal.Text = summary.TotalTicketsSold.ToString();
        _lblTotalRevenueVal.Text = $"{summary.TotalRevenue:F2} ₼";

        RenderSeats();
    }

    private void RenderSeats()
    {
        _seatPanel.Controls.Clear();
        _selectedSeatNumber = 0;
        _lblSelectedSeat.Text = "Seçilmiş yer: yoxdur";

        if (_cmbSessionsForTicket.SelectedItem is not SessionDto session)
            return;

        var takenSeats = _ticketService.GetTakenSeats(session.Id);

        for (int i = 1; i <= session.TotalSeats; i++)
        {
            int seatNo = i;
            bool isTaken = takenSeats.Contains(seatNo);

            var btn = new Button
            {
                Text = isTaken ? "XX" : seatNo.ToString("D2"),
                Width = 68,
                Height = 56,
                Margin = new Padding(9),
                BackColor = isTaken ? _seatTaken : _seatFree,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Enabled = !isTaken,
                Cursor = isTaken ? Cursors.No : Cursors.Hand,
                Font = new Font("Segoe UI", 11, FontStyle.Bold)
            };
            btn.FlatAppearance.BorderSize = 0;

            if (!isTaken)
            {
                btn.Click += (s, e) =>
                {
                    foreach (Control c in _seatPanel.Controls)
                    {
                        if (c is Button b && b.Enabled)
                            b.BackColor = _seatFree;
                    }

                    btn.BackColor = _seatSelected;
                    _selectedSeatNumber = seatNo;
                    _lblSelectedSeat.Text = $"Seçilmiş yer: #{seatNo}";
                };
            }

            _seatPanel.Controls.Add(btn);
        }
    }

    private void BtnSell_Click(object? sender, EventArgs e)
    {
        try
        {
            if (_cmbSessionsForTicket.SelectedItem is not SessionDto session)
                throw new ArgumentException("Zəhmət olmasa seans seçin.");

            if (_selectedSeatNumber == 0)
                throw new ArgumentException("Zəhmət olmasa xəritədən boş (yaşıl) yer seçin.");

            var ticket = _ticketService.SellTicket(
                session.Id,
                _txtCustomerName.Text,
                (int)_numCustomerAge.Value,
                _selectedSeatNumber);

            MessageBox.Show(
                $"Bilet uğurla satıldı!\nFilm: {ticket.MovieTitle}\nYer: #{ticket.SeatNumber}\nMəbləğ: {ticket.PricePaid:F2} AZN",
                "Uğurlu satış",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            _txtCustomerName.Clear();
            RefreshAllData();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}