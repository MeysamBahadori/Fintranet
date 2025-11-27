namespace Fintranet.Congestion.Domain.Entities;

public class TollRule
{
    public int Id { get; set; }
    public string City { get; set; } = null!;
    public TimeSpan From { get; set; }
    public TimeSpan To { get; set; }
    public int Amount { get; set; }
}
