using Infrastructure.Infrastructure.Services.Internal;
using Infrastructure.Services.Internal;

namespace Api.Extensions;

public static class ConfigExtension
{
    public static void AddConfigs(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<JwtOptions>(options => configuration.GetSection("JwtOptions").Bind(options));
        services.Configure<RequestSecurityOptions>(configuration.GetSection("RequestSecurity"));
        services.Configure<TelegramServiceOptions>(options => configuration.GetSection("TelegramService").Bind(options));
        services.Configure<RedisCacheServiceOptions>(options => configuration.GetSection("RedisCache").Bind(options));
    }
}
