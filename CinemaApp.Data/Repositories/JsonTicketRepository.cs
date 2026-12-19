using System.Text.Json;
using CinemaApp.DAL.Models;

namespace CinemaApp.DAL.Repositories;

public class JsonTicketRepository : ITicketRepository
{
    private readonly string _filePath;
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    public JsonTicketRepository(string? filePath = null)
    {
        _filePath = filePath ?? Path.Combine(AppContext.BaseDirectory, "Data", "tickets.json");
    }

    private List<Ticket> ReadAll()
    {
        if (!File.Exists(_filePath))
            return new List<Ticket>();

        string json = File.ReadAllText(_filePath);
        if (string.IsNullOrWhiteSpace(json))
            return new List<Ticket>();

        return JsonSerializer.Deserialize<List<Ticket>>(json, JsonOptions) ?? new List<Ticket>();
    }

    private void SaveAll(List<Ticket> tickets)
    {
        string? directory = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        string json = JsonSerializer.Serialize(tickets, JsonOptions);
        File.WriteAllText(_filePath, json);
    }

    public List<Ticket> GetAll() => ReadAll();

    public Ticket? GetById(int id) => ReadAll().FirstOrDefault(t => t.Id == id);

    public void Add(Ticket ticket)
    {
        var tickets = ReadAll();
        ticket.Id = tickets.Count == 0 ? 1 : tickets.Max(t => t.Id) + 1;
        tickets.Add(ticket);
        SaveAll(tickets);
    }

    public void Delete(int id)
    {
        var tickets = ReadAll();
        var ticket = tickets.FirstOrDefault(t => t.Id == id);
        if (ticket != null)
        {
            tickets.Remove(ticket);
            SaveAll(tickets);
        }
    }
}