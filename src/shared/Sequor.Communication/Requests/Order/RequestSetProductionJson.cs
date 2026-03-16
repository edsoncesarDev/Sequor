namespace Sequor.Communication.Requests.Order;

public class RequestSetProductionJson
{
    public string Email { get; set; } = string.Empty;
    public string Order { get; set; } = string.Empty;
    public string ProductionDate { get; set; } = string.Empty;
    public string ProductionTime { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public string MaterialCode { get; set; } = string.Empty;
    public decimal CycleTime { get; set; }
}
