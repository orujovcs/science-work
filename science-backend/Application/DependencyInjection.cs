using Application.Common.Behaviors;
using Application.Common.Extensions;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddAutoMapper(Assembly.GetExecutingAssembly());

        //mediatr
        services.AddMediatR(Assembly.GetExecutingAssembly());

        //validation
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        
        //business, service and helper
        services.AddScopedServices(Assembly.GetExecutingAssembly());
        services.AddScopedBusiness(Assembly.GetExecutingAssembly());

        return services;
    }
}
