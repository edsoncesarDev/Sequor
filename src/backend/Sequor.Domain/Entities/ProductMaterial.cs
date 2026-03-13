namespace Sequor.Domain.Entities;

public class ProductMaterial
{
    public string ProductCode { get; set; } = string.Empty;
    public string MaterialCode { get; set; } = string.Empty;

    public Product Product { get; set; } = null!;
    public Material Material { get; set; } = null!;
}
