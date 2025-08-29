namespace TaskMgmtApp.Middleware
{
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestLoggingMiddleware> _logger;

        public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
        {
            _next = next; _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            _logger.LogInformation("Request {method} {path} by {ip}",
                context.Request.Method, context.Request.Path, context.Connection.RemoteIpAddress);

            await _next(context);

            _logger.LogInformation("Response {statusCode} for {path}", context.Response.StatusCode, context.Request.Path);
        }
    }
}
