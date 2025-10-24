using MauiChartingSample.Models;
using SQLite;

namespace MauiChartingSample.Services
{
    public class ChartDataService : IChartDataService
    {
        private readonly SQLiteAsyncConnection _database;
        private readonly string _dbPath;
        private bool _isInitialized = false;
        private readonly Random _random = new Random(42); // Fixed seed for consistent data
        
        // Cache for loaded data
        private List<ProductSalesData>? _cachedDailyData;
        private List<ProductSalesData>? _cachedWeeklyData;
        private List<ProductSalesData>? _cachedMonthlyData;

        public ChartDataService()
        {
            try
            {
                _dbPath = Path.Combine(FileSystem.AppDataDirectory, "salesdata.db");
                System.Diagnostics.Debug.WriteLine($"Database path: {_dbPath}");
                
                // Ensure directory exists
                var directory = Path.GetDirectoryName(_dbPath);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }
                
                _database = new SQLiteAsyncConnection(_dbPath);
                System.Diagnostics.Debug.WriteLine("ChartDataService created successfully");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in ChartDataService constructor: {ex.Message}");
                throw;
            }
        }

        private async Task InitializeAsync()
        {
            if (_isInitialized) return;

            try
            {
                await _database.CreateTableAsync<SalesDataEntry>();

                // Check if we need to generate initial data
                var count = await _database.Table<SalesDataEntry>().CountAsync();
                if (count == 0)
                {
                    System.Diagnostics.Debug.WriteLine("Generating initial sales data...");
                    await GenerateAndStoreInitialDataAsync();
                    System.Diagnostics.Debug.WriteLine($"Generated {await _database.Table<SalesDataEntry>().CountAsync()} sales records");
                }

                _isInitialized = true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error initializing database: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Database path: {_dbPath}");
                throw;
            }
        }

        private async Task GenerateAndStoreInitialDataAsync()
        {
            // Generate 365 days of data for 4 products
            var products = new[] { "Product A", "Product B", "Product C", "Product D" };
            var baseValues = new Dictionary<string, int>
            {
                { "Product A", 2500 },
                { "Product B", 2000 },
                { "Product C", 3000 },
                { "Product D", 1800 }
            };

            var entries = new List<SalesDataEntry>();
            var endDate = DateTime.Today;
            var startDate = endDate.AddDays(-364);

            foreach (var product in products)
            {
                var baseValue = baseValues[product];
                var currentDate = startDate;

                while (currentDate <= endDate)
                {
                    // Generate realistic sales data with trends and variations
                    var dayOfWeek = currentDate.DayOfWeek;
                    var weekendMultiplier = (dayOfWeek == DayOfWeek.Saturday || dayOfWeek == DayOfWeek.Sunday) ? 1.3 : 1.0;
                    var seasonalFactor = 1.0 + (0.2 * Math.Sin((currentDate.DayOfYear / 365.0) * 2 * Math.PI));
                    var randomVariation = 0.8 + (_random.NextDouble() * 0.4); // 0.8 to 1.2

                    var salesAmount = baseValue * weekendMultiplier * seasonalFactor * randomVariation;
                    var quantity = (int)(salesAmount / (baseValue / 10.0));

                    entries.Add(new SalesDataEntry
                    {
                        ProductName = product,
                        SaleDate = currentDate,
                        SalesAmount = Math.Round(salesAmount, 2),
                        Quantity = quantity
                    });

                    currentDate = currentDate.AddDays(1);
                }
            }

            // Insert all entries in batch
            await _database.InsertAllAsync(entries);
        }

