namespace Sequor.Communication.Responses.Order;

public class ResponseProductionJson
{
    public string Order { get; set; } = string.Empty;
    public string Date { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public string MaterialCode { get; set; } = string.Empty;
    public decimal CycleTime { get; set; }
}
