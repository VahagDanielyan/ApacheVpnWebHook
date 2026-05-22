using Telegram.Bot.Types;

namespace ApacheVpnWebHook.Application.Interfaces;

public interface ITelegramUpdateDispatcher
{
    Task DispatchAsync(Update update);
}