using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StockPilot.Application.Abstractions;
using StockPilot.Application.DTOs;

namespace StockPilot.Desktop.ViewModels;

public partial class ProductsViewModel(IProductService service) : ObservableObject
{
    public ObservableCollection<ProductDto> Products { get; } = [];
    [ObservableProperty] private ProductDto? selectedProduct;
    [ObservableProperty] private string searchText = string.Empty;
    [ObservableProperty] private string status = "Ready";
    public bool HasSelection => SelectedProduct is not null;
    partial void OnSelectedProductChanged(ProductDto? value)
    {
        OnPropertyChanged(nameof(HasSelection));
        DeleteSelectedCommand.NotifyCanExecuteChanged();
    }
    partial void OnSearchTextChanged(string value) => _ = LoadAsync();

    public async Task LoadAsync()
    {
        var rows = await service.GetProductsAsync(SearchText);
        Products.Clear();
        foreach (var row in rows) Products.Add(row);
        Status = $"{Products.Count} active product(s)";
    }

    public async Task SaveAsync(int? id, ProductSaveRequest request)
    {
        await service.SaveAsync(id, request);
        await LoadAsync();
        Status = "Product saved";
    }

    [RelayCommand(CanExecute = nameof(HasSelection))]
    private async Task DeleteSelectedAsync()
    {
        if (SelectedProduct is null) return;
        await service.DeleteAsync(SelectedProduct.Id);
        SelectedProduct = null;
        await LoadAsync();
        Status = "Product moved to Archive";
    }
}
