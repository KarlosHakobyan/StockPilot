# StockPilot

**StockPilot** is an offline-first Windows desktop inventory management application built with **C# 14, .NET 10, WPF, MVVM, Entity Framework Core, and SQL Server**.

It provides a local workspace for managing a product catalog, monitoring inventory indicators, reviewing reference data, and archiving/restoring products.

> **Project status:** The current version includes a working product-management workflow and database-backed overview pages. Several modules are navigation and read-only foundations; purchasing, sales, and a complete stock ledger are not implemented yet.

---

## Features

### Dashboard
- Active product count
- Low-stock product count
- Warehouse count
- Estimated inventory value based on unit price and on-hand quantity

### Product catalog
- View active products
- Search by product name or SKU
- Add products
- Edit product details
- Archive selected products

### Archive
- View archived products separately from the active catalog
- Search archived products by name or SKU
- Restore a selected product to the active catalog
- Uses soft deletion: archived products remain in the database

### Workspace overview pages
The sidebar provides navigation to:
- Categories
- Warehouses
- Stock Movements
- Suppliers
- Customers

These sections currently display database-backed, read-only overview data. Create, edit, and delete workflows for these modules are planned for future versions.

### Application foundations
- Clean separation into Domain, Application, Infrastructure, and WPF Desktop projects
- MVVM with CommunityToolkit.Mvvm
- Dependency injection and Generic Host
- Entity Framework Core with SQL Server provider
- Serilog rolling file logs
- Starter data on first database initialization
- Unit tests for domain behavior

---

## Technology stack

| Area | Technology |
|---|---|
| Language | C# 14 |
| Platform | .NET 10 |
| Desktop UI | Windows Presentation Foundation (WPF) |
| UI component library | WPF-UI |
| Application pattern | MVVM |
| MVVM toolkit | CommunityToolkit.Mvvm |
| Architecture | Layered / Clean Architecture-inspired |
| ORM | Entity Framework Core 10 |
| Database | Microsoft SQL Server |
| Dependency injection / hosting | Microsoft.Extensions.Hosting |
| Logging | Serilog |
| Unit testing | xUnit |

Package versions are centrally managed in `Directory.Packages.props`.

---

## Solution structure

```text
StockPilot/
├── src/
│   ├── StockPilot.Domain/
│   │   └── Entities and core business concepts
│   │
│   ├── StockPilot.Application/
│   │   ├── Abstractions/
│   │   ├── DTOs/
│   │   └── Application contracts
│   │
│   ├── StockPilot.Infrastructure/
│   │   ├── Persistence/
│   │   ├── Services/
│   │   └── Dependency injection registration
│   │
│   └── StockPilot.Desktop/
│       ├── Views/
│       ├── ViewModels/
│       ├── Resources/
│       ├── App.xaml
│       └── MainWindow.xaml
│
├── tests/
│   └── StockPilot.Domain.Tests/
│
├── docs/
├── Directory.Build.props
├── Directory.Packages.props
├── global.json
└── StockPilot.sln
```

### Project responsibilities

- **StockPilot.Domain** — domain entities and business behavior. It has no dependency on the UI or database implementation.
- **StockPilot.Application** — application contracts, DTOs, and abstractions consumed by the UI and infrastructure.
- **StockPilot.Infrastructure** — EF Core `DbContext`, SQL Server persistence, data initialization, and service implementations.
- **StockPilot.Desktop** — WPF application, XAML views, ViewModels, navigation, dependency-injection composition root, and startup lifecycle.
- **StockPilot.Domain.Tests** — unit tests for domain behavior.

### Dependency direction

```text
StockPilot.Desktop ───────> StockPilot.Application
        │
        └─────────────────> StockPilot.Infrastructure

StockPilot.Infrastructure ─> StockPilot.Application
StockPilot.Infrastructure ─> StockPilot.Domain
StockPilot.Application ─────> StockPilot.Domain

StockPilot.Domain ──────────> no project dependencies
```

The WPF Desktop project references Infrastructure to register concrete implementations at application startup. The UI accesses application functionality through application abstractions.

---

## Requirements

