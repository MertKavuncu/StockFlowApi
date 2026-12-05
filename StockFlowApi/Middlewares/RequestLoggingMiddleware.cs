using System.Diagnostics;

namespace StockFlowApi.Middlewares
{
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestLoggingMiddleware> _logger;

        public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            string method = context.Request.Method;
            string path = context.Request.Path;

            _logger.LogInformation("Incoming Request: {Method} {Path}", method, path);

            await _next(context);

            stopwatch.Stop();
            int statusCode = context.Response.StatusCode;
            long elapsedMs = stopwatch.ElapsedMilliseconds;

            _logger.LogInformation("Outgoing Response: {StatusCode} ({ElapsedMs} ms)", statusCode, elapsedMs);
        }
    }
}
