using System.Windows;
using StockPilot.Desktop.ViewModels;
using StockPilot.Desktop.Views;

namespace StockPilot.Desktop;

public partial class MainWindow : Window
{
    private readonly MainViewModel vm;
    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        vm = viewModel;
        DataContext = vm;
        Loaded += async (_, _) => await vm.NavigateCommand.ExecuteAsync("Dashboard");
    }

    private async void Navigation_Click(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement element && element.Tag is string page)
            await vm.NavigateCommand.ExecuteAsync(page);
    }

    private async void AddProduct_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new ProductEditWindow { Owner = this };
        if (dialog.ShowDialog() == true && dialog.Result is not null)
        {
            try { await vm.Products.SaveAsync(null, dialog.Result); await vm.Dashboard.LoadAsync(); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Could not save product", MessageBoxButton.OK, MessageBoxImage.Error); }
        }
    }

    private async void EditProduct_Click(object sender, RoutedEventArgs e)
    {
        if (vm.Products.SelectedProduct is not { } selected) return;
        var dialog = new ProductEditWindow(selected) { Owner = this };
        if (dialog.ShowDialog() == true && dialog.Result is not null)
        {
            try { await vm.Products.SaveAsync(selected.Id, dialog.Result); await vm.Dashboard.LoadAsync(); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Could not update product", MessageBoxButton.OK, MessageBoxImage.Error); }
        }
    }
}
