using Api.Domain.Enums;

namespace Api.Domain.Entities;

public class Bus
{
    public int Id { get; set; }
    public string CoachNo { get; set; } = string.Empty;
    public BusClass Busclass { get; set; }
    public int Seats { get; set; }
    public int Rows { get; set; }
    public int Cols { get; set; }
}