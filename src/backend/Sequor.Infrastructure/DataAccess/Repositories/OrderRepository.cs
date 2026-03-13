using Microsoft.EntityFrameworkCore;
using Sequor.Domain.Dtos;
using Sequor.Domain.Repositories.Order;
using Sequor.Infrastructure.DataAccess.Context;

namespace Sequor.Infrastructure.DataAccess.Repositories;

public class OrderRepository : IReadOnlyOrder
{
    private readonly AppDbContext _context;

    public OrderRepository(AppDbContext context)
        => _context = context;

    public async Task<IList<OrderDto>> GetAllAsync()
    {
        return await _context.Orders
            .AsNoTracking()
            .Include(o => o.Product)
                .ThenInclude(p => p.ProductMaterials)
                    .ThenInclude(pm => pm.Material)
            .Select(o => new OrderDto
            {
                Order = o.OrderCode,
                Quantity = o.Quantity,
                ProductCode = o.ProductCode,
                ProductDescription = o.Product.ProductDescription,
                Image = o.Product.Image,
                CycleTime = o.Product.CycleTime,
                Materials = o.Product.ProductMaterials.Select(pm => new MaterialDto
                {
                    MaterialCode = pm.Material.MaterialCode,
                    MaterialDescription = pm.Material.MaterialDescription
                }).ToList()
            })
            .ToListAsync();
    }
}