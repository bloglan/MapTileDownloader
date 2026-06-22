using System.Threading.Channels;

namespace Downloader.QueueService;
internal class DefaultTileDownloadTaskQueue : ITileDownloadTaskQueue
{
    private readonly Channel<TileDownloadTask> _queue;

    public DefaultTileDownloadTaskQueue(int capacity)
    {
        BoundedChannelOptions options = new(capacity)
        {
            FullMode = BoundedChannelFullMode.Wait
        };
        this._queue = Channel.CreateBounded<TileDownloadTask>(options);
    }

    public async ValueTask QueueAsync(
        TileDownloadTask workItem)
    {
        if (workItem is null)
        {
            throw new ArgumentNullException(nameof(workItem));
        }

        await this._queue.Writer.WriteAsync(workItem);
    }

    public async ValueTask<TileDownloadTask> DequeueAsync(
        CancellationToken cancellationToken)
    {
        TileDownloadTask workItem =
            await this._queue.Reader.ReadAsync(cancellationToken);

        return workItem;
    }
}