- Windows 10 or Windows 11
- .NET 10 SDK
- Visual Studio 2022 with the **.NET desktop development** workload, or another environment capable of building WPF projects
- SQL Server LocalDB or SQL Server Express / SQL Server
- SQL Server instance available to the Windows user running the application

WPF is a Windows-only desktop framework.

---

## Configuration

The default connection string is configured in:

`src/StockPilot.Desktop/appsettings.json`

```json
{
  "ConnectionStrings": {
    "StockPilot": "Server=(localdb)\\MSSQLLocalDB;Database=StockPilotDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
  }
}
```

The default configuration uses **SQL Server LocalDB**.

If you use SQL Server Express or another SQL Server instance, update the `StockPilot` connection string. For example:

```json
{
  "ConnectionStrings": {
    "StockPilot": "Server=.\\SQLEXPRESS;Database=StockPilotDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
  }
}
```

Use the correct server/instance name for your machine. Do not commit credentials or production connection strings to source control.

---

## Getting started

### 1. Clone the repository

```powershell
git clone <your-repository-url>
cd StockPilot
```

### 2. Restore dependencies

```powershell
dotnet restore StockPilot.sln
```

### 3. Build the solution

```powershell
dotnet build StockPilot.sln
```

### 4. Run the WPF application

```powershell
dotnet run --project src/StockPilot.Desktop/StockPilot.Desktop.csproj
```

Alternatively, open `StockPilot.sln` in Visual Studio and set **StockPilot.Desktop** as the startup project.

### 5. First launch and database initialization

At startup, StockPilot initializes the database using EF Core `EnsureCreatedAsync`. If the product table is empty, the application inserts sample categories, warehouses, suppliers, a customer, and sample products.

The application therefore requires a reachable SQL Server instance on first launch and subsequent launches.

> **Database note:** `EnsureCreatedAsync` is used for this starter version. It is not a substitute for a migration-based schema lifecycle. EF Core migrations should be introduced before evolving the schema in a production deployment. Do not mix `EnsureCreated` and migrations for the same database.

---

## Tests

Run the test suite with:

```powershell
dotnet test StockPilot.sln
```

The current test project focuses on domain behavior. Additional application and infrastructure integration tests are planned.

---

## Logging

Serilog writes rolling log files under the current Windows user's local application data directory:

```text
%LOCALAPPDATA%\StockPilot\logs\
```

These logs can help diagnose startup and runtime issues.

---

## Current scope and roadmap

| Module | Current status |
|---|---|
| Dashboard | Implemented |
| Products | Add, edit, search, archive |
| Archive | Search and restore archived products |
| Categories | Read-only overview |
| Warehouses | Read-only overview |
| Stock Movements | Read-only overview |
| Suppliers | Read-only overview |
| Customers | Read-only overview |
| Purchases | Planned |
| Sales | Planned |
| Invoices | Planned |
| Full stock transaction workflow | Planned |
| Reports and exports | Planned |
| Database migrations | Planned |
| Automated database backup / restore | Planned |
| Expanded unit and integration tests | Planned |

### Potential next improvements

1. Add full CRUD workflows for categories, warehouses, suppliers, and customers.
2. Implement inventory receiving, issuing, transfers, and an auditable stock ledger.
3. Add purchase orders, sales orders, and invoice workflows with transactional consistency.
4. Replace `EnsureCreatedAsync` with EF Core migrations.
5. Add validation, exception handling, and user-friendly database connectivity diagnostics.
6. Add integration tests using a dedicated test database.
7. Add backup/restore, reporting, and export capabilities.
8. Complete application-wide theme switching and accessibility refinements.

---

## Architecture principles

The project is intended to demonstrate practical desktop application engineering:

- Separation of business rules from persistence and UI concerns
- Dependency inversion through application abstractions
- MVVM for WPF presentation logic
- Asynchronous database access
- Soft-delete behavior for product archival
- Centralized package version management
- Testable domain behavior

The architecture will evolve as new use cases are introduced. Abstractions and design patterns should be added when they solve a concrete problem rather than for ceremony.

---

## License

No license has been added yet. Unless a license is included in the repository, all rights are reserved by the project author.

## Author
Karlos Hakobyan
