namespace Sequor.Domain.Entities;

public class Production
{
    public long Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string OrderCode { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public decimal Quantity { get; set; }
    public string MaterialCode { get; set; } = string.Empty;
    public decimal CycleTime { get; set; }

    public User User { get; set; } = null!;
    public Order Order { get; set; } = null!;
    public Material Material { get; set; } = null!;
}
