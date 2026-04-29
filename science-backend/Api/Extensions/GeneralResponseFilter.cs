using Application.Common.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Api.Extensions;

public class GeneralResponseFilter : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        // Code executed before the action method

        // Execute the action method
        var resultContext = await next();

        // Code executed after the action method

        // Modify the data in the response, if the response is successful and contains data
        if (resultContext.Result is ObjectResult objectResult && objectResult.Value is GeneralResponse customData)
        {
            customData.Messages = new List<GeneralMessage>();//TODO edilecek
        }
    }
}

public static class GeneralResponseFilterExtensions
{
    public static void UseCustomExceptionHandler(this IServiceCollection services)
    {
        services.AddControllersWithViews(options =>
        {
            options.Filters.Add<GeneralResponseFilter>(); 
        });
    }
}
