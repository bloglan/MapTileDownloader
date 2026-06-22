namespace Downloader.QueueService;
internal interface ITileDownloadTaskQueue
{
    ValueTask QueueAsync(TileDownloadTask workItem);

    ValueTask<TileDownloadTask> DequeueAsync(CancellationToken cancellationToken);
}
