using Sequor.Domain.Dtos;
using Sequor.Domain.Entities;
using System.Linq.Expressions;

namespace Sequor.Infrastructure.Extensions;

public static class OrderExtension
{
    public static readonly Expression<Func<Order, OrderDto>> ToOrderDto = o => new OrderDto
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
    };
}
