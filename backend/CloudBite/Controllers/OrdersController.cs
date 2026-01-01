using CloudBite.Commands;
using CloudBite.Queries;
using CloudBite.DTOs;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CloudBite.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IMediator _mediator;

    public OrdersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<List<OrderResponse>>> GetOrders([FromQuery] string? status)
    {
        var orders = await _mediator.Send(new GetOrdersQuery(status));
        return Ok(orders);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<OrderResponse>> GetById(Guid id)
    {
        var order = await _mediator.Send(new GetOrderByIdQuery(id));
        return Ok(order);
    }

    [HttpPost]
    public async Task<ActionResult<OrderResponse>> CreateOrder([FromBody] CreateOrderDto dto)
    {
        var command = new CreateOrderCommand(dto.TableId, dto.OrderType, dto.Items);
        var order = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
    }

    [HttpPatch("{id}/status")]
    public async Task<ActionResult> UpdateStatus(Guid id, [FromBody] UpdateOrderStatusDto dto)
    {
        await _mediator.Send(new UpdateOrderStatusCommand(id, dto.Status));
        return NoContent();
    }

    [HttpPost("{id}/complete")]
    public async Task<ActionResult<OrderResponse>> CompleteOrder(Guid id, [FromBody] CompleteOrderDto dto)
    {
        var command = new CompleteOrderCommand(id, dto.PaymentMethod, dto.TaxPercentage, dto.DiscountAmount);
        var order = await _mediator.Send(command);
        return Ok(order);
    }
}
