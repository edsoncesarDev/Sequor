using Sequor.Domain.Common;

namespace Sequor.Domain.Entities;

public class Material
{
    public string MaterialCode { get; set; } = CodeGenerator.Generate();
    public string MaterialDescription { get; set; } = string.Empty;

    public IList<ProductMaterial> ProductMaterials { get; set; } = [];
}
