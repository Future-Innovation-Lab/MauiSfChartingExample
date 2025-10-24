using Microsoft.Extensions.Logging;
using MauiChartingSample.ViewModels;
using MauiChartingSample.Views;
using MauiChartingSample.Services;
using Syncfusion.Maui.Core.Hosting;

namespace MauiChartingSample
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureSyncfusionCore()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            // Register Services
            builder.Services.AddSingleton<IChartDataService, ChartDataService>();

            // Register ViewModels
            builder.Services.AddTransient<ChartDemoViewModel>();
            builder.Services.AddTransient<ComplexLineGraphDemoViewModel>();
            builder.Services.AddTransient<GaugeDemoViewModel>();

            // Register Views
            builder.Services.AddTransient<ChartDemoView>();
            builder.Services.AddTransient<ComplexLineGraphDemoView>();
            builder.Services.AddTransient<GaugeDemoView>();

            return builder.Build();
        }
    }
}
