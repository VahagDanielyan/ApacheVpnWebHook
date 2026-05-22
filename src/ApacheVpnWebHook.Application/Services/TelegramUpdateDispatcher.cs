using ApacheVpnWebHook.Application.Interfaces;
using Telegram.Bot.Types;

namespace ApacheVpnWebHook.Application.Services;

public class TelegramUpdateDispatcher : ITelegramUpdateDispatcher
{
    public Task DispatchAsync(Update update)
    {
        throw new NotImplementedException();
    }
}