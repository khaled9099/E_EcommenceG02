using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace E.EcommenceG02.Web.CustomMiddlewares
{
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestLoggingMiddleware> _log;
        public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> log) { _next = next; _log = log; }

        public async Task InvokeAsync(HttpContext context)
        {
            _log.LogInformation("Handling request: {Path}", context.Request.Path);
            await _next(context);
        }
    }
}
