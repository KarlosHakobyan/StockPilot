using Microsoft.EntityFrameworkCore;
using StockPilot.Application.Abstractions;
using StockPilot.Application.DTOs;
using StockPilot.Domain.Entities;
using StockPilot.Infrastructure.Persistence;

namespace StockPilot.Infrastructure.Services;

public sealed class ProductService(StockPilotDbContext db) : IProductService
{
    public async Task<IReadOnlyList<ProductDto>> GetProductsAsync(string? search = null, CancellationToken cancellationToken = default)
        => await BuildProductQuery(false, search).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<ProductDto>> GetArchivedProductsAsync(string? search = null, CancellationToken cancellationToken = default)
        => await BuildProductQuery(true, search).ToListAsync(cancellationToken);

    private IQueryable<ProductDto> BuildProductQuery(bool archived, string? search)
    {
        var query = db.Products.AsNoTracking().Include(x => x.Category).Where(x => x.IsActive != archived);
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(x => x.Name.Contains(search) || x.Sku.Contains(search));
        return query.OrderBy(x => x.Name).Select(x => new ProductDto(
            x.Id, x.Sku, x.Name, x.Category == null ? "Uncategorized" : x.Category.Name,
            x.UnitPrice, x.QuantityOnHand, x.ReorderLevel, x.IsActive));
    }

    public async Task SaveAsync(int? id, ProductSaveRequest request, CancellationToken cancellationToken = default)
    {
        if (id is null) db.Products.Add(new Product(request.Sku, request.Name, request.UnitPrice, request.QuantityOnHand, request.CategoryId));
        else
        {
            var product = await db.Products.FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
                ?? throw new KeyNotFoundException("Product not found.");
            product.Update(request.Sku, request.Name, request.UnitPrice, request.QuantityOnHand, request.CategoryId);
        }
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var product = await db.Products.FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
            ?? throw new KeyNotFoundException("Product not found.");
        product.Deactivate();
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task RestoreAsync(int id, CancellationToken cancellationToken = default)
    {
        var product = await db.Products.FirstOrDefaultAsync(x => x.Id == id && !x.IsActive, cancellationToken)
            ?? throw new KeyNotFoundException("Archived product not found.");
        product.Activate();
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task<DashboardSummary> GetDashboardAsync(CancellationToken cancellationToken = default)
    {
        var products = await db.Products.Where(x => x.IsActive).ToListAsync(cancellationToken);
        return new DashboardSummary(products.Count, products.Count(x => x.QuantityOnHand <= x.ReorderLevel),
            await db.Warehouses.CountAsync(cancellationToken), products.Sum(x => x.UnitPrice * x.QuantityOnHand));
    }
}
