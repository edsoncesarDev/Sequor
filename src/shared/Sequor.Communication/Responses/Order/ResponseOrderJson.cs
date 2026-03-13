using Sequor.Communication.Responses.Material;

namespace Sequor.Communication.Responses.Order;

public class ResponseOrderJson
{
    public string Order { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public string ProductCode { get; set; } = string.Empty;
    public string ProductDescription { get; set; } = string.Empty;
    public string Image { get; set; } = string.Empty;
    public decimal CycleTime { get; set; }
    public IList<ResponseMaterialJson> Materials { get; set; } = [];
}
