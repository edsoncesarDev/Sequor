using Sequor.Domain.Repositories.UnitOfWork;
using Sequor.Infrastructure.DataAccess.Context;

namespace Sequor.Infrastructure.DataAccess.Repositories.UnitOfWork;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    public UnitOfWork(AppDbContext context)
        => _context = context;

    public async Task Commit()
        => await _context.SaveChangesAsync();
}
