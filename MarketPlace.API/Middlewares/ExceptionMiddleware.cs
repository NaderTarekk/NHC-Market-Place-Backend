using System.Net;
using System.Text.Json;

namespace MarketPlace.API.Middlewares
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;

        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Unhandled exception. Path={Path}, User={User}",
                    context.Request.Path,
                    context.User?.Identity?.Name ?? "Anonymous");

                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                context.Response.ContentType = "application/json";

                var payload = new { success = false, message = "حدث خطأ في السيرفر" };
                await context.Response.WriteAsync(JsonSerializer.Serialize(payload));
            }
        }
    }
}
