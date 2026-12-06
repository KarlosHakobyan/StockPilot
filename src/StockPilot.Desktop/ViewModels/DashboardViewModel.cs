using CommunityToolkit.Mvvm.ComponentModel;using StockPilot.Application.Abstractions;
namespace StockPilot.Desktop.ViewModels;
public partial class DashboardViewModel(IProductService service):ObservableObject{[ObservableProperty]private int productCount;[ObservableProperty]private int lowStockCount;[ObservableProperty]private int warehouseCount;[ObservableProperty]private decimal inventoryValue;public async Task LoadAsync(){var x=await service.GetDashboardAsync();ProductCount=x.ProductCount;LowStockCount=x.LowStockCount;WarehouseCount=x.WarehouseCount;InventoryValue=x.InventoryValue;}}
