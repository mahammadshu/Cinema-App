namespace CinemaApp.BLL.DTOs;

public class TicketDto
{
    public int Id { get; set; }
    public int SessionId { get; set; }
    public string MovieTitle { get; set; } = string.Empty;
    public string HallName { get; set; } = string.Empty;
    public DateTime SessionStartTime { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public int CustomerAge { get; set; }
    public int SeatNumber { get; set; }
    public decimal PricePaid { get; set; }
    public DateTime PurchasedAt { get; set; }
}