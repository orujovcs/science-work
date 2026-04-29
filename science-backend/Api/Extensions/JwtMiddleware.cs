using Application.Common.Models;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Net.Http.Headers;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Api.Extensions
{
    public class JwtMiddleware
    {
        private readonly RequestDelegate _next;

        private readonly IHttpContextAccessor _httpContextAccessor;

        public JwtMiddleware(RequestDelegate next, IHttpContextAccessor httpContextAccessor)
        {
            _next = next;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task Invoke(HttpContext context)
        {
            string jwtToken = GetHeaderValue(_httpContextAccessor, HeaderNames.Authorization);
            if (!string.IsNullOrEmpty(jwtToken))
            {
                IEnumerable<Claim> claims = GetClaims(jwtToken);
                Guid.TryParse(GetClaimValue(claims, "userid"), out var userId);
                context.Items["user_id"] = userId;
                context.Items["unique_name"] = GetClaimValue(claims, "unique_name");
                context.Items["service_name"] = FindServiceName(_httpContextAccessor);
                context.Items["jwt_token"] = jwtToken;
                context.Items["messages"] = new List<GeneralMessageItem>();
                context.Items["lng"] = GetLng();
            }

            await _next(context);
        }

        private int GetLng()
        {
            string headerValue = GetHeaderValue(_httpContextAccessor, "Accept-Language");
            if (string.IsNullOrEmpty(headerValue))
            {
                return 1;
            }

            if (int.TryParse(headerValue, out var result))
            {
                return result;
            }

            return 1;
        }

        private IEnumerable<Claim> GetClaims(string token)
        {
            token = token.Replace("Bearer", "").Trim();
            JwtSecurityTokenHandler jwtSecurityTokenHandler = new JwtSecurityTokenHandler();
            JwtSecurityToken jwtSecurityToken = jwtSecurityTokenHandler.ReadToken(token) as JwtSecurityToken;
            return jwtSecurityToken?.Claims ?? Enumerable.Empty<Claim>();
        }

        private string GetClaimValue(IEnumerable<Claim> claims, string claimName)
        {
            return claims.FirstOrDefault((Claim a) => a.Type == claimName)?.Value;
        }

        private string GetHeaderValue(IHttpContextAccessor httpContextAccessor, string headerKey)
        {
            if (httpContextAccessor.HttpContext != null && httpContextAccessor.HttpContext.Request.Headers.TryGetValue(headerKey, out var value))
            {
                return value.First();
            }

            return string.Empty;
        }

        private string FindServiceName(IHttpContextAccessor httpContextAccessor)
        {
            HttpContext httpContext = httpContextAccessor.HttpContext;
            return httpContext.Request.RouteValues["action"]?.ToString();
        }
    }
}
