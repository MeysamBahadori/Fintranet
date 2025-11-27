namespace Fintranet.Congestion.Domain.Entities;

public class TollFreeDate
{
    public int Id { get; set; }
    public string City { get; set; } = null!;
    public DateTime Date { get; set; }
}