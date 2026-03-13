using Microsoft.AspNetCore.Mvc;
using Sequor.Application.UseCases.Order.Get;
using Sequor.Communication.Responses.Order;

namespace Sequor.API.Controllers;

public class OrdersController : SequorBaseController
{
    [HttpGet("GetOrders")]
    [ProducesResponseType(typeof(ResponseOrdersJson), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> GetOrders([FromServices] IGetOrders useCase)
    {
        var response = await useCase.Execute();

        return response.Orders.Any()
            ? Ok(response)
            : NoContent();
    }
}
