using FoodOrdering.OrderService.Features.Orders;
using FoodOrdering.Shared.Auth;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodOrdering.OrderService.Controllers;

[ApiController]
[Authorize(Roles = Roles.Admin)]
[Route("api/admin/orders")]
public class AdminOrdersController : ControllerBase
{
    private readonly IMediator _mediator;

    public AdminOrdersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<List<OrderDto>>> GetAll([FromQuery] string? status, CancellationToken ct)
    {
        return Ok(await _mediator.Send(new GetAllOrdersQuery(status), ct));
    }

    [HttpPost("{orderNumber}/advance")]
    public async Task<ActionResult<OrderDto>> Advance(string orderNumber, CancellationToken ct)
    {
        return Ok(await _mediator.Send(new AdvanceOrderCommand(orderNumber), ct));
    }

    [HttpGet("dashboard")]
    public async Task<ActionResult<DashboardDto>> Dashboard([FromQuery] int utcOffsetMinutes, CancellationToken ct)
    {
        return Ok(await _mediator.Send(new GetDashboardQuery(utcOffsetMinutes), ct));
    }
}
