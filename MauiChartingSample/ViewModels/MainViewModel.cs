using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace MauiChartingSample.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        [ObservableProperty]
        private int count;

        [ObservableProperty]
        private string counterText = "Click me";

        [RelayCommand]
        private async Task IncrementCounter()
        {
            Count++;

            if (Count == 1)
                CounterText = $"Clicked {Count} time";
            else
                CounterText = $"Clicked {Count} times";

            // Announce for accessibility
            await Task.Run(() => SemanticScreenReader.Announce(CounterText));
        }
    }
}
