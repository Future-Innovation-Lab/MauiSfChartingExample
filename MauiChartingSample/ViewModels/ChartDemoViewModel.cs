using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace MauiChartingSample.ViewModels
{
    public partial class ChartDemoViewModel : ObservableObject
    {
        [ObservableProperty]
        private string title = "Sales Performance Chart";

        [ObservableProperty]
        private ObservableCollection<ChartDataPoint> productASales = new();

        [ObservableProperty]
        private ObservableCollection<ChartDataPoint> productBSales = new();

        [ObservableProperty]
        private ObservableCollection<ChartDataPoint> productCSales = new();

        public ChartDemoViewModel()
        {
            LoadChartData();
        }

        private void LoadChartData()
        {
            // Product A Sales
            ProductASales = new ObservableCollection<ChartDataPoint>
            {
                new ChartDataPoint { Category = "Jan", Value = 20 },
                new ChartDataPoint { Category = "Feb", Value = 35 },
                new ChartDataPoint { Category = "Mar", Value = 45 },
                new ChartDataPoint { Category = "Apr", Value = 30 },
                new ChartDataPoint { Category = "May", Value = 50 },
                new ChartDataPoint { Category = "Jun", Value = 60 }
            };

            // Product B Sales
            ProductBSales = new ObservableCollection<ChartDataPoint>
            {
                new ChartDataPoint { Category = "Jan", Value = 15 },
                new ChartDataPoint { Category = "Feb", Value = 25 },
                new ChartDataPoint { Category = "Mar", Value = 40 },
                new ChartDataPoint { Category = "Apr", Value = 45 },
                new ChartDataPoint { Category = "May", Value = 55 },
                new ChartDataPoint { Category = "Jun", Value = 50 }
            };

            // Product C Sales
            ProductCSales = new ObservableCollection<ChartDataPoint>
            {
                new ChartDataPoint { Category = "Jan", Value = 30 },
                new ChartDataPoint { Category = "Feb", Value = 28 },
                new ChartDataPoint { Category = "Mar", Value = 35 },
                new ChartDataPoint { Category = "Apr", Value = 38 },
                new ChartDataPoint { Category = "May", Value = 42 },
                new ChartDataPoint { Category = "Jun", Value = 48 }
            };
        }

        [RelayCommand]
        private async Task RefreshData()
        {
            // Simulate data refresh
            await Task.Delay(500);
            
            var random = new Random();
            
            foreach (var item in ProductASales)
            {
                item.Value = random.Next(10, 70);
            }
            
            foreach (var item in ProductBSales)
            {
                item.Value = random.Next(10, 70);
            }
            
            foreach (var item in ProductCSales)
            {
                item.Value = random.Next(10, 70);
            }
        }
    }

    public partial class ChartDataPoint : ObservableObject
    {
        [ObservableProperty]
        private string category = string.Empty;

        [ObservableProperty]
        private double value;
    }
}
