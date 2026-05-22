namespace ApacheVpnService.Configurations;

public sealed class TelegramBotSettings
{
    public string BotToken { get; init; } = string.Empty;
    public string SecretToken { get; init; } = string.Empty;
}