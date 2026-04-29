using Domain.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Http;

namespace Domain;

public static class DependencyInjection
{
    public static IServiceCollection AddDomain(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<ProjectDbContext>(provider =>
        {
            var optionsBuilder = new DbContextOptionsBuilder<ProjectDbContext>();
            optionsBuilder.UseNpgsql(configuration.GetConnectionString("ConnectionString"));
            optionsBuilder.UseApplicationServiceProvider(provider);
            return new ProjectDbContext(optionsBuilder.Options);
        });

        return services;
    }
}
