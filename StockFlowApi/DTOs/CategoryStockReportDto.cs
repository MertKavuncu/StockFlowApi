namespace StockFlowApi.DTOs
{
    public class CategoryStockReportDto
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = "";
        public int ProductCount { get; set; }
        public int TotalStock { get; set; }
        public decimal TotalValue { get; set; }
    }
}
