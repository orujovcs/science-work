using Application.Common.Interfaces.Services;
using Infrastructure.Services.Internal;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using System.Text;
using System.Text.Json;

namespace Infrastructure.Infrastructure.Services;

public class TelegramService(IOptions<TelegramServiceOptions> options) : ITelegramService
{
    public async Task SendTelegramAlert(string reason, string body, HttpContext context)
    {
        try
        {
            var request = context.Request;
            var ip = context.Connection.RemoteIpAddress?.ToString()
                     ?? request.Headers["X-Forwarded-For"].FirstOrDefault()
                     ?? "unknown";

            var userAgent = request.Headers["User-Agent"].ToString();
            var method = request.Method.ToUpper();
            var path = request.Path.ToString();
            var query = request.QueryString.Value ?? string.Empty;
            var referer = request.Headers["Referer"].ToString();
            var origin = request.Headers["Origin"].ToString();
            var host = request.Headers["Host"].ToString();
            var contentType = request.Headers["Content-Type"].ToString();

            var xForwardedFor = request.Headers["X-Forwarded-For"].ToString();
            var xRealIp = request.Headers["X-Real-IP"].ToString();
            var cfConnectingIp = request.Headers["CF-Connecting-IP"].ToString();

            var xSignature = request.Headers["X-Signature"].ToString();
            var xTimestamp = request.Headers["X-Timestamp"].ToString();
            var now = DateTimeOffset.UtcNow;
            var connId = context.Connection.Id;
            var port = context.Connection.RemotePort;
            var localIp = context.Connection.LocalIpAddress?.ToString() ?? "unknown";
            var isHttps = context.Request.IsHttps;
            var proto = context.Request.Protocol;

            var bodyPreview = body.Length > 300
                ? body[..300] + $"… (+{body.Length - 300} chars)"
                : body;

            var allHeaders = string.Join("\n",
                context.Request.Headers
                    .OrderBy(h => h.Key)
                    .Select(h => $"  {h.Key}: {string.Join(", ", h.Value)}"));

            var text = $"""
                🚨 <b>Security Alert</b>

                <b>Reason:</b> <code>{Escape(reason)}</code>
                <b>Time (UTC):</b> <code>{now:yyyy-MM-dd HH:mm:ss}</code>

                <b>━━━ 🌐 Network ━━━</b>
                <b>Remote IP:</b>        <code>{Escape(ip)}:{port}</code>
                <b>Local IP:</b>         <code>{Escape(localIp)}</code>
                <b>X-Forwarded-For:</b>  <code>{Escape(xForwardedFor)}</code>
                <b>X-Real-IP:</b>        <code>{Escape(xRealIp)}</code>
                <b>CF-Connecting-IP:</b> <code>{Escape(cfConnectingIp)}</code>
                <b>HTTPS:</b>            <code>{isHttps}</code> · <b>Proto:</b> <code>{Escape(proto)}</code>
                <b>Connection ID:</b>    <code>{Escape(connId)}</code>

                <b>━━━ 📨 Request ━━━</b>
                <b>Method:</b> <code>{Escape(method)}</code>
                <b>Host:</b>   <code>{Escape(host)}</code>
                <b>Path:</b>   <code>{Escape(path)}</code>
                <b>Query:</b>  <code>{Escape(query)}</code>

                <b>━━━ 🔐 Security Headers ━━━</b>
                <b>X-Signature:</b> <code>{Escape(xSignature.Length > 60 ? xSignature[..60] + "…" : xSignature)}</code>
                <b>X-Timestamp:</b> <code>{Escape(xTimestamp)}</code>

                <b>━━━ 💻 Client ━━━</b>
                <b>User-Agent:</b>   <code>{Escape(userAgent)}</code>
                <b>Content-Type:</b> <code>{Escape(contentType)}</code>
                <b>Origin:</b>       <code>{Escape(origin)}</code>
                <b>Referer:</b>      <code>{Escape(referer)}</code>

                <b>━━━ 📄 Body Preview ━━━</b>
                <pre>{bodyPreview}</pre>

                <b>━━━ 📋 All Headers ━━━</b>
                <pre>{allHeaders}</pre>
                """;

            var payload = JsonSerializer.Serialize(new
            {
                chat_id = options.Value.TelegramChatId,
                text,
                parse_mode = "HTML"
            });

            using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(5) };
            await http.PostAsync(
                $"https://api.telegram.org/bot{options.Value.TelegramBotToken}/sendMessage",
                new StringContent(payload, Encoding.UTF8, "application/json"));
        }
        catch (Exception ex) { Console.WriteLine(ex); }
    }

    private static string Escape(string? text)
    {
        if (string.IsNullOrEmpty(text)) return "(empty)";
        return text.Replace("_", @"\_")
                   .Replace("*", @"\*")
                   .Replace("[", @"\[")
                   .Replace("]", @"\]")
                   .Replace("(", @"\(")
                   .Replace(")", @"\)")
                   .Replace("~", @"\~")
                   .Replace("`", @"\`")
                   .Replace("&", "&amp;")
                   .Replace("<", "&lt;")
                   .Replace(">", "&gt;")
                   .Replace("#", @"\#")
                   .Replace("+", @"\+")
                   .Replace("-", @"\-")
                   .Replace("=", @"\=")
                   .Replace("|", @"\|")
                   .Replace("{", @"\{")
                   .Replace("}", @"\}")
                   .Replace(".", @"\.")
                   .Replace("!", @"\!");
    }

}
