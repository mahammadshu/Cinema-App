using System.Globalization;
using System.Text;
using CinemaApp.BLL.DTOs;
using CinemaApp.BLL.Services;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

AppStorageType storageType = AppStorageType.File;
MovieService movieService = ServiceFactory.CreateMovieService(storageType);
SessionService sessionService = ServiceFactory.CreateSessionService(storageType);
TicketService ticketService = ServiceFactory.CreateTicketService(storageType);
ReportService reportService = ServiceFactory.CreateReportService(storageType);

SeedInitialData(movieService, sessionService);

while (true)
{
    Console.WriteLine("\n=========== KİNOTEATR KASSASI ===========");
    Console.WriteLine("1. Filmlər");
    Console.WriteLine("2. Seanslar");
    Console.WriteLine("3. Bilet kassası");
    Console.WriteLine("4. Hesabatlar");
    Console.WriteLine("0. Çıxış");
    Console.Write("Seçim: ");

    string? choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            ShowMoviesMenu(movieService);
            break;
        case "2":
            ShowSessionsMenu(sessionService, movieService);
            break;
        case "3":
            ShowTicketsMenu(ticketService, sessionService);
            break;
        case "4":
            ShowReports(reportService);
            break;
        case "0":
            return;
        default:
            PrintError("Yanlış seçim!");
            break;
    }
}

static void ShowMoviesMenu(MovieService movieService)
{
    while (true)
    {
        Console.WriteLine("\n----- FİLMLƏR -----");
        Console.WriteLine("1. Siyahı      2. Əlavə et     3. Yenilə");
        Console.WriteLine("4. Sil         5. Axtar        0. Geri");
        Console.Write("Seçim: ");

        string? choice = Console.ReadLine();

        try
        {
            switch (choice)
            {
                case "1":
                    PrintMovies(movieService.GetAll());
                    break;
                case "2":
                    Console.Write("Filmin adı: ");
                    string title = Console.ReadLine() ?? "";
                    Console.Write("Janr: ");
                    string genre = Console.ReadLine() ?? "";
                    int duration = ReadInt("Müddət (dəqiqə): ");
                    int ageLimit = ReadInt("Yaş həddi (0, 6, 12, 16, 18): ");

                    movieService.Add(new MovieDto
                    {
                        Title = title,
                        Genre = genre,
                        DurationMinutes = duration,
                        AgeLimit = ageLimit
                    });
                    PrintSuccess("Film uğurla əlavə olundu!");
                    break;
                case "3":
                    PrintMovies(movieService.GetAll());
                    int updateId = ReadInt("Yenilənəcək filmin Id-si: ");
                    Console.Write("Yeni ad: ");
                    string newTitle = Console.ReadLine() ?? "";
                    Console.Write("Yeni janr: ");
                    string newGenre = Console.ReadLine() ?? "";
                    int newDuration = ReadInt("Yeni müddət (dəqiqə): ");
                    int newAgeLimit = ReadInt("Yeni yaş həddi (0, 6, 12, 16, 18): ");

                    movieService.Update(new MovieDto
                    {
                        Id = updateId,
                        Title = newTitle,
                        Genre = newGenre,
                        DurationMinutes = newDuration,
                        AgeLimit = newAgeLimit
                    });
                    PrintSuccess("Film yeniləndi!");
                    break;
                case "4":
                    PrintMovies(movieService.GetAll());
                    int deleteId = ReadInt("Silinəcək filmin Id-si: ");
                    movieService.Delete(deleteId);
                    PrintSuccess("Film silindi!");
                    break;
                case "5":
                    Console.Write("Axtarış sözü: ");
                    string query = Console.ReadLine() ?? "";
                    PrintMovies(movieService.SearchByTitle(query));
                    break;
                case "0":
                    return;
                default:
                    PrintError("Yanlış seçim!");
                    break;
            }
        }
        catch (Exception ex)
        {
            PrintError(ex.Message);
        }
    }
}

static void ShowSessionsMenu(SessionService sessionService, MovieService movieService)
{
    while (true)
    {
        Console.WriteLine("\n----- SEANSLAR -----");
        Console.WriteLine("1. Siyahı      2. Əlavə et     3. Sil      0. Geri");
        Console.Write("Seçim: ");

        string? choice = Console.ReadLine();

        try
        {
            switch (choice)
            {
                case "1":
                    PrintSessions(sessionService.GetAll());
                    break;
                case "2":
                    PrintMovies(movieService.GetAll());
                    int movieId = ReadInt("Filmin Id-si: ");
                    Console.Write("Zal adı (məs: Zal 1): ");
                    string hallName = Console.ReadLine() ?? "";
                    DateTime startTime = ReadDateTime("Başlama vaxtı (gg.aa.iiii ss:dd, məs: 20.12.2026 19:30): ");
                    decimal price = ReadDecimal("Bilet qiyməti (AZN): ");
                    int seats = ReadInt("Yer sayı: ");

                    sessionService.Add(new SessionDto
                    {
                        MovieId = movieId,
                        HallName = hallName,
                        StartTime = startTime,
                        TicketPrice = price,
                        TotalSeats = seats
                    });
                    PrintSuccess("Seans uğurla yaradıldı!");
                    break;
                case "3":
                    PrintSessions(sessionService.GetAll());
                    int deleteId = ReadInt("Silinəcək seansın Id-si: ");
                    sessionService.Delete(deleteId);
                    PrintSuccess("Seans silindi!");
                    break;
                case "0":
                    return;
                default:
                    PrintError("Yanlış seçim!");
                    break;
            }
        }
        catch (Exception ex)
        {
            PrintError(ex.Message);
        }
    }
}

