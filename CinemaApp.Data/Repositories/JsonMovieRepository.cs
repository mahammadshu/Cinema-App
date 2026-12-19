using System.Text.Json;
using CinemaApp.DAL.Models;

namespace CinemaApp.DAL.Repositories;

public class JsonMovieRepository : IMovieRepository
{
    private readonly string _filePath;
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    public JsonMovieRepository(string? filePath = null)
    {
        _filePath = filePath ?? Path.Combine(AppContext.BaseDirectory, "Data", "movies.json");
    }

    private List<Movie> ReadAll()
    {
        if (!File.Exists(_filePath))
            return new List<Movie>();

        string json = File.ReadAllText(_filePath);
        if (string.IsNullOrWhiteSpace(json))
            return new List<Movie>();

        return JsonSerializer.Deserialize<List<Movie>>(json, JsonOptions) ?? new List<Movie>();
    }

    private void SaveAll(List<Movie> movies)
    {
        string? directory = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        string json = JsonSerializer.Serialize(movies, JsonOptions);
        File.WriteAllText(_filePath, json);
    }

    public List<Movie> GetAll() => ReadAll();

    public Movie? GetById(int id) => ReadAll().FirstOrDefault(m => m.Id == id);

    public void Add(Movie movie)
    {
        var movies = ReadAll();
        movie.Id = movies.Count == 0 ? 1 : movies.Max(m => m.Id) + 1;
        movies.Add(movie);
        SaveAll(movies);
    }

    public void Update(Movie movie)
    {
        var movies = ReadAll();
        int index = movies.FindIndex(m => m.Id == movie.Id);
        if (index != -1)
        {
            movies[index] = movie;
            SaveAll(movies);
        }
    }

    public void Delete(int id)
    {
        var movies = ReadAll();
        var movie = movies.FirstOrDefault(m => m.Id == id);
        if (movie != null)
        {
            movies.Remove(movie);
            SaveAll(movies);
        }
    }
}