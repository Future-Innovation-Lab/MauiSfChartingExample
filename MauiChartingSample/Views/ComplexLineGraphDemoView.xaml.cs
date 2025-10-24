using MauiChartingSample.ViewModels;

namespace MauiChartingSample.Views
{
    public partial class ComplexLineGraphDemoView : ContentPage
    {
        private readonly ComplexLineGraphDemoViewModel _viewModel;
        private bool _hasLoaded = false;

        public ComplexLineGraphDemoView(ComplexLineGraphDemoViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel ?? throw new ArgumentNullException(nameof(viewModel));
            BindingContext = _viewModel;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            
            // Only load data once on first appearance
            if (!_hasLoaded)
            {
                _hasLoaded = true;
                
                // Small delay to ensure UI is fully initialized
                await Task.Delay(100);
                
                // Trigger initial data load
                try
                {
                    if (_viewModel.RefreshDataCommand?.CanExecute(null) == true)
                    {
                        await _viewModel.RefreshDataCommand.ExecuteAsync(null);
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error loading initial data: {ex.Message}");
                }
            }
        }
    }
}
