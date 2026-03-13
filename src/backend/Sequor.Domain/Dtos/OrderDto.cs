namespace Sequor.Domain.Dtos;

public class OrderDto
{
    public string Order { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public string ProductCode { get; set; } = string.Empty;
    public string ProductDescription { get; set; } = string.Empty;
    public string Image { get; set; } = string.Empty;
    public decimal CycleTime { get; set; }
    public IList<MaterialDto> Materials { get; set; } = [];
}
