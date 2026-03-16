using Microsoft.EntityFrameworkCore;
using Sequor.Domain.Repositories.User;
using Sequor.Infrastructure.DataAccess.Context;

namespace Sequor.Infrastructure.DataAccess.Repositories.User;

public class UserRepository : IUserReadOnlyRepository
{
    private readonly AppDbContext _context;

    public UserRepository(AppDbContext context)
        => _context = context;

    public async Task<Domain.Entities.User?> GetByEmail(string email)
        => await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Email == email);

}
