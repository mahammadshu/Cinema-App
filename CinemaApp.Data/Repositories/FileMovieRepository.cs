using System.Globalization;
using CinemaApp.DAL.Models;

namespace CinemaApp.DAL.Repositories;

public class FileMovieRepository : IMovieRepository
{
    private readonly string _filePath;

    public FileMovieRepository()
    {
        string folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            "CinemaApp");
        Directory.CreateDirectory(folder);
        _filePath = Path.Combine(folder, "movies.txt");
    }

    public List<Movie> GetAll()
    {
        var list = new List<Movie>();
        if (!File.Exists(_filePath)) return list;

        foreach (var line in File.ReadAllLines(_filePath))
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            var p = line.Split('|');
            if (p.Length < 5) continue;

            list.Add(new Movie
            {
                Id = int.Parse(p[0], CultureInfo.InvariantCulture),
                Title = p[1],
                Genre = p[2],
                DurationMinutes = int.Parse(p[3], CultureInfo.InvariantCulture),
                AgeLimit = int.Parse(p[4], CultureInfo.InvariantCulture)
            });
        }
        return list;
    }

    public Movie? GetById(int id) => GetAll().FirstOrDefault(m => m.Id == id);

    public void Add(Movie movie)
    {
        var list = GetAll();
        movie.Id = list.Count == 0 ? 1 : list.Max(m => m.Id) + 1;
        list.Add(movie);
        SaveAll(list);
    }

    public void Update(Movie movie)
    {
        var list = GetAll();
        var index = list.FindIndex(m => m.Id == movie.Id);
        if (index == -1) return;
        list[index] = movie;
        SaveAll(list);
    }

    public void Delete(int id)
    {
        var list = GetAll();
        list.RemoveAll(m => m.Id == id);
        SaveAll(list);
    }

    private void SaveAll(List<Movie> list)
    {
        var lines = list.Select(m =>
            $"{m.Id}|{m.Title}|{m.Genre}|{m.DurationMinutes}|{m.AgeLimit}");
        File.WriteAllLines(_filePath, lines);
    }
}