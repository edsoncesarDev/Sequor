using Microsoft.EntityFrameworkCore;
using Sequor.Domain.Repositories.Production;
using Sequor.Infrastructure.DataAccess.Context;

namespace Sequor.Infrastructure.DataAccess.Repositories.Production;

public class ProductionRepository : IProductionReadOnlyRepository, IProductionWriteOnlyRepository
{
    private readonly AppDbContext _context;

    public ProductionRepository(AppDbContext context)
        => _context = context;

    public async Task Add(Domain.Entities.Production production)
        => await _context.Productions.AddAsync(production);

    public async Task<IList<Domain.Entities.Production>> GetAllAsync()
        => await _context.Productions.AsNoTracking().OrderByDescending(p => p.Date).ToListAsync();

    public async Task<decimal> GetTotalQuantityByOrderCodeAsync(string orderCode)
        => await _context.Productions.AsNoTracking()
            .Where(p => p.OrderCode == orderCode)
            .SumAsync(p => p.Quantity);
}
