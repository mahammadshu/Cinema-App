using System.Globalization;
using CinemaApp.DAL.Models;

namespace CinemaApp.DAL.Repositories;

public class FileSessionRepository : ISessionRepository
{
    private readonly string _filePath;
    private const string DateFormat = "yyyy-MM-dd HH:mm";

    public FileSessionRepository()
    {
        string folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            "CinemaApp");
        Directory.CreateDirectory(folder);
        _filePath = Path.Combine(folder, "sessions.txt");
    }

    public List<Session> GetAll()
    {
        var list = new List<Session>();
        if (!File.Exists(_filePath)) return list;

        foreach (var line in File.ReadAllLines(_filePath))
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            var p = line.Split('|');
            if (p.Length < 6) continue;

            list.Add(new Session
            {
                Id = int.Parse(p[0], CultureInfo.InvariantCulture),
                MovieId = int.Parse(p[1], CultureInfo.InvariantCulture),
                HallName = p[2],
                StartTime = DateTime.ParseExact(p[3], DateFormat, CultureInfo.InvariantCulture),
                TicketPrice = decimal.Parse(p[4], CultureInfo.InvariantCulture),
                TotalSeats = int.Parse(p[5], CultureInfo.InvariantCulture)
            });
        }
        return list;
    }

    public Session? GetById(int id) => GetAll().FirstOrDefault(s => s.Id == id);

    public void Add(Session session)
    {
        var list = GetAll();
        session.Id = list.Count == 0 ? 1 : list.Max(s => s.Id) + 1;
        list.Add(session);
        SaveAll(list);
    }

    public void Update(Session session)
    {
        var list = GetAll();
        var index = list.FindIndex(s => s.Id == session.Id);
        if (index == -1) return;
        list[index] = session;
        SaveAll(list);
    }

    public void Delete(int id)
    {
        var list = GetAll();
        list.RemoveAll(s => s.Id == id);
        SaveAll(list);
    }

    private void SaveAll(List<Session> list)
    {
        var lines = list.Select(s =>
            $"{s.Id}|{s.MovieId}|{s.HallName}|{s.StartTime.ToString(DateFormat, CultureInfo.InvariantCulture)}|{s.TicketPrice.ToString("0.00", CultureInfo.InvariantCulture)}|{s.TotalSeats}");
        File.WriteAllLines(_filePath, lines);
    }
}