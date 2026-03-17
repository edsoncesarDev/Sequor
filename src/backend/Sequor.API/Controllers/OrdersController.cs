using Microsoft.AspNetCore.Mvc;
using Sequor.Application.UseCases.Order.Get;
using Sequor.Application.UseCases.Order.GetProduction;
using Sequor.Application.UseCases.Order.SetProduction;
using Sequor.Communication.Requests.Order;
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

    [HttpGet("GetProduction")]
    [ProducesResponseType(typeof(ResponseProductionsJson), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> GetProductions(
        [FromServices] IGetProductions useCase,
        [FromQuery] string email)
    {
        var response = await useCase.Execute(email);

        return response.Productions.Any()
            ? Ok(response)
            : NoContent();
    }

    [HttpPost("SetProduction")]
    [ProducesResponseType(typeof(ResponseRegisteredProductionJson), StatusCodes.Status200OK)]
    public async Task<IActionResult> SetProduction(
        [FromServices] IRegisterProduction useCase,
        [FromBody] RequestSetProductionJson request)
    {
        var response = await useCase.Execute(request);

        return Ok(response);
    }
}
