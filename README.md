# MAUI Charting Sample Solution

A comprehensive .NET MAUI application demonstrating **Syncfusion Charts and Gauges** for data visualization. This project showcases MVVM architecture, SQLite data persistence, and advanced charting capabilities.

> **⚠️ Educational Use Only**: This solution is provided for educational and demonstration purposes only. It demonstrates the integration and usage of Syncfusion components in a .NET MAUI application.

## 📊 Features

### Chart Demonstrations
- **Simple Multi-Series Line Chart**: Basic 3-product sales visualization
- **Advanced Analytics Chart**: 4-product time-series with Daily, Weekly, and Monthly aggregations
- **Radial Gauge**: Red-Orange-Green KPI gauge with color zones and smooth animations

### Technical Highlights
- ✅ **MVVM Architecture**: Clean separation using CommunityToolkit.Mvvm
- ✅ **SQLite Persistence**: Local database with 365 days of simulated sales data
- ✅ **Data Caching**: Optimized performance with lazy-loaded cached datasets
- ✅ **Dependency Injection**: Full DI setup with Microsoft.Extensions.DependencyInjection
- ✅ **Responsive UI**: Shell-based navigation with tabbed interface

## 🎨 Syncfusion Components Used

### Charts (Syncfusion.Maui.Charts v31.2.3)
- `SfCartesianChart` - Multi-series line charts
- `LineSeries` - Time-series data visualization
- `NumericalAxis` & `DateTimeAxis` - Chart axes with customization
- `ChartLegend` - Interactive legend placement

### Gauges (Syncfusion.Maui.Gauges v31.2.3)
- `SfRadialGauge` - Radial gauge with arc configuration
- `RadialAxis` - Configurable scale and intervals
- `RadialRange` - Color zones (Red 0-33, Orange 33-66, Green 66-100)
- `NeedlePointer` - Animated pointer with easing functions
- `GaugeAnnotation` - Center value display

## 🚀 Getting Started

