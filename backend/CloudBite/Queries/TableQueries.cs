using CloudBite.Data;
using CloudBite.DTOs;
using CloudBite.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CloudBite.Queries;

// Get All Tables
public record GetTablesQuery(string? Status) : IRequest<List<TableResponse>>;

public class GetTablesQueryHandler : IRequestHandler<GetTablesQuery, List<TableResponse>>
{
    private readonly TenantDbContext _context;

    public GetTablesQueryHandler(TenantDbContext context)
    {
        _context = context;
    }

    public async Task<List<TableResponse>> Handle(GetTablesQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Tables.AsQueryable();

        if (!string.IsNullOrEmpty(request.Status))
            query = query.Where(t => t.Status == request.Status);

        var tables = await query.OrderBy(t => t.TableNumber).ToListAsync(cancellationToken);

        return tables.Select(t => new TableResponse(
            t.Id,
            t.TableNumber,
            t.Capacity,
            t.Status,
            t.CreatedAt
        )).ToList();
    }
}

// Get Table By Id
public record GetTableByIdQuery(Guid Id) : IRequest<TableResponse>;

public class GetTableByIdQueryHandler : IRequestHandler<GetTableByIdQuery, TableResponse>
{
    private readonly TenantDbContext _context;

    public GetTableByIdQueryHandler(TenantDbContext context)
    {
        _context = context;
    }

    public async Task<TableResponse> Handle(GetTableByIdQuery request, CancellationToken cancellationToken)
    {
        var table = await _context.Tables.FindAsync(new object[] { request.Id }, cancellationToken);
        if (table == null)
            throw new NotFoundException("Table not found");

        return new TableResponse(
            table.Id,
            table.TableNumber,
            table.Capacity,
            table.Status,
            table.CreatedAt
        );
    }
}
