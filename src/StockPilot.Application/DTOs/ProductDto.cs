namespace StockPilot.Application.DTOs;
public sealed record ProductDto(int Id,string Sku,string Name,string Category,decimal UnitPrice,int QuantityOnHand,int ReorderLevel,bool IsActive);
public sealed record ProductSaveRequest(string Sku,string Name,decimal UnitPrice,int QuantityOnHand,int? CategoryId);
public sealed record DashboardSummary(int ProductCount,int LowStockCount,int WarehouseCount,decimal InventoryValue);
