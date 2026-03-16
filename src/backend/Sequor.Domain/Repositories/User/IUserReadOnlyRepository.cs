namespace Sequor.Domain.Repositories.User;

public interface IUserReadOnlyRepository
{
    Task<Domain.Entities.User?> GetByEmail(string email);
}
