using Application.Common.Interfaces.Services;
using Infrastructure.Services.Internal;
using System.Security.Cryptography;
using System.Text;

namespace Api.Extensions;

public class RequestSecurityMiddleware(RequestDelegate next, RequestSecurityOptions options, ITelegramService telegramService, IRedisCacheService redisCache, IJwtService jwtService)
{
    private readonly string IpCacheKey = "used_ip:";
    private readonly string UserIdCacheKey = "used_user_id:";
    private readonly string SignatureCacheKey = "used_signature:";
    public async Task InvokeAsync(HttpContext context)
    {
        var request = context.Request;

        string ip = context.Connection.RemoteIpAddress?.ToString()
            ?? request.Headers["X-Forwarded-For"].FirstOrDefault()?.Split(',')[0].Trim()
            ?? "unknown";

        Guid? userId = jwtService.GetUserId();

        var xSignature = request.Headers["X-Signature"].ToString();
        var xTimestamp = request.Headers["X-Timestamp"].ToString();

        if (ip != "unknown" && redisCache.Exists(IpCacheKey + ip))
            throw new Exception("Too many requests.");

        if (userId != null && redisCache.Exists(UserIdCacheKey + userId))
            throw new Exception("Too many requests.");

        if (!string.IsNullOrEmpty(xSignature) && redisCache.Exists(SignatureCacheKey + xSignature))
            throw new Exception("Too many requests.");

        if (options.SkipPaths.Any(p => request.Path.StartsWithSegments(p)))
        {
            await next(context);
            return;
        }

        request.EnableBuffering();
        var bodyText = string.Empty;
        if (request.ContentLength > 0)
        {
            using var reader = new StreamReader(request.Body, Encoding.UTF8, leaveOpen: true);
            bodyText = await reader.ReadToEndAsync();
            request.Body.Position = 0;
        }

        if (string.IsNullOrEmpty(xSignature) || string.IsNullOrEmpty(xTimestamp))
        {
            await BanAndAlert("Missing security headers.", bodyText, context, ip, userId, xSignature);
            throw new Exception("Missing security headers.");
        }

        if (!long.TryParse(xTimestamp, out var timestamp))
        {
            await BanAndAlert("Invalid X-Timestamp.", bodyText, context, ip, userId, xSignature);
            throw new Exception("Invalid X-Timestamp.");
        }

        var timeDifference = Math.Abs((DateTimeOffset.UtcNow - DateTimeOffset.FromUnixTimeMilliseconds(timestamp)).TotalSeconds);
        if (timeDifference > options.TimestampToleranceSeconds)
        {
            await BanAndAlert("Request expired (replay attack prevention).", bodyText, context, ip, userId, xSignature);
            throw new Exception("Request expired (replay attack prevention).");
        }

        var headersDict = request.Headers.ToDictionary(h => h.Key, h => string.Join(", ", h.Value), StringComparer.OrdinalIgnoreCase);
        var headersPayload = string.Join("&", options.AllowedHeaders.OrderBy(h => h)
            .Where(h => headersDict.ContainsKey(h))
            .Select(h => $"{h.ToLowerInvariant()}={headersDict[h]}"));

        var queryString = request.QueryString.Value?.TrimStart('?') ?? string.Empty;
        var fullPath = string.IsNullOrEmpty(queryString) ? request.Path.ToString() : $"{request.Path}?{queryString}";

        var rawPayload = string.Join("|", request.Method.ToUpper(), fullPath, xTimestamp, headersPayload, bodyText, "");
        var expectedSignature = ComputeHmacSha256(rawPayload, options.SecretKey);

        if (!CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(xSignature), Encoding.UTF8.GetBytes(expectedSignature)))
        {
            await BanAndAlert("Invalid request signature.", bodyText, context, ip, userId, xSignature);
            throw new Exception("Invalid request signature.");
        }

        redisCache.Add(SignatureCacheKey + xSignature, expirationSeconds: (int)options.TimestampToleranceSeconds);

        await next(context);
    }

    private async Task BanAndAlert(string reason, string body, HttpContext context, string ip, Guid? userId, string xSignature)
    {
        await telegramService.SendTelegramAlert(reason, body, context);

        redisCache.Add(IpCacheKey + ip, expirationSeconds: 60 * 60);

        if (userId != null)
            redisCache.Add(UserIdCacheKey + userId, expirationSeconds: 60 * 60);

        if (!string.IsNullOrEmpty(xSignature))
            redisCache.Add(SignatureCacheKey + xSignature, expirationSeconds: (int)options.TimestampToleranceSeconds);
    }

    private static string Hash(string input)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }
    private static string ComputeHmacSha256(string payload, string secret)
    {
        var keyBytes = Encoding.UTF8.GetBytes(secret);
        var messageBytes = Encoding.UTF8.GetBytes(payload);

        using var hmac = new HMACSHA256(keyBytes);
        var hashBytes = hmac.ComputeHash(messageBytes);

        return Convert.ToHexString(hashBytes).ToLowerInvariant();
    }
}