using MauiChartingSample.Models;

namespace MauiChartingSample.Services
{
    public interface IChartDataService
    {
        Task<List<ProductSalesData>> GetSalesDataAsync(TimeRange timeRange);
    }
}
