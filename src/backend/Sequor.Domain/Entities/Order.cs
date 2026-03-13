using Sequor.Domain.Common;

namespace Sequor.Domain.Entities;

public class Order
{
    public string OrderCode { get; set; } = CodeGenerator.Generate();
    public decimal Quantity { get; set; }
    public string ProductCode { get; set; } = string.Empty;

    public Product Product { get; set; } = null!;
}