        public async Task<List<ProductSalesData>> GetSalesDataAsync(TimeRange timeRange)
        {
            await InitializeAsync();

            return timeRange switch
            {
                TimeRange.Daily => _cachedDailyData ??= await GetDailyDataAsync(),
                TimeRange.Weekly => _cachedWeeklyData ??= await GetWeeklyDataAsync(),
                TimeRange.Monthly => _cachedMonthlyData ??= await GetMonthlyDataAsync(),
                _ => _cachedDailyData ??= await GetDailyDataAsync()
            };
        }
        private async Task<List<ProductSalesData>> GetDailyDataAsync()
        {
            try
            {
                // Get last 30 days
                var endDate = DateTime.Today;
                var startDate = endDate.AddDays(-29);

                System.Diagnostics.Debug.WriteLine($"Daily query: {startDate:yyyy-MM-dd} to {endDate:yyyy-MM-dd}");

                // Use LINQ query instead of raw SQL for better DateTime handling
                var allData = await _database.Table<SalesDataEntry>()
                    .Where(x => x.SaleDate >= startDate && x.SaleDate <= endDate)
                    .ToListAsync();

                System.Diagnostics.Debug.WriteLine($"Daily query returned {allData.Count} raw records");

                if (allData.Count == 0)
                {
                    var totalCount = await _database.Table<SalesDataEntry>().CountAsync();
                    System.Diagnostics.Debug.WriteLine($"Total records in database: {totalCount}");
                    
                    if (totalCount > 0)
                    {
                        var firstRecord = await _database.Table<SalesDataEntry>().FirstAsync();
                        var lastRecord = await _database.Table<SalesDataEntry>().OrderByDescending(x => x.SaleDate).FirstAsync();
                        System.Diagnostics.Debug.WriteLine($"First record: {firstRecord.ProductName}, {firstRecord.SaleDate:yyyy-MM-dd}, ${firstRecord.SalesAmount}");
                        System.Diagnostics.Debug.WriteLine($"Last record: {lastRecord.ProductName}, {lastRecord.SaleDate:yyyy-MM-dd}, ${lastRecord.SalesAmount}");
                    }
                }

                // Group by product and date in memory
                var grouped = allData
                    .GroupBy(x => new { x.ProductName, Date = x.SaleDate.Date })
                    .Select(g => new
                    {
                        g.Key.ProductName,
                        g.Key.Date,
                        TotalSales = g.Sum(x => x.SalesAmount)
                    })
                    .OrderBy(x => x.ProductName)
                    .ThenBy(x => x.Date)
                    .ToList();

                var productGroups = grouped.GroupBy(x => x.ProductName);
                var result = new List<ProductSalesData>();

                foreach (var group in productGroups)
                {
                    var dataPoints = group.Select(item => new TimeSeriesDataPoint
                    {
                        Label = item.Date.ToString("MM/dd"),
                        Date = item.Date,
                        Value = Math.Round(item.TotalSales, 2)
                    }).ToList();

                    result.Add(new ProductSalesData
                    {
                        ProductName = group.Key,
                        DataPoints = dataPoints
                    });
                }

                System.Diagnostics.Debug.WriteLine($"Returning {result.Count} products with data");
                return result;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in GetDailyDataAsync: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack: {ex.StackTrace}");
                throw;
            }
        }

        private async Task<List<ProductSalesData>> GetWeeklyDataAsync()
        {
            try
            {
                // Get last 12 complete weeks (84 days = 12 weeks exactly)
                var endDate = DateTime.Today;
                var startDate = endDate.AddDays(-83); // Last 12 weeks

                // Use LINQ query
                var allData = await _database.Table<SalesDataEntry>()
                    .Where(x => x.SaleDate >= startDate && x.SaleDate <= endDate)
                    .ToListAsync();

                System.Diagnostics.Debug.WriteLine($"Weekly query returned {allData.Count} raw records for date range {startDate:yyyy-MM-dd} to {endDate:yyyy-MM-dd}");

                // Group by product and week in memory
                // Calculate week start as Monday (more standard for business weeks)
                var grouped = allData
                    .GroupBy(x => new 
                    { 
                        x.ProductName, 
                        WeekStart = GetWeekStart(x.SaleDate)
                    })
                    .Select(g => new
                    {
                        g.Key.ProductName,
                        g.Key.WeekStart,
                        TotalSales = g.Sum(x => x.SalesAmount)
                    })
                    .OrderBy(x => x.ProductName)
                    .ThenBy(x => x.WeekStart)
                    .ToList();

                System.Diagnostics.Debug.WriteLine($"Grouped into {grouped.Count} week/product combinations");

                var productGroups = grouped.GroupBy(x => x.ProductName);
                var result = new List<ProductSalesData>();

                foreach (var group in productGroups)
                {
                    var dataPoints = group.Select((item, index) => new TimeSeriesDataPoint
                    {
                        Label = $"Week {index + 1}",
                        Date = item.WeekStart,
                        Value = Math.Round(item.TotalSales, 2)
                    }).ToList();

                    result.Add(new ProductSalesData
                    {
                        ProductName = group.Key,
                        DataPoints = dataPoints
                    });
                }

                System.Diagnostics.Debug.WriteLine($"Returning {result.Count} products with weekly data");
                return result;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in GetWeeklyDataAsync: {ex.Message}");
                throw;
            }
        }

