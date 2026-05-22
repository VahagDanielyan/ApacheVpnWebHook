using System.Threading.Channels;
using ApacheVpnWebHook.Application.Interfaces;
using Telegram.Bot.Types;

namespace ApacheVpnWebHook.Application.Services;

public class TelegramUpdateQueue : ITelegramUpdateQueue
{
    private readonly Channel<Update> _queue;

    public TelegramUpdateQueue()
    {
        var options = new BoundedChannelOptions(1000)
        {
            FullMode = BoundedChannelFullMode.Wait
        };

        _queue = Channel.CreateBounded<Update>(options);
    }

    public async ValueTask QueueAsync(Update update)
    {
        await _queue.Writer.WriteAsync(update);
    }

    public async ValueTask<Update> DequeueAsync(CancellationToken cancellationToken) =>
        await _queue.Reader.ReadAsync(cancellationToken);
}