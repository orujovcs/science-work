namespace Infrastructure.Services.Internal;

public class RequestSecurityOptions
{
    public string SecretKey { get; set; } = string.Empty;
    public int TimestampToleranceSeconds { get; set; } = 15;
    public string[] SkipPaths { get; set; } = [];
    public string[] AllowedHeaders { get; set; } = [];
}