        private async Task<List<ProductSalesData>> GetMonthlyDataAsync()
        {
            try
            {
                // Get last 12 months
                var endDate = DateTime.Today;
                var startDate = new DateTime(endDate.Year, endDate.Month, 1).AddMonths(-11);

                // Use LINQ query
                var allData = await _database.Table<SalesDataEntry>()
                    .Where(x => x.SaleDate >= startDate && x.SaleDate <= endDate)
                    .ToListAsync();

                System.Diagnostics.Debug.WriteLine($"Monthly query returned {allData.Count} raw records");

                // Group by product and month in memory
                var grouped = allData
                    .GroupBy(x => new 
                    { 
                        x.ProductName, 
                        MonthStart = new DateTime(x.SaleDate.Year, x.SaleDate.Month, 1)
                    })
                    .Select(g => new
                    {
                        g.Key.ProductName,
                        g.Key.MonthStart,
                        TotalSales = g.Sum(x => x.SalesAmount)
                    })
                    .OrderBy(x => x.ProductName)
                    .ThenBy(x => x.MonthStart)
                    .ToList();

                var productGroups = grouped.GroupBy(x => x.ProductName);
                var result = new List<ProductSalesData>();

                foreach (var group in productGroups)
                {
                    var dataPoints = group.Select(item => new TimeSeriesDataPoint
                    {
                        Label = item.MonthStart.ToString("MMM yyyy"),
                        Date = item.MonthStart,
                        Value = Math.Round(item.TotalSales, 2)
                    }).ToList();

                    result.Add(new ProductSalesData
                    {
                        ProductName = group.Key,
                        DataPoints = dataPoints
                    });
                }

                System.Diagnostics.Debug.WriteLine($"Returning {result.Count} products with monthly data");
                return result;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in GetMonthlyDataAsync: {ex.Message}");
                throw;
            }
        }

        private List<ProductSalesData> GroupByProduct<T>(
            List<T> results, 
            Func<T, string> labelSelector,
            Func<T, DateTime> dateSelector) where T : SalesResultBase
        {
            var productGroups = results.GroupBy(r => r.ProductName);
            var productSalesData = new List<ProductSalesData>();

            foreach (var group in productGroups)
            {
                var dataPoints = group.Select(item => new TimeSeriesDataPoint
                {
                    Label = labelSelector(item),
                    Date = dateSelector(item),
                    Value = Math.Round(item.TotalSales, 2)
                }).ToList();

                productSalesData.Add(new ProductSalesData
                {
                    ProductName = group.Key,
                    DataPoints = dataPoints
                });
            }

            return productSalesData;
        }

        private DateTime GetWeekStart(DateTime date)
        {
            // Get the start of the week (Monday)
            var dayOfWeek = (int)date.DayOfWeek;
            var daysToSubtract = dayOfWeek == 0 ? 6 : dayOfWeek - 1; // Sunday = 0, so treat as end of week
            return date.Date.AddDays(-daysToSubtract);
        }

        private int GetWeekNumber(DateTime date)
        {
            var jan1 = new DateTime(date.Year, 1, 1);
            var days = (date - jan1).Days;
            return (days / 7) + 1;
        }


        // Query result classes
        public class SalesResultBase
        {
            public string ProductName { get; set; } = string.Empty;
            public double TotalSales { get; set; }
        }

        public class DailySalesResult : SalesResultBase
        {
            public DateTime Date { get; set; }
        }

        public class WeeklySalesResult : SalesResultBase
        {
            public string WeekKey { get; set; } = string.Empty;
            public DateTime WeekStart { get; set; }
        }

        public class MonthlySalesResult : SalesResultBase
        {
            public string MonthKey { get; set; } = string.Empty;
            public DateTime MonthStart { get; set; }
        }
    }
}