### Prerequisites
- **.NET 9 SDK** ([Download](https://dotnet.microsoft.com/download/dotnet/9.0))
- **Visual Studio 2022** (v17.12 or later) with MAUI workload
- **Syncfusion Community License** (see activation steps below)

### Installation

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd MauiChartingSampleSln
   ```

2. **Restore NuGet packages**
   ```bash
   dotnet restore
   ```

3. **Activate Syncfusion License** (see below)

4. **Build the solution**
   ```bash
   dotnet build
   ```

5. **Run the application**
   ```bash
   dotnet run -f net9.0-windows10.0.19041.0
   ```

## 🔑 Activating Syncfusion Community License

Syncfusion offers a **FREE Community License** for individual developers and small businesses with less than $1 million USD in annual gross revenue.

### Step 1: Register for Community License

1. Visit [Syncfusion Community License](https://www.syncfusion.com/products/communitylicense)
2. Click **"Claim Free License"**
3. Fill out the registration form with:
   - Valid email address
   - Company/Organization details
   - Revenue information (must be <$1M USD)
4. Accept the license terms
5. Submit and check your email for the license key

### Step 2: Activate the License in Your App

Once you receive your license key via email, add it to your application:

**Option A: In `MauiProgram.cs` (Recommended)**

```csharp
public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        // Register Syncfusion license
        Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("YOUR_LICENSE_KEY_HERE");
        
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            // ... rest of configuration
    }
}
```

**Option B: In `App.xaml.cs`**

```csharp
public partial class App : Application
{
    public App()
    {
        // Register Syncfusion license
        Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("YOUR_LICENSE_KEY_HERE");
        
        InitializeComponent();
        MainPage = new AppShell();
    }
}
```

### Step 3: Verify Activation

Build and run the application. If the license is valid, you won't see any license warning dialogs.

**Important Notes:**
- Replace `"YOUR_LICENSE_KEY_HERE"` with your actual license key
- Keep your license key secure (don't commit to public repositories)
- Consider using environment variables or secure configuration for production apps
- License keys are version-specific and must match your Syncfusion package version

### Troubleshooting License Issues

If you see license warnings:
1. Verify the license key is correct (no extra spaces or line breaks)
2. Ensure `RegisterLicense()` is called **before** any Syncfusion components are used
3. Check that your license version matches the NuGet package version (v31.2.3)
4. For version mismatches, either update packages or request a new license key

## 📂 Project Structure

```
MauiChartingSampleSln/
├── MauiChartingSample/
│   ├── Models/
│   │   ├── SalesDataEntry.cs        # SQLite entity model
│   │   └── TimeSeriesData.cs        # Chart data model
│   ├── ViewModels/
│   │   ├── MainViewModel.cs         # Home page ViewModel
│   │   ├── ChartDemoViewModel.cs    # Simple chart ViewModel
│   │   ├── ComplexLineGraphDemoViewModel.cs  # Advanced analytics ViewModel
│   │   └── GaugeDemoViewModel.cs    # Gauge demo ViewModel
│   ├── Views/
│   │   ├── MainPage.xaml            # Counter demo page
│   │   ├── ChartDemoView.xaml       # 3-product line chart
│   │   ├── ComplexLineGraphDemoView.xaml  # 4-product analytics
│   │   └── GaugeDemoView.xaml       # Radial gauge demo
│   ├── Services/
│   │   ├── IChartDataService.cs     # Service interface
│   │   └── ChartDataService.cs      # SQLite data service
│   ├── Resources/                   # Images, fonts, styles
│   ├── Platforms/                   # Platform-specific code
│   ├── MauiProgram.cs              # DI and app configuration
│   └── AppShell.xaml               # Shell navigation
└── README.md
```

## 🎯 Application Features

### 1. Home Page (MainPage)
- Simple counter demonstration
- MVVM pattern with `IRelayCommand`
- Basic UI layout showcase

### 2. Chart Demo View
- **3 Product Lines**: Product A, B, and C sales over 30 days
- **Static Data**: Pre-generated sample data
- **Legend**: Interactive chart legend
- **Smooth Rendering**: Optimized line series

### 3. Advanced Analytics View
- **4 Product Lines**: Products A, B, C, and D
- **Time Range Selection**:
  - **Daily**: 365 days of granular data
  - **Weekly**: 52 weeks aggregated (Monday-based)
  - **Monthly**: 12 months summarized
- **SQLite Backend**: Persistent data storage
- **Data Caching**: Loads once per time range
- **LINQ Queries**: Reliable DateTime filtering

### 4. Gauge Demo View
- **Radial Gauge**: 180° arc (half-circle)
- **Color Zones**:
  - 🔴 Red (0-33): "Low - Needs Attention"
  - 🟠 Orange (33-66): "Medium - Monitor"
  - 🟢 Green (66-100): "High - Excellent"
- **Interactive Controls**:
  - Random value generation
  - Preset values (Low, Medium, High)
- **Smooth Animation**: 800ms cubic easing
- **Status Display**: Real-time status text updates

## 💾 Database Schema

### SalesDataEntry Table
```sql
CREATE TABLE SalesDataEntry (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    ProductName TEXT NOT NULL,
    SaleDate DATETIME NOT NULL,
    SaleAmount REAL NOT NULL
);
```

**Data Generation:**
- 365 days of historical data
- 4 products (A, B, C, D)
- 1,460 total records (365 × 4)
- Random sales amounts with product-specific baselines

**Database Location:**
- Path: `FileSystem.AppDataDirectory/salesdata.db`
- Windows: `%LOCALAPPDATA%\Packages\<AppPackage>\LocalState\salesdata.db`

## 🛠️ Technologies & NuGet Packages

### Core Framework
- **.NET 9.0** (Preview)
- **.NET MAUI** - Cross-platform UI framework

### MVVM
- **CommunityToolkit.Mvvm** (8.x)
  - `[ObservableProperty]` source generator
  - `[RelayCommand]` for commands
  - `ObservableObject` base class

### Data Visualization
- **Syncfusion.Maui.Charts** (v31.2.3)
- **Syncfusion.Maui.Gauges** (v31.2.3)

### Data Persistence
- **sqlite-net-pcl** (v1.9.172) - SQLite ORM
- **SQLitePCLRaw.bundle_green** (dependency) - SQLite runtime

### Dependency Injection
- **Microsoft.Extensions.DependencyInjection** (built-in)

## 🔧 Key Implementation Patterns

### MVVM with CommunityToolkit
```csharp
public partial class GaugeDemoViewModel : ObservableObject
{
    [ObservableProperty]
    private double gaugeValue = 50;
    
