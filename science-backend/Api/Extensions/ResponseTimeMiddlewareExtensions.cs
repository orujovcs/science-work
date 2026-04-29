using System.Diagnostics;

namespace Api.Extensions
{
    public static class ResponseTimeMiddlewareExtensions
    {
        public static IApplicationBuilder UseResponseTimeMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<ResponseTimeMiddleware>(Array.Empty<object>());
        }
    }

    public class ResponseTimeMiddleware
    {
        private readonly RequestDelegate _next;

        public ResponseTimeMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            Stopwatch watch = Stopwatch.StartNew();
            context.Response.OnStarting(delegate
            {
                watch.Stop();
                long elapsedMilliseconds = watch.ElapsedMilliseconds;
                context.Response.Headers.Add("X-Response-Time", $"{elapsedMilliseconds} ms");
                return Task.CompletedTask;
            });
            await _next(context);
        }
    }
}