static void ShowTicketsMenu(TicketService ticketService, SessionService sessionService)
{
    while (true)
    {
        Console.WriteLine("\n----- BİLET KASSASI -----");
        Console.WriteLine("1. Bilet sat     2. Satılmış biletlər     3. Bilet ləğvi     0. Geri");
        Console.Write("Seçim: ");

        string? choice = Console.ReadLine();

        try
        {
            switch (choice)
            {
                case "1":
                    var sessions = sessionService.GetAll();
                    PrintSessions(sessions);
                    int sessionId = ReadInt("Seansın Id-si: ");

                    var selectedSession = sessions.FirstOrDefault(s => s.Id == sessionId);
                    if (selectedSession == null)
                        throw new ArgumentException($"{sessionId} nömrəli seans tapılmadı.");

                    var taken = ticketService.GetTakenSeats(sessionId);
                    PrintSeatMap(selectedSession.TotalSeats, taken);

                    Console.Write("Müştərinin adı: ");
                    string customerName = Console.ReadLine() ?? "";
                    int customerAge = ReadInt("Müştərinin yaşı: ");
                    int seatNumber = ReadInt("Yer nömrəsi: ");

                    var sold = ticketService.SellTicket(sessionId, customerName, customerAge, seatNumber);
                    PrintSuccess($"Bilet satıldı! Bilet #{sold.Id} | {sold.MovieTitle} | {sold.HallName} | Yer: {sold.SeatNumber} | Məbləğ: {sold.PricePaid:F2} AZN");
                    break;

                case "2":
                    PrintTickets(ticketService.GetAll());
                    break;

                case "3":
                    PrintTickets(ticketService.GetAll());
                    int ticketId = ReadInt("Ləğv ediləcək biletin Id-si: ");
                    ticketService.CancelTicket(ticketId);
                    PrintSuccess("Bilet ləğv edildi və məbləğ geri qaytarıldı!");
                    break;

                case "0":
                    return;

                default:
                    PrintError("Yanlış seçim!");
                    break;
            }
        }
        catch (Exception ex)
        {
            PrintError(ex.Message);
        }
    }
}

static void ShowReports(ReportService reportService)
{
    var summary = reportService.GetSummary();
    Console.WriteLine("\n=========== HESABATLAR ===========");
    Console.WriteLine($"Ümumi film sayı:       {summary.TotalMovies}");
    Console.WriteLine($"Ümumi seans sayı:      {summary.TotalSessions}");
    Console.WriteLine($"Satılmış bilet sayı:   {summary.TotalTicketsSold}");
    Console.WriteLine($"Ümumi kassa gəliri:    {summary.TotalRevenue:F2} AZN");

    Console.WriteLine("\nFilm                 Satılan bilet   Gəlir (AZN)");
    Console.WriteLine("--------------------------------------------------");
    foreach (var row in reportService.GetRevenueByMovie())
    {
        Console.WriteLine($"{row.MovieTitle,-20} {row.TicketsSold,13}   {row.Revenue,11:F2}");
    }
}

static void PrintSeatMap(int totalSeats, List<int> takenSeats)
{
    Console.Clear();
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine();
    Console.WriteLine("          ╔══════════════════════════════════╗");
    Console.WriteLine("          ║              EKRAN               ║");
    Console.WriteLine("          ╚══════════════════════════════════╝");
    Console.ResetColor();
    Console.WriteLine();

    int seatsPerRow = 6;
    int aisleAfter = 3;
    int rowCount = (int)Math.Ceiling((double)totalSeats / seatsPerRow);

    int seatNumber = 1;
    for (int r = 0; r < rowCount; r++)
    {
        char rowLetter = (char)('A' + r);
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.Write($"    {rowLetter}    ");
        Console.ResetColor();

        for (int c = 1; c <= seatsPerRow && seatNumber <= totalSeats; c++)
        {
            if (takenSeats.Contains(seatNumber))
            {
                Console.BackgroundColor = ConsoleColor.DarkRed;
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write("[XX]");
            }
            else
            {
                Console.BackgroundColor = ConsoleColor.DarkGreen;
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write($"[{seatNumber:D2}]");
            }

            Console.ResetColor();
            Console.Write(" ");

            if (c == aisleAfter)
                Console.Write("   ");

            seatNumber++;
        }

        Console.WriteLine("\n");
    }

    int freeCount = totalSeats - takenSeats.Count;
    Console.ForegroundColor = ConsoleColor.DarkGray;
    Console.WriteLine("  ──────────────────────────────────────────────");
    Console.ResetColor();

    Console.BackgroundColor = ConsoleColor.DarkGreen;
    Console.ForegroundColor = ConsoleColor.White;
    Console.Write(" 01 ");
    Console.ResetColor();
    Console.Write($" Boş yer ({freeCount})    ");

    Console.BackgroundColor = ConsoleColor.DarkRed;
    Console.ForegroundColor = ConsoleColor.White;
    Console.Write(" XX ");
    Console.ResetColor();
    Console.WriteLine($" Dolu / Satılıb ({takenSeats.Count})\n");
}

