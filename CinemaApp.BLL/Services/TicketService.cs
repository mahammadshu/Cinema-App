using CinemaApp.BLL.DTOs;
using CinemaApp.DAL.Models;
using CinemaApp.DAL.Repositories;

namespace CinemaApp.BLL.Services;

public class TicketService
{
    private readonly ITicketRepository _ticketRepository;
    private readonly ISessionRepository _sessionRepository;
    private readonly IMovieRepository _movieRepository;

    public TicketService(
        ITicketRepository ticketRepository,
        ISessionRepository sessionRepository,
        IMovieRepository movieRepository)
    {
        _ticketRepository = ticketRepository;
        _sessionRepository = sessionRepository;
        _movieRepository = movieRepository;
    }

    public List<TicketDto> GetAll()
    {
        var sessions = _sessionRepository.GetAll().ToDictionary(s => s.Id);
        var movies = _movieRepository.GetAll().ToDictionary(m => m.Id);

        return _ticketRepository.GetAll()
            .Select(t =>
            {
                sessions.TryGetValue(t.SessionId, out var session);
                Movie? movie = null;
                if (session != null)
                    movies.TryGetValue(session.MovieId, out movie);

                return new TicketDto
                {
                    Id = t.Id,
                    SessionId = t.SessionId,
                    MovieTitle = movie?.Title ?? "Naməlum film",
                    HallName = session?.HallName ?? "-",
                    SessionStartTime = session?.StartTime ?? DateTime.MinValue,
                    CustomerName = t.CustomerName,
                    CustomerAge = t.CustomerAge,
                    SeatNumber = t.SeatNumber,
                    PricePaid = t.PricePaid,
                    PurchasedAt = t.PurchasedAt
                };
            })
            .OrderByDescending(t => t.PurchasedAt)
            .ToList();
    }

    public List<int> GetTakenSeats(int sessionId)
    {
        return _ticketRepository.GetAll()
            .Where(t => t.SessionId == sessionId)
            .Select(t => t.SeatNumber)
            .OrderBy(s => s)
            .ToList();
    }

    public TicketDto SellTicket(int sessionId, string customerName, int customerAge, int seatNumber)
    {
        var session = _sessionRepository.GetById(sessionId);
        if (session == null)
            throw new ArgumentException($"{sessionId} nömrəli seans tapılmadı.");

        if (session.StartTime <= DateTime.Now)
            throw new ArgumentException("Başlamış və ya bitmiş seansa bilet satıla bilməz.");

        var movie = _movieRepository.GetById(session.MovieId);
        if (movie == null)
            throw new ArgumentException("Seansa bağlı film tapılmadı.");

        if (string.IsNullOrWhiteSpace(customerName))
            throw new ArgumentException("Müştərinin adı boş ola bilməz.");

        if (customerAge < movie.AgeLimit)
            throw new ArgumentException($"Yaş məhdudiyyəti: '{movie.Title}' filmi {movie.AgeLimit}+ yaş üçündür.");

        if (seatNumber < 1 || seatNumber > session.TotalSeats)
            throw new ArgumentException($"Yer nömrəsi 1 ilə {session.TotalSeats} arasında olmalıdır.");

        bool seatTaken = _ticketRepository.GetAll()
            .Any(t => t.SessionId == sessionId && t.SeatNumber == seatNumber);

        if (seatTaken)
            throw new ArgumentException($"{seatNumber} nömrəli yer artıq satılıb.");

        var ticket = new Ticket
        {
            SessionId = sessionId,
            CustomerName = customerName.Trim(),
            CustomerAge = customerAge,
            SeatNumber = seatNumber,
            PricePaid = session.TicketPrice,
            PurchasedAt = DateTime.Now
        };

        _ticketRepository.Add(ticket);

        return new TicketDto
        {
            Id = ticket.Id,
            SessionId = session.Id,
            MovieTitle = movie.Title,
            HallName = session.HallName,
            SessionStartTime = session.StartTime,
            CustomerName = ticket.CustomerName,
            CustomerAge = ticket.CustomerAge,
            SeatNumber = ticket.SeatNumber,
            PricePaid = ticket.PricePaid,
            PurchasedAt = ticket.PurchasedAt
        };
    }

    public void CancelTicket(int ticketId)
    {
        var ticket = _ticketRepository.GetById(ticketId);
        if (ticket == null)
            throw new ArgumentException($"{ticketId} nömrəli bilet tapılmadı.");

        var session = _sessionRepository.GetById(ticket.SessionId);
        if (session != null && session.StartTime <= DateTime.Now)
            throw new ArgumentException("Başlamış seansın bileti qaytarıla bilməz.");

        _ticketRepository.Delete(ticketId);
    }
}