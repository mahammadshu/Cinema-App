using System.Globalization;
using CinemaApp.DAL.Models;

namespace CinemaApp.DAL.Repositories;

public class FileTicketRepository : ITicketRepository
{
    private readonly string _filePath;
    private const string DateFormat = "yyyy-MM-dd HH:mm";

    public FileTicketRepository()
    {
        string folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            "CinemaApp");
        Directory.CreateDirectory(folder);
        _filePath = Path.Combine(folder, "tickets.txt");
    }

    public List<Ticket> GetAll()
    {
        var list = new List<Ticket>();
        if (!File.Exists(_filePath)) return list;

        foreach (var line in File.ReadAllLines(_filePath))
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            var p = line.Split('|');
            if (p.Length < 7) continue;

            list.Add(new Ticket
            {
                Id = int.Parse(p[0], CultureInfo.InvariantCulture),
                SessionId = int.Parse(p[1], CultureInfo.InvariantCulture),
                CustomerName = p[2],
                CustomerAge = int.Parse(p[3], CultureInfo.InvariantCulture),
                SeatNumber = int.Parse(p[4], CultureInfo.InvariantCulture),
                PricePaid = decimal.Parse(p[5], CultureInfo.InvariantCulture),
                PurchasedAt = DateTime.ParseExact(p[6], DateFormat, CultureInfo.InvariantCulture)
            });
        }
        return list;
    }

    public Ticket? GetById(int id) => GetAll().FirstOrDefault(t => t.Id == id);

    public void Add(Ticket ticket)
    {
        var list = GetAll();
        ticket.Id = list.Count == 0 ? 1 : list.Max(t => t.Id) + 1;
        list.Add(ticket);
        SaveAll(list);
    }

    public void Update(Ticket ticket)
    {
        var list = GetAll();
        var index = list.FindIndex(t => t.Id == ticket.Id);
        if (index == -1) return;
        list[index] = ticket;
        SaveAll(list);
    }

    public void Delete(int id)
    {
        var list = GetAll();
        list.RemoveAll(t => t.Id == id);
        SaveAll(list);
    }

    private void SaveAll(List<Ticket> list)
    {
        var lines = list.Select(t =>
            $"{t.Id}|{t.SessionId}|{t.CustomerName}|{t.CustomerAge}|{t.SeatNumber}|{t.PricePaid.ToString("0.00", CultureInfo.InvariantCulture)}|{t.PurchasedAt.ToString(DateFormat, CultureInfo.InvariantCulture)}");
        File.WriteAllLines(_filePath, lines);
    }
}