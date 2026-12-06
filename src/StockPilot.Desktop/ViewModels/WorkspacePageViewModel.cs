using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using StockPilot.Application.Abstractions;
using StockPilot.Application.DTOs;

namespace StockPilot.Desktop.ViewModels;

public partial class WorkspacePageViewModel(IWorkspaceService service) : ObservableObject
{
    public ObservableCollection<WorkspaceRowDto> Rows { get; } = [];
    [ObservableProperty] private string title = string.Empty;
    [ObservableProperty] private string description = string.Empty;
    [ObservableProperty] private string status = string.Empty;

    public async Task LoadAsync(string section)
    {
        Title = section;
        Description = section switch
        {
            "Categories" => "Browse the product categories in your local workspace.",
            "Warehouses" => "View the locations where your inventory is stored.",
            "Stock movements" => "Review recorded inventory movements.",
            "Suppliers" => "View your supplier directory.",
            "Customers" => "View your customer directory.",
            _ => "Workspace overview"
        };
        var rows = await service.GetRowsAsync(section);
        Rows.Clear();
        foreach (var row in rows) Rows.Add(row);
        Status = $"{Rows.Count} record(s)";
    }
}
