using StockPilot.Application.DTOs;
namespace StockPilot.Application.Abstractions;

public interface IProductService
{
    Task<IReadOnlyList<ProductDto>> GetProductsAsync(string? search = null, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ProductDto>> GetArchivedProductsAsync(string? search = null, CancellationToken cancellationToken = default);
    Task SaveAsync(int? id, ProductSaveRequest request, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    Task RestoreAsync(int id, CancellationToken cancellationToken = default);
    Task<DashboardSummary> GetDashboardAsync(CancellationToken cancellationToken = default);
}
