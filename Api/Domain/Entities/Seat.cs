using System.ComponentModel.DataAnnotations;

namespace Api.Domain.Entities;

public class Seat
{
    public int Id { get; set; }
    public int ScheduleId { get; set; }
    public string SeatNumber { get; set; } = string.Empty;
    public bool IsBooked { get; set; }
    public bool IsPaid { get; set; }

    [Timestamp]
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();

    public Schedule Schedule { get; set; } = null!;
}