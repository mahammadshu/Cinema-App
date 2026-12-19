using CinemaApp.DAL.Repositories;

namespace CinemaApp.BLL.Services;

public class ReportService
{
    private readonly IMovieRepository _movieRepository;
    private readonly ISessionRepository _sessionRepository;
    private readonly ITicketRepository _ticketRepository;

    public ReportService(
        IMovieRepository movieRepository,
        ISessionRepository sessionRepository,
        ITicketRepository ticketRepository)
    {
        _movieRepository = movieRepository;
        _sessionRepository = sessionRepository;
        _ticketRepository = ticketRepository;
    }

    public (int TotalMovies, int TotalSessions, int TotalTicketsSold, decimal TotalRevenue) GetSummary()
    {
        var tickets = _ticketRepository.GetAll();
        return (
            _movieRepository.GetAll().Count,
            _sessionRepository.GetAll().Count,
            tickets.Count,
            tickets.Sum(t => t.PricePaid)
        );
    }

    public List<(string MovieTitle, int TicketsSold, decimal Revenue)> GetRevenueByMovie()
    {
        var movies = _movieRepository.GetAll();
        var sessions = _sessionRepository.GetAll();
        var tickets = _ticketRepository.GetAll();

        return movies.Select(m =>
        {
            var movieSessionIds = sessions.Where(s => s.MovieId == m.Id).Select(s => s.Id).ToHashSet();
            var movieTickets = tickets.Where(t => movieSessionIds.Contains(t.SessionId)).ToList();
            return (m.Title, movieTickets.Count, movieTickets.Sum(t => t.PricePaid));
        })
        .OrderByDescending(x => x.Item3)
        .ToList();
    }
}