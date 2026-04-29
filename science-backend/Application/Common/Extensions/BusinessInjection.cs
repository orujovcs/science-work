using Application.Common.Interfaces.Repositories;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Application.Common.Extensions
{
    public static class BusinessInjection
    {
        public static void AddScopedBusiness(this IServiceCollection services, Assembly assembly)
        {
            Type markerInterface = typeof(IBusinessInjection);
            List<Type> list = (from type in assembly.GetTypes()
                               where markerInterface.IsAssignableFrom(type) && !type.IsInterface && !type.IsAbstract
                               select type).ToList();
            foreach (Type item in list)
            {
                services.AddScoped(item);
            }
        }
    }
}
