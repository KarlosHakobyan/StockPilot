using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace StockPilot.Desktop.ViewModels;

public partial class MainViewModel( DashboardViewModel dashboard, ProductsViewModel products, ArchiveViewModel archive, WorkspacePageViewModel workspace) : ObservableObject
{
    public DashboardViewModel Dashboard { get; } = dashboard;
    public ProductsViewModel Products { get; } = products;
    public ArchiveViewModel Archive { get; } = archive;
    public WorkspacePageViewModel Workspace { get; } = workspace;

    [ObservableProperty] private string currentPage = "Dashboard";
    [ObservableProperty] private object? currentViewModel = dashboard;

    [RelayCommand]
    private async Task NavigateAsync(string page)
    {
        CurrentPage = page;
        switch (page)
        {
            case "Dashboard": CurrentViewModel = Dashboard; await Dashboard.LoadAsync(); break;
            case "Products": CurrentViewModel = Products; await Products.LoadAsync(); break;
            case "Archive": CurrentViewModel = Archive; await Archive.LoadAsync(); break;
            default: CurrentViewModel = Workspace; await Workspace.LoadAsync(page); break;
        }
    }
}
