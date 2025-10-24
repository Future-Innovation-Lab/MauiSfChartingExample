using CommunityToolkit.Mvvm.ComponentModel;

namespace MauiChartingSample.ViewModels
{
    public partial class GaugeDemoViewModel : ObservableObject
    {
        [ObservableProperty]
        private string title = "Performance Gauge";

        [ObservableProperty]
        private double gaugeValue = 65;
    }
}
