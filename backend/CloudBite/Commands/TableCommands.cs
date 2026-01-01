using CloudBite.Data;
using CloudBite.Models;
using CloudBite.DTOs;
using CloudBite.Exceptions;
using MediatR;

namespace CloudBite.Commands;

// Create Table
public record CreateTableCommand(string TableNumber, int Capacity) : IRequest<TableResponse>;

public class CreateTableCommandHandler : IRequestHandler<CreateTableCommand, TableResponse>
{
    private readonly TenantDbContext _context;

    public CreateTableCommandHandler(TenantDbContext context)
    {
        _context = context;
    }

    public async Task<TableResponse> Handle(CreateTableCommand request, CancellationToken cancellationToken)
    {
        var table = new Table
        {
            TableNumber = request.TableNumber,
            Capacity = request.Capacity,
            Status = "Available"
        };

        _context.Tables.Add(table);
        await _context.SaveChangesAsync(cancellationToken);

        return new TableResponse(
            table.Id,
            table.TableNumber,
            table.Capacity,
            table.Status,
            table.CreatedAt
        );
    }
}

// Update Table
public record UpdateTableCommand(
    Guid Id,
    string? TableNumber,
    int? Capacity,
    string? Status
) : IRequest<TableResponse>;

public class UpdateTableCommandHandler : IRequestHandler<UpdateTableCommand, TableResponse>
{
    private readonly TenantDbContext _context;

    public UpdateTableCommandHandler(TenantDbContext context)
    {
        _context = context;
    }

    public async Task<TableResponse> Handle(UpdateTableCommand request, CancellationToken cancellationToken)
    {
        var table = await _context.Tables.FindAsync(new object[] { request.Id }, cancellationToken);
        if (table == null)
            throw new NotFoundException("Table not found");

        if (request.TableNumber != null) table.TableNumber = request.TableNumber;
        if (request.Capacity.HasValue) table.Capacity = request.Capacity.Value;
        if (request.Status != null) table.Status = request.Status;

        await _context.SaveChangesAsync(cancellationToken);

        return new TableResponse(
            table.Id,
            table.TableNumber,
            table.Capacity,
            table.Status,
            table.CreatedAt
        );
    }
}

// Delete Table
public record DeleteTableCommand(Guid Id) : IRequest;

public class DeleteTableCommandHandler : IRequestHandler<DeleteTableCommand>
{
    private readonly TenantDbContext _context;

    public DeleteTableCommandHandler(TenantDbContext context)
    {
        _context = context;
    }

    public async Task Handle(DeleteTableCommand request, CancellationToken cancellationToken)
    {
        var table = await _context.Tables.FindAsync(new object[] { request.Id }, cancellationToken);
        if (table == null)
            throw new NotFoundException("Table not found");

        _context.Tables.Remove(table);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
