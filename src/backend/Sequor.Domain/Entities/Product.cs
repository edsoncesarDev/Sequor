using Sequor.Domain.Common;

namespace Sequor.Domain.Entities;

public class Product
{
    public string ProductCode { get; set; } = CodeGenerator.Generate();
    public string ProductDescription { get; set; } = string.Empty;
    public string Image { get; set; } = string.Empty;
    public decimal CycleTime { get; set; }

    public IList<ProductMaterial> ProductMaterials { get; set; } = [];
}
