using Application.Common.Exceptions;
using Application.Common.Models;

namespace Api.Extensions
{
    public class CustomExceptionHandlerMiddleware
    {
        private readonly RequestDelegate _next;

        public CustomExceptionHandlerMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            int code = StatusCodes.Status500InternalServerError;
            string title = exception.Message;
            string detail = exception.InnerException?.Message;

            var result = string.Empty;

            context.Response.ContentType = "application/json";

            GeneralResponse response;

            switch (exception)
            {
                case AppValidationException appValidationException:
                    response = appValidationException.Response;
                    break;
                default:
                    context.Response.StatusCode = code;
                    if (string.IsNullOrEmpty(result))
                    {
                        result = SerializerHelper.Serialize(new { error = exception.Message });
                    }
                    var messages = new List<GeneralMessage>();//TODO edilecek //await externalService.ReadExceptionMessages();

                    response = new GeneralResponse(code, title, detail: detail, messages: messages);
                    break;
            }

            await context.Response.WriteAsync(SerializerHelper.Serialize(response));
        }
    }


    public static class CustomExceptionHandlerMiddlewareExtensions
    {
        public static IApplicationBuilder UseCustomExceptionHandler(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<CustomExceptionHandlerMiddleware>();
        }
    }
}
