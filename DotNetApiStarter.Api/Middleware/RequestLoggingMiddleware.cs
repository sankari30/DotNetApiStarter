using Serilog;

namespace DotNetApiStarter.Api.Middleware
{
    public class RequestLoggingMiddleware
    {

        private readonly RequestDelegate _next;

        public RequestLoggingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var request = context.Request;

            Log.Information("➡️ Incoming Request: {method} {url}",
                request.Method,
                request.Path);

            await _next(context);

            Log.Information("⬅️ Response: {statusCode}",
                context.Response.StatusCode);
        }
    }
}
