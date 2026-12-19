using CinemaApp.BLL.DTOs;
using CinemaApp.DAL.Models;
using CinemaApp.DAL.Repositories;

namespace CinemaApp.BLL.Services;

public class MovieService
{
    private readonly IMovieRepository _movieRepository;
    private readonly ISessionRepository _sessionRepository;
    private static readonly int[] AllowedAgeLimits = { 0, 6, 12, 16, 18 };

    public MovieService(IMovieRepository movieRepository, ISessionRepository sessionRepository)
    {
        _movieRepository = movieRepository;
        _sessionRepository = sessionRepository;
    }

    public List<MovieDto> GetAll() => _movieRepository.GetAll().Select(MapToDto).ToList();

    public MovieDto? GetById(int id)
    {
        var movie = _movieRepository.GetById(id);
        return movie == null ? null : MapToDto(movie);
    }

    public List<MovieDto> SearchByTitle(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
            return GetAll();

        return _movieRepository.GetAll()
            .Where(m => m.Title.Contains(query.Trim(), StringComparison.OrdinalIgnoreCase))
            .Select(MapToDto)
            .ToList();
    }

    public void Add(MovieDto dto)
    {
        ValidateMovie(dto, isUpdate: false);

        _movieRepository.Add(new Movie
        {
            Title = dto.Title.Trim(),
            Genre = dto.Genre.Trim(),
            DurationMinutes = dto.DurationMinutes,
            AgeLimit = dto.AgeLimit
        });
    }

    public void Update(MovieDto dto)
    {
        var existing = _movieRepository.GetById(dto.Id);
        if (existing == null)
            throw new ArgumentException($"{dto.Id} nömrəli film tapılmadı.");

        ValidateMovie(dto, isUpdate: true);

        existing.Title = dto.Title.Trim();
        existing.Genre = dto.Genre.Trim();
        existing.DurationMinutes = dto.DurationMinutes;
        existing.AgeLimit = dto.AgeLimit;

        _movieRepository.Update(existing);
    }

    public void Delete(int id)
    {
        var existing = _movieRepository.GetById(id);
        if (existing == null)
            throw new ArgumentException($"{id} nömrəli film tapılmadı.");

        bool hasSessions = _sessionRepository.GetAll().Any(s => s.MovieId == id);
        if (hasSessions)
            throw new ArgumentException("Bu filmə bağlı seanslar olduğu üçün silinə bilməz.");

        _movieRepository.Delete(id);
    }

    private void ValidateMovie(MovieDto dto, bool isUpdate)
    {
        if (string.IsNullOrWhiteSpace(dto.Title))
            throw new ArgumentException("Filmin adı boş ola bilməz.");

        string cleanTitle = dto.Title.Trim();
        bool duplicateExists = _movieRepository.GetAll().Any(m =>
            m.Title.Equals(cleanTitle, StringComparison.OrdinalIgnoreCase) &&
            (!isUpdate || m.Id != dto.Id));

        if (duplicateExists)
            throw new ArgumentException($"'{cleanTitle}' adlı film artıq var.");

        if (dto.DurationMinutes < 30 || dto.DurationMinutes > 300)
            throw new ArgumentException("Müddət 30 ilə 300 dəqiqə arasında olmalıdır.");

        if (!AllowedAgeLimits.Contains(dto.AgeLimit))
            throw new ArgumentException("Yaş həddi 0, 6, 12, 16 və ya 18 olmalıdır.");
    }

    private static MovieDto MapToDto(Movie m) => new()
    {
        Id = m.Id,
        Title = m.Title,
        Genre = m.Genre,
        DurationMinutes = m.DurationMinutes,
        AgeLimit = m.AgeLimit
    };
}