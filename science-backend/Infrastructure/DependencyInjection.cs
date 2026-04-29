using Application.Common.Extensions;
using Application.Common.Interfaces.Services;
using Infrastructure.Infrastructure.Services.Internal;
using Infrastructure.Services.Internal;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;
using System.Reflection;

namespace Patient.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScopedServices(Assembly.GetExecutingAssembly());
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddTransient<IJwtService, JwtService>();
        services.AddSingleton<HttpClient>();
        services.Configure<JwtOptions>(configuration.GetSection("JwtOptions"));
        services.Configure<TelegramServiceOptions>(configuration.GetSection("TelegramService"));
        services.Configure<RedisCacheServiceOptions>(configuration.GetSection("RedisCache"));
        services.AddSingleton<IJwtProvider, JwtProvider>();

        var redisConnectionString = configuration
            .GetSection("RedisCache:ConnectionString")
            .Value ?? throw new InvalidOperationException("Redis connection string is not configured.");

        services.AddSingleton<IConnectionMultiplexer>(
            ConnectionMultiplexer.Connect(redisConnectionString));

        return services;
    }
}