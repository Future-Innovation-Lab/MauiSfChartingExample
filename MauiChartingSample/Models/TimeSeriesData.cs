using CommunityToolkit.Mvvm.ComponentModel;

namespace MauiChartingSample.Models
{
    public enum TimeRange
    {
        Daily,
        Weekly,
        Monthly
    }

    public partial class TimeSeriesDataPoint : ObservableObject
    {
        [ObservableProperty]
        private string label = string.Empty;

        [ObservableProperty]
        private DateTime date;

        [ObservableProperty]
        private double value;
    }

    public class ProductSalesData
    {
        public string ProductName { get; set; } = string.Empty;
        public List<TimeSeriesDataPoint> DataPoints { get; set; } = new();
    }
}
