namespace Api.Domain.Entities;

public class Ticket
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int ScheduleId { get; set; }
    public int SeatId { get; set; }
    public string SeatNumber { get; set; } = string.Empty;
    public string CoachNumber { get; set; } = string.Empty;
    public int InvoiceId { get; set; }
    public decimal Price { get; set; }
    public DateTime BookedAt { get; set; } = DateTime.UtcNow;

    public User User { get; set; } = null!;
    public Schedule Schedule { get; set; } = null!;
}