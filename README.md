# CarSales
WPF desktop application for analyzing car sales data from XML files.

## Features
- Load XML file with car sales data from disk
- Display all sales records in a sortable table
- Calculate total prices (with and without VAT) for weekend sales, grouped by car model

## Tech stack
- C# / WPF / .NET
- MVVM pattern (ViewModelBase, RelayCommand)
- Dependency Injection via Microsoft.Extensions.DependencyInjection
- Async XML loading (non-blocking UI)
- Interface-based service layer (ICarDataService)
- xUnit unit tests for price parsing

## How to run
1. Clone the repository
2. Open `CarSales.sln` in Visual Studio 2022
3. Build the solution (Ctrl+Shift+B)
4. Run the project (F5)
5. Click "Load XML" and select the included `sales.xml` file
6. Click "Weekend Sales" to see the summary

## Project structure
- `Models/` — CarSale, WeekendCarSales
- `ViewModels/` — MainViewModel, WeekendSalesViewModel, ViewModelBase, RelayCommand
- `Services/` — ICarDataService, XmlCarDataService
- `sales.xml` — sample data file