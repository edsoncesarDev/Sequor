using Sequor.Communication.ValueObjects;

namespace Sequor.Communication.Responses.Order;

public class ResponseRegisteredProductionJson
{
    public int Status { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public static ResponseRegisteredProductionJson Success(string description)
    {
        return new ResponseRegisteredProductionJson
        {
            Status = SequorConstants.STATUS_SUCCESS,
            Type = SequorConstants.TYPE_SUCCESS,
            Description = description
        };
    }

    public static ResponseRegisteredProductionJson Error(string description)
    {
        return new ResponseRegisteredProductionJson
        {
            Status = SequorConstants.STATUS_ERROR,
            Type = SequorConstants.TYPE_ERROR,
            Description = description
        };
    }
}
