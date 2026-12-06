using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StockPilot.Application.Abstractions;
using StockPilot.Application.DTOs;

namespace StockPilot.Desktop.ViewModels;

public partial class ArchiveViewModel(IProductService service) : ObservableObject
{
    public ObservableCollection<ProductDto> Products { get; } = [];
    [ObservableProperty] private ProductDto? selectedProduct;
    [ObservableProperty] private string searchText = string.Empty;
    [ObservableProperty] private string status = "Archived products";
    public bool HasSelection => SelectedProduct is not null;
    partial void OnSelectedProductChanged(ProductDto? value)
    {
        OnPropertyChanged(nameof(HasSelection));
        RestoreSelectedCommand.NotifyCanExecuteChanged();
    }
    partial void OnSearchTextChanged(string value) => _ = LoadAsync();

    public async Task LoadAsync()
    {
        var rows = await service.GetArchivedProductsAsync(SearchText);
        Products.Clear();
        foreach (var row in rows) Products.Add(row);
        Status = $"{Products.Count} archived product(s)";
    }

    [RelayCommand(CanExecute = nameof(HasSelection))]
    private async Task RestoreSelectedAsync()
    {
        if (SelectedProduct is null) return;
        await service.RestoreAsync(SelectedProduct.Id);
        SelectedProduct = null;
        await LoadAsync();
        Status = "Product restored to active catalog";
    }
}
