namespace Api.Domain.Entities;

public class Schedule
{
    public int Id { get; set; }
    public int BusId { get; set; }
    public string DepartureCity { get; set; } = string.Empty;
    public string ArrivalCity { get; set; } = string.Empty;
    public TimeOnly DepartureTime { get; set; }
    public decimal Fare { get; set; }

    public Seat[,] Seats { get; set; } = null!;
    
}