namespace Sequor.Domain.Entities;

public class User
{
    public string Email { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public DateTime InitialDate { get; set; }
    public DateTime? EndDate { get; set; }

    public IList<Production> Productions { get; set; } = [];
}
