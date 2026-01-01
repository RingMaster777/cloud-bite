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
public class TablesController : ControllerBase
{
    private readonly IMediator _mediator;

    public TablesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<List<TableResponse>>> GetAll([FromQuery] string? status)
    {
        var tables = await _mediator.Send(new GetTablesQuery(status));
        return Ok(tables);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TableResponse>> GetById(Guid id)
    {
        var table = await _mediator.Send(new GetTableByIdQuery(id));
        return Ok(table);
    }

    [HttpPost]
    public async Task<ActionResult<TableResponse>> Create([FromBody] CreateTableDto dto)
    {
        var command = new CreateTableCommand(dto.TableNumber, dto.Capacity);
        var table = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = table.Id }, table);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<TableResponse>> Update(Guid id, [FromBody] UpdateTableDto dto)
    {
        var command = new UpdateTableCommand(id, dto.TableNumber, dto.Capacity, dto.Status);
        var table = await _mediator.Send(command);
        return Ok(table);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        await _mediator.Send(new DeleteTableCommand(id));
        return NoContent();
    }
}