    [RelayCommand]
    private void UpdateGauge()
    {
        GaugeValue = Random.Shared.Next(0, 101);
    }
}
```

### Dependency Injection
```csharp
// Registration in MauiProgram.cs
builder.Services.AddSingleton<IChartDataService, ChartDataService>();
builder.Services.AddTransient<ComplexLineGraphDemoViewModel>();
builder.Services.AddTransient<ComplexLineGraphDemoView>();

// Constructor injection in ViewModel
public ComplexLineGraphDemoViewModel(IChartDataService chartDataService)
{
    _chartDataService = chartDataService;
}
```

### Data Caching Pattern
```csharp
// Lazy loading with null-coalescing assignment
public async Task<List<TimeSeriesDataPoint>> GetSalesDataAsync(TimeRange range)
{
    return range switch
    {
        TimeRange.Daily => _cachedDailyData ??= await GetDailyDataAsync(),
        TimeRange.Weekly => _cachedWeeklyData ??= await GetWeeklyDataAsync(),
        TimeRange.Monthly => _cachedMonthlyData ??= await GetMonthlyDataAsync(),
        _ => new List<TimeSeriesDataPoint>()
    };
}
```

### SQLite with LINQ
```csharp
// Reliable DateTime filtering with LINQ
var data = await _database.Table<SalesDataEntry>()
    .Where(x => x.SaleDate >= startDate && x.SaleDate <= endDate)
    .ToListAsync();
```

## 📱 Supported Platforms

This sample targets:
- ✅ **Windows** (net9.0-windows10.0.19041.0)
- ✅ **Android** (net9.0-android)
- ✅ **iOS** (net9.0-ios)
- ✅ **macOS Catalyst** (net9.0-maccatalyst)

## ⚖️ License & Usage

### This Sample Project
- **Purpose**: Educational demonstration only
- **Usage**: Learning Syncfusion MAUI components and MVVM architecture
- **Redistribution**: Not recommended for production use

### Syncfusion Components
- **License Required**: Yes (Community or Commercial)
- **Community License**: FREE for qualifying users
- **Eligibility**: 
  - Individual developers
  - Businesses with <$1M USD annual revenue
  - Non-profit organizations
- **Commercial License**: Required for larger organizations

**Learn More:**
- [Syncfusion Licensing FAQ](https://www.syncfusion.com/sales/licensing)
- [Community License Terms](https://www.syncfusion.com/products/communitylicense)
- [Purchase Commercial License](https://www.syncfusion.com/sales/products)

## 📚 Resources

### Syncfusion Documentation
- [MAUI Charts Documentation](https://help.syncfusion.com/maui/cartesian-charts/overview)
- [MAUI Gauges Documentation](https://help.syncfusion.com/maui/radial-gauge/overview)
- [Getting Started Guide](https://help.syncfusion.com/maui/introduction/getting-started)

### .NET MAUI Resources
- [.NET MAUI Documentation](https://learn.microsoft.com/en-us/dotnet/maui/)
- [CommunityToolkit.Mvvm Docs](https://learn.microsoft.com/en-us/dotnet/communitytoolkit/mvvm/)
- [SQLite-net Documentation](https://github.com/praeclarum/sqlite-net)

## 🐛 Known Issues

### MVVMTK0045 Warnings
- **Issue**: Build warnings about AOT compatibility with WinRT scenarios
- **Impact**: Informational only, does not affect functionality
- **Resolution**: For production apps targeting UWP/WinUI 3, use partial properties instead of `[ObservableProperty]` fields

### .NET 9 Preview
- **Issue**: Using preview version of .NET
- **Impact**: May have breaking changes before final release
- **Resolution**: Update to .NET 9 RTM when available

## 🤝 Contributing

This is an educational sample project. Feel free to:
- Fork and experiment
- Learn from the implementation
- Use as a reference for your own projects

**Not Accepting:**
- Pull requests (sample/demo project)
- Feature requests (educational purpose only)

## 📧 Support

For Syncfusion component issues:
- [Syncfusion Support Portal](https://www.syncfusion.com/support/directtrac)
- [Syncfusion Community Forums](https://www.syncfusion.com/forums)

For .NET MAUI questions:
- [Microsoft Q&A](https://learn.microsoft.com/en-us/answers/tags/235/dotnet-maui)
- [.NET MAUI GitHub](https://github.com/dotnet/maui)

---

**Created for educational purposes to demonstrate Syncfusion MAUI Charts and Gauges integration.**

Last Updated: October 2025 | .NET 9.0 | Syncfusion v31.2.3
