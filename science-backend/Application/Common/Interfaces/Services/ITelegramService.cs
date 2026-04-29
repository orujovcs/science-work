using Application.Common.Interfaces.Repositories;
using Microsoft.AspNetCore.Http;

namespace Application.Common.Interfaces.Services;

public interface ITelegramService : ICommonInjection
{
    Task SendTelegramAlert(string reason, string body, HttpContext context);
}
