namespace Infrastructure.Services.Internal;

public class RedisCacheServiceOptions
{
    public string ConnectionString { get; set; } = string.Empty;
    public string ChannelPrefix { get; set; } = string.Empty;
    public int DefaultExpiryInSeconds { get; set; } = 0;
}