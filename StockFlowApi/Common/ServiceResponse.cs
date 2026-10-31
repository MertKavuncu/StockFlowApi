namespace StockFlowApi.Common
{
    public class ServiceResponse
    {
        public bool IsSuccess { get; set; }
        public ServiceErrorType ErrorType { get; set; } = ServiceErrorType.None;
        public string Message { get; set; } = "";
    }
    public class ServiceResponse<T> : ServiceResponse
    {
        public T? Data { get; set; }
    }
}
