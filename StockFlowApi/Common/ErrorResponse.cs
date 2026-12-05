namespace StockFlowApi.Common
{
    public class ErrorResponse
    {
        public int StatusCode { get; set; } = 400;
        public string Message { get; set; } = "";
    }
}
