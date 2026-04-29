using Application.Common.Interfaces.Services;
using Infrastructure.Services.Internal;
using Microsoft.Extensions.Options;
using StackExchange.Redis;

namespace Infrastructure.Infrastructure.Services;

public class RedisCacheService(IConnectionMultiplexer redis, IOptions<RedisCacheServiceOptions> options) : IRedisCacheService
{
    private readonly IDatabase _db = redis.GetDatabase();
    private readonly RedisCacheServiceOptions _options = options.Value; 

    public void Add(string key, string value, int? expirationSeconds = null)
    {
        var expiry = expirationSeconds.HasValue
            ? TimeSpan.FromSeconds(expirationSeconds.Value)
            : TimeSpan.FromSeconds(_options.DefaultExpiryInSeconds);

        _db.StringSet(BuildKey(key), value, expiry);
    }

    public string? GetByKey(string key)
    {
        var value = _db.StringGet(BuildKey(key));
        return value.HasValue ? value.ToString() : null;
    }

    public void Remove(string key)
    {
        _db.KeyDelete(BuildKey(key));
    }

    public bool Exists(string key)
    {
        return _db.KeyExists(BuildKey(key));
    }

    private string BuildKey(string key) => string.IsNullOrWhiteSpace(_options.ChannelPrefix) ? key : $"{_options.ChannelPrefix}:{key}";
}