namespace Api.Domain.Entities;

public class Invoice
{
    public int Id { get; set; }
    public int TicketId { get; set; }
    public int UserId { get; set; }
    public int ScheduleId { get; set; }
    public int SeatId { get; set; }
    public DateOnly Date { get; set; }
    public TimeOnly Time { get; set; }
    public bool IsPaid { get; set; }
}