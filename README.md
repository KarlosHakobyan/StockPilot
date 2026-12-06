# StockPilot

Professional offline-first inventory management desktop application built with C# 14, .NET 10, WPF, MVVM, EF Core and SQL Server.

## Included
- Clean Architecture: Domain, Application, Infrastructure and Desktop.
- Fluent-inspired WPF desktop shell with dashboard and sidebar navigation.
- Product catalog: search, add, edit and archive (soft-delete).
- SQL Server persistence with EF Core and starter data on first launch.
- Dependency Injection, CommunityToolkit.Mvvm and Serilog file logging.
- WPF-UI package included for the modern WPF control ecosystem.

## Requirements
- Windows 10/11, .NET 10 SDK, Visual Studio with .NET desktop development workload.
- SQL Server Express or SQL Server LocalDB.

Edit `src/StockPilot.Desktop/appsettings.json` to set your connection string. Default uses `(localdb)\MSSQLLocalDB`.

## Run
```powershell
dotnet restore StockPilot.sln
dotnet build StockPilot.sln
dotnet run --project src/StockPilot.Desktop/StockPilot.Desktop.csproj
```

The starter uses `EnsureCreatedAsync` for a convenient first run. Before production, switch to EF Core migrations. WPF is Windows-only. This is a working foundation; purchase/sales workflows, full stock ledger, barcode hardware, reporting and backup are planned extensions.


## Navigation and Archive (v1.1)

- Sidebar navigation now opens Dashboard, Products, Categories, Warehouses, Stock Movements, Suppliers, Customers and Archive.
- Archive is a soft-delete workflow: archived products remain in SQL Server with `IsActive = false`.
- Select an archived product and choose **Restore selected** to return it to the active catalog.
- Categories, Warehouses, Stock Movements, Suppliers and Customers currently provide database-backed read-only overview pages; create/edit workflows for those modules are planned for subsequent iterations.
