using CinemaApp.BLL.DTOs;
using CinemaApp.DAL.Models;
using CinemaApp.DAL.Repositories;

namespace CinemaApp.BLL.Services;

public class SessionService
{
    private readonly ISessionRepository _sessionRepository;
    private readonly IMovieRepository _movieRepository;

    public SessionService(ISessionRepository sessionRepository, IMovieRepository movieRepository)
    {
        _sessionRepository = sessionRepository;
        _movieRepository = movieRepository;
    }

    public List<SessionDto> GetAll()
    {
        var movies = _movieRepository.GetAll().ToDictionary(m => m.Id);

        return _sessionRepository.GetAll()
            .Select(s =>
            {
                movies.TryGetValue(s.MovieId, out var movie);
                int duration = movie?.DurationMinutes ?? 0;
                return new SessionDto
                {
                    Id = s.Id,
                    MovieId = s.MovieId,
                    MovieTitle = movie?.Title ?? "Naməlum film",
                    HallName = s.HallName,
                    StartTime = s.StartTime,
                    EndTime = s.StartTime.AddMinutes(duration),
                    TicketPrice = s.TicketPrice,
                    TotalSeats = s.TotalSeats
                };
            })
            .OrderBy(s => s.StartTime)
            .ToList();
    }

    public void Add(SessionDto dto)
    {
        var movie = _movieRepository.GetById(dto.MovieId);
        if (movie == null)
            throw new ArgumentException($"{dto.MovieId} nömrəli film tapılmadı.");

        if (string.IsNullOrWhiteSpace(dto.HallName))
            throw new ArgumentException("Zal adı boş ola bilməz.");

        if (dto.StartTime <= DateTime.Now)
            throw new ArgumentException("Seansın başlama vaxtı gələcəkdə olmalıdır.");

        if (dto.TicketPrice <= 0)
            throw new ArgumentException("Bilet qiyməti 0-dan böyük olmalıdır.");

        if (dto.TotalSeats <= 0)
            throw new ArgumentException("Yer sayı 0-dan böyük olmalıdır.");

        // Toqquşma yoxlaması: [StartTime, EndTime] intervallarının kəsişməsi
        DateTime newStart = dto.StartTime;
        DateTime newEnd = newStart.AddMinutes(movie.DurationMinutes);
        string cleanHall = dto.HallName.Trim();

        foreach (var existing in _sessionRepository.GetAll())
        {
            if (!existing.HallName.Equals(cleanHall, StringComparison.OrdinalIgnoreCase))
                continue;

            var existingMovie = _movieRepository.GetById(existing.MovieId);
            int existingDuration = existingMovie?.DurationMinutes ?? 0;
            DateTime existingStart = existing.StartTime;
            DateTime existingEnd = existingStart.AddMinutes(existingDuration);

            bool overlaps = newStart < existingEnd && newEnd > existingStart;
            if (overlaps)
                throw new ArgumentException(
                    $"'{cleanHall}' zalında {existingStart:dd.MM.yyyy HH:mm} - {existingEnd:HH:mm} aralığında başqa seans var.");
        }

        _sessionRepository.Add(new Session
        {
            MovieId = dto.MovieId,
            HallName = cleanHall,
            StartTime = newStart,
            TicketPrice = dto.TicketPrice,
            TotalSeats = dto.TotalSeats
        });
    }

    public void Delete(int id)
    {
        var existing = _sessionRepository.GetById(id);
        if (existing == null)
            throw new ArgumentException($"{id} nömrəli seans tapılmadı.");

        _sessionRepository.Delete(id);
    }
}