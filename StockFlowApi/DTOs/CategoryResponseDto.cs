namespace StockFlowApi.DTOs
{
    public class CategoryResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public int TotalProducts { get; set; } // p.Products.Count
    }
}
