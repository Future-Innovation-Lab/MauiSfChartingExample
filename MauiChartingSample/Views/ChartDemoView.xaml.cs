using MauiChartingSample.ViewModels;

namespace MauiChartingSample.Views
{
    public partial class ChartDemoView : ContentPage
    {
        public ChartDemoView(ChartDemoViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}
