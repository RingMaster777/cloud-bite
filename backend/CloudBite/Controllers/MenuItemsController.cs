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
public class MenuItemsController : ControllerBase
{
    private readonly IMediator _mediator;

    public MenuItemsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<List<MenuItemResponse>>> GetAll([FromQuery] string? category)
    {
        var items = await _mediator.Send(new GetMenuItemsQuery(category));
        return Ok(items);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<MenuItemResponse>> GetById(Guid id)
    {
        var item = await _mediator.Send(new GetMenuItemByIdQuery(id));
        return Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<MenuItemResponse>> Create([FromBody] CreateMenuItemDto dto)
    {
        var command = new CreateMenuItemCommand(
            dto.Name, dto.Description, dto.Price, dto.Category, dto.IsAvailable, dto.ImageUrl);
        var item = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = item.Id }, item);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<MenuItemResponse>> Update(Guid id, [FromBody] UpdateMenuItemDto dto)
    {
        var command = new UpdateMenuItemCommand(
            id, dto.Name, dto.Description, dto.Price, dto.Category, dto.IsAvailable, dto.ImageUrl);
        var item = await _mediator.Send(command);
        return Ok(item);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        await _mediator.Send(new DeleteMenuItemCommand(id));
        return NoContent();
    }
}