static void SeedInitialData(MovieService movieService, SessionService sessionService)
{
    if (movieService.GetAll().Count > 0)
        return;

    movieService.Add(new MovieDto { Title = "Inception", Genre = "Sci-Fi", DurationMinutes = 148, AgeLimit = 16 });
    movieService.Add(new MovieDto { Title = "Interstellar", Genre = "Sci-Fi", DurationMinutes = 169, AgeLimit = 12 });
    movieService.Add(new MovieDto { Title = "Toy Story", Genre = "Animasiya", DurationMinutes = 81, AgeLimit = 0 });

    var movies = movieService.GetAll();
    if (sessionService.GetAll().Count == 0 && movies.Count >= 3)
    {
        sessionService.Add(new SessionDto
        {
            MovieId = movies[0].Id,
            HallName = "Zal 1",
            StartTime = DateTime.Now.Date.AddDays(1).AddHours(18),
            TicketPrice = 12.50m,
            TotalSeats = 30
        });
        sessionService.Add(new SessionDto
        {
            MovieId = movies[1].Id,
            HallName = "Zal 2",
            StartTime = DateTime.Now.Date.AddDays(1).AddHours(20),
            TicketPrice = 14.00m,
            TotalSeats = 24
        });
        sessionService.Add(new SessionDto
        {
            MovieId = movies[2].Id,
            HallName = "Zal 1",
            StartTime = DateTime.Now.Date.AddDays(2).AddHours(14),
            TicketPrice = 8.00m,
            TotalSeats = 30
        });
    }
}

static void PrintSuccess(string message)
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine(message);
    Console.ResetColor();
}

static void PrintError(string message)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"Xəta: {message}");
    Console.ResetColor();
}

static void PrintMovies(List<MovieDto> movies)
{
    Console.WriteLine("\n Id  Ad                   Janr            Müddət   Yaş");
    Console.WriteLine(" -------------------------------------------------------");
    foreach (var m in movies)
        Console.WriteLine($" {m.Id,-3} {m.Title,-20} {m.Genre,-15} {m.DurationMinutes,3} dəq  {m.AgeLimit}+");
}

static void PrintSessions(List<SessionDto> sessions)
{
    Console.WriteLine("\n Id  Film                 Zal      Başlama            Bitmə   Qiymət   Yer");
    Console.WriteLine(" ---------------------------------------------------------------------------");
    foreach (var s in sessions)
        Console.WriteLine($" {s.Id,-3} {s.MovieTitle,-20} {s.HallName,-8} {s.StartTime:dd.MM.yyyy HH:mm}   {s.EndTime:HH:mm}   {s.TicketPrice,6:F2}   {s.TotalSeats}");
}

static void PrintTickets(List<TicketDto> tickets)
{
    Console.WriteLine("\n Id  Film                 Zal      Seans              Müştəri          Yer   Qiymət");
    Console.WriteLine(" -----------------------------------------------------------------------------------");
    foreach (var t in tickets)
        Console.WriteLine($" {t.Id,-3} {t.MovieTitle,-20} {t.HallName,-8} {t.SessionStartTime:dd.MM.yyyy HH:mm}   {t.CustomerName,-16} {t.SeatNumber,-5} {t.PricePaid,6:F2}");
}

static int ReadInt(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        if (int.TryParse(Console.ReadLine(), out int value))
            return value;

        PrintError("Tam rəqəm daxil edin.");
    }
}

static decimal ReadDecimal(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        if (decimal.TryParse(Console.ReadLine(), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal value))
            return value;

        PrintError("Düzgün məbləğ daxil edin (məs: 12.50).");
    }
}

static DateTime ReadDateTime(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        if (DateTime.TryParseExact(Console.ReadLine(), "dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dt))
            return dt;

        PrintError("Tarixi bu formatda yazın: 20.12.2026 19:30");
    }
}