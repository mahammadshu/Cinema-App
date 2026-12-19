using System.Text.Json;
using CinemaApp.DAL.Models;

namespace CinemaApp.DAL.Repositories;

public class JsonSessionRepository : ISessionRepository
{
    private readonly string _filePath;
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    public JsonSessionRepository(string? filePath = null)
    {
        _filePath = filePath ?? Path.Combine(AppContext.BaseDirectory, "Data", "sessions.json");
    }

    private List<Session> ReadAll()
    {
        if (!File.Exists(_filePath))
            return new List<Session>();

        string json = File.ReadAllText(_filePath);
        if (string.IsNullOrWhiteSpace(json))
            return new List<Session>();

        return JsonSerializer.Deserialize<List<Session>>(json, JsonOptions) ?? new List<Session>();
    }

    private void SaveAll(List<Session> sessions)
    {
        string? directory = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        string json = JsonSerializer.Serialize(sessions, JsonOptions);
        File.WriteAllText(_filePath, json);
    }

    public List<Session> GetAll() => ReadAll();

    public Session? GetById(int id) => ReadAll().FirstOrDefault(s => s.Id == id);

    public void Add(Session session)
    {
        var sessions = ReadAll();
        session.Id = sessions.Count == 0 ? 1 : sessions.Max(s => s.Id) + 1;
        sessions.Add(session);
        SaveAll(sessions);
    }

    public void Delete(int id)
    {
        var sessions = ReadAll();
        var session = sessions.FirstOrDefault(s => s.Id == id);
        if (session != null)
        {
            sessions.Remove(session);
            SaveAll(sessions);
        }
    }
}