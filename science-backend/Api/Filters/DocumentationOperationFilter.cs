using Api.Resources;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Globalization;
using System.Resources;

namespace Api.Filters
{
    public class DocumentationOperationFilter : IOperationFilter
    {
        private static readonly ResourceManager _resourceManager =
           new ResourceManager(typeof(Documentation).FullName, typeof(DocumentationOperationFilter).Assembly);

        private static string GetString(string key, string culture = "")
        {
            CultureInfo cultureInfo = new CultureInfo(culture);
            return _resourceManager.GetString(key, cultureInfo);
        }

        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            ControllerActionDescriptor actionDescriptor = context.ApiDescription.ActionDescriptor as ControllerActionDescriptor;

            if (actionDescriptor != null)
            {
                string controllerName = actionDescriptor.ControllerTypeInfo.Name;
                string actionName = actionDescriptor.ActionName;

                string key = $"{controllerName}_{actionName}";
                string value = GetString(key);

                if (!string.IsNullOrEmpty(value))
                {
                    //operation.Summary = value;
                    operation.Description = value;
                }
            }
        }
    }
}
