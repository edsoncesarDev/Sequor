using Sequor.Domain.Repositories.Production;
using Sequor.Infrastructure.DataAccess.Context;

namespace Sequor.Infrastructure.DataAccess.Repositories.Production;

public class ProductionRepository : IProductionWriteOnlyRepository
{
    private readonly AppDbContext _context;

    public ProductionRepository(AppDbContext context)
        => _context = context;

    public async Task Add(Domain.Entities.Production production)
        => await _context.Productions.AddAsync(production);
}
