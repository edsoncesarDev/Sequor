using Microsoft.EntityFrameworkCore;
using Sequor.Domain.Dtos;
using Sequor.Domain.Repositories.Order;
using Sequor.Infrastructure.DataAccess.Context;
using Sequor.Infrastructure.Extensions;

namespace Sequor.Infrastructure.DataAccess.Repositories.Order;

public class OrderRepository : IOrderReadOnlyRepository
{
    private readonly AppDbContext _context;

    public OrderRepository(AppDbContext context)
        => _context = context;

    public async Task<OrderDto?> GetByCode(string order)
    {
        return await _context.Orders
            .AsNoTracking()
            .Include(o => o.Product)
                .ThenInclude(p => p.ProductMaterials)
                    .ThenInclude(pm => pm.Material)
            .Where(o => o.OrderCode == order)
            .Select(OrderExtension.ToOrderDto)
            .FirstOrDefaultAsync();
    }

    public async Task<IList<OrderDto>> GetAllAsync()
    {
        return await _context.Orders
            .AsNoTracking()
            .Include(o => o.Product)
                .ThenInclude(p => p.ProductMaterials)
                    .ThenInclude(pm => pm.Material)
            .Select(OrderExtension.ToOrderDto)
            .ToListAsync();
    }
}