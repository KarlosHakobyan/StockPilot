using Microsoft.EntityFrameworkCore;
using StockPilot.Application.Abstractions;
using StockPilot.Application.DTOs;
using StockPilot.Infrastructure.Persistence;

namespace StockPilot.Infrastructure.Services;

public sealed class WorkspaceService(StockPilotDbContext db) : IWorkspaceService
{
    public async Task<IReadOnlyList<WorkspaceRowDto>> GetRowsAsync(string section, CancellationToken cancellationToken = default)
    {
        switch (section)
        {
            case "Categories":
            {
                var rows = await db.Categories.AsNoTracking().OrderBy(x => x.Name)
                    .Select(x => new { x.Name, x.Description, x.CreatedAtUtc }).ToListAsync(cancellationToken);
                return rows.Select(x => new WorkspaceRowDto(x.Name, x.Description ?? "—", x.CreatedAtUtc.ToLocalTime().ToString("g"))).ToList();
            }
            case "Warehouses":
            {
                var rows = await db.Warehouses.AsNoTracking().OrderBy(x => x.Name)
                    .Select(x => new { x.Name, x.Location, x.CreatedAtUtc }).ToListAsync(cancellationToken);
                return rows.Select(x => new WorkspaceRowDto(x.Name, x.Location ?? "—", x.CreatedAtUtc.ToLocalTime().ToString("g"))).ToList();
            }
            case "Stock movements":
            {
                var rows = await db.StockMovements.AsNoTracking().Include(x => x.Product).OrderByDescending(x => x.OccurredAtUtc)
                    .Select(x => new { ProductName = x.Product == null ? "Unknown product" : x.Product.Name, x.MovementType, x.Quantity, x.OccurredAtUtc })
                    .ToListAsync(cancellationToken);
                return rows.Select(x => new WorkspaceRowDto(x.ProductName, $"{x.MovementType} · {x.Quantity}", x.OccurredAtUtc.ToLocalTime().ToString("g"))).ToList();
            }
            case "Suppliers":
            {
                var rows = await db.Suppliers.AsNoTracking().OrderBy(x => x.Name)
                    .Select(x => new WorkspaceRowDto(x.Name, x.Email ?? "—", x.Phone ?? "—")).ToListAsync(cancellationToken);
                return rows;
            }
            case "Customers":
            {
                var rows = await db.Customers.AsNoTracking().OrderBy(x => x.Name)
                    .Select(x => new WorkspaceRowDto(x.Name, x.Email ?? "—", x.Phone ?? "—")).ToListAsync(cancellationToken);
                return rows;
            }
            default:
                return Array.Empty<WorkspaceRowDto>();
        }
    }
}
