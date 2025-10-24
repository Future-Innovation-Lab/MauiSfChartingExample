using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiChartingSample.Models;
using MauiChartingSample.Services;
using System.Collections.ObjectModel;

namespace MauiChartingSample.ViewModels
{
    public partial class ComplexLineGraphDemoViewModel : ObservableObject
    {
        private readonly IChartDataService _chartDataService;

        [ObservableProperty]
        private string title = "Complex Sales Analytics";

        [ObservableProperty]
        private TimeRange selectedTimeRange = TimeRange.Daily;

        [ObservableProperty]
        private bool isLoading;

        [ObservableProperty]
        private string chartSubtitle = "Last 30 Days";

        [ObservableProperty]
        private ObservableCollection<TimeSeriesDataPoint> productAData = new();

        [ObservableProperty]
        private ObservableCollection<TimeSeriesDataPoint> productBData = new();

        [ObservableProperty]
        private ObservableCollection<TimeSeriesDataPoint> productCData = new();

        [ObservableProperty]
        private ObservableCollection<TimeSeriesDataPoint> productDData = new();

        public ComplexLineGraphDemoViewModel(IChartDataService chartDataService)
        {
            _chartDataService = chartDataService ?? throw new ArgumentNullException(nameof(chartDataService));
            System.Diagnostics.Debug.WriteLine("ComplexLineGraphDemoViewModel created");
        }

        [RelayCommand]
        private async Task SelectTimeRange(string timeRange)
        {
            if (Enum.TryParse<TimeRange>(timeRange, out var range))
            {
                SelectedTimeRange = range;
                await LoadDataAsync();
            }
        }

        [RelayCommand]
        private async Task RefreshData()
        {
            await LoadDataAsync();
        }

        private async Task LoadDataAsync()
        {
            try
            {
                IsLoading = true;

                var salesData = await _chartDataService.GetSalesDataAsync(SelectedTimeRange);

                // Clear existing data
                ProductAData.Clear();
                ProductBData.Clear();
                ProductCData.Clear();
                ProductDData.Clear();

                // Load new data by product name to ensure correct assignment
                var productA = salesData.FirstOrDefault(p => p.ProductName == "Product A");
                if (productA != null)
                {
                    foreach (var point in productA.DataPoints)
                        ProductAData.Add(point);
                }

                var productB = salesData.FirstOrDefault(p => p.ProductName == "Product B");
                if (productB != null)
                {
                    foreach (var point in productB.DataPoints)
                        ProductBData.Add(point);
                }

                var productC = salesData.FirstOrDefault(p => p.ProductName == "Product C");
                if (productC != null)
                {
                    foreach (var point in productC.DataPoints)
                        ProductCData.Add(point);
                }

                var productD = salesData.FirstOrDefault(p => p.ProductName == "Product D");
                if (productD != null)
                {
                    foreach (var point in productD.DataPoints)
                        ProductDData.Add(point);
                }

                // Update subtitle
                ChartSubtitle = SelectedTimeRange switch
                {
                    TimeRange.Daily => "Last 30 Days",
                    TimeRange.Weekly => "Last 12 Weeks",
                    TimeRange.Monthly => "Last 12 Months",
                    _ => "Data View"
                };
            }
            catch (Exception ex)
            {
                // In production, use proper logging
                System.Diagnostics.Debug.WriteLine($"Error loading data: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
                
                // Show error to user
                ChartSubtitle = $"Error: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }

        public bool IsDailySelected => SelectedTimeRange == TimeRange.Daily;
        public bool IsWeeklySelected => SelectedTimeRange == TimeRange.Weekly;
        public bool IsMonthlySelected => SelectedTimeRange == TimeRange.Monthly;

        partial void OnSelectedTimeRangeChanged(TimeRange value)
        {
            OnPropertyChanged(nameof(IsDailySelected));
            OnPropertyChanged(nameof(IsWeeklySelected));
            OnPropertyChanged(nameof(IsMonthlySelected));
        }
    }
}
