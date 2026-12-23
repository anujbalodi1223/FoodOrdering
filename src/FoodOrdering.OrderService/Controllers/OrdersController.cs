using FoodOrdering.OrderService.Features.Orders;
using FoodOrdering.Shared.Auth;
using FoodOrdering.Shared.Errors;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodOrdering.OrderService.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IMediator _mediator;

    public OrdersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<ActionResult<OrderDto>> Place(PlaceOrderRequest request, CancellationToken ct)
    {
        var order = await _mediator.Send(
            new PlaceOrderCommand(User.GetUserId(), User.GetName(), User.GetEmail(), request), ct);

        return CreatedAtAction(nameof(GetByNumber), new { orderNumber = order.OrderNumber }, order);
    }

    [HttpGet("mine")]
    public async Task<ActionResult<List<OrderDto>>> Mine(CancellationToken ct)
    {
        return Ok(await _mediator.Send(new GetMyOrdersQuery(User.GetUserId()), ct));
    }

    [HttpGet("{orderNumber}")]
    public async Task<ActionResult<OrderDto>> GetByNumber(string orderNumber, CancellationToken ct)
    {
        var order = await _mediator.Send(new GetOrderByNumberQuery(orderNumber), ct);

        // someone else's order looks the same as a missing one
        if (order is null || (!User.IsAdmin() && order.CustomerEmail != User.GetEmail()))
            throw new NotFoundException("Order not found.");

        return Ok(order);
    }

    [HttpPost("{orderNumber}/cancel")]
    public async Task<ActionResult<OrderDto>> Cancel(string orderNumber, CancellationToken ct)
    {
        return Ok(await _mediator.Send(new CancelOrderCommand(orderNumber, User.GetUserId(), User.IsAdmin()), ct));
    }
}
