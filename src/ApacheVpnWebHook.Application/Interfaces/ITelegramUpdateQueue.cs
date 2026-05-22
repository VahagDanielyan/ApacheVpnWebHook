using Telegram.Bot.Types;

namespace ApacheVpnWebHook.Application.Interfaces;

public interface ITelegramUpdateQueue
{
    ValueTask QueueAsync(Update update);

    ValueTask<Update> DequeueAsync(CancellationToken cancellationToken);
}