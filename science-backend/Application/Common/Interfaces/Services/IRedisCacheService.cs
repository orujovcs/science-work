using Application.Common.Interfaces.Repositories;

namespace Application.Common.Interfaces.Services;

public interface IRedisCacheService : ICommonInjection
{
    void Add(string key, string value = "", int? expirationSeconds = null);
    string? GetByKey(string key);
    void Remove(string key);
    bool Exists(string key);
}
