using MauiChartingSample.ViewModels;

namespace MauiChartingSample.Views
{
    public partial class GaugeDemoView : ContentPage
    {
        public GaugeDemoView(GaugeDemoViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}
