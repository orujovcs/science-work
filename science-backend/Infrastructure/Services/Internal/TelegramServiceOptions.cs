namespace Infrastructure.Services.Internal;

public class TelegramServiceOptions
{
    public string TelegramBotToken { get; set; } = string.Empty;
    public string TelegramChatId { get; set; } = string.Empty;
}