using SQLite;

namespace MauiChartingSample.Models
{
    [Table("SalesData")]
    public class SalesDataEntry
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [Indexed]
        public string ProductName { get; set; } = string.Empty;

        [Indexed]
        public DateTime SaleDate { get; set; }

        public double SalesAmount { get; set; }

        public int Quantity { get; set; }
    }
}
