using Downloader.Manager;
using Downloader.QueueService;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;

namespace DownloaderTests;

public class TileDownloadTaskTests
{
    [Fact]
    public async Task DownloadTile()
    {
        var plan = new Downloader.Manager.TileDownloadPlan()
        {
            Name = "Google Maps Image",
            DataDirectory = "C:\\tiles",
            //Scope = geoScope,
            MinLevel = 10,
            MaxLevel = 20,
            Override = false,
            TileUrlTemplate = "https://gac-geo.googlecnapps.club/maps/vt?lyrs=s&z={level}&x={x}&y={googleY}",
            FileFormat = "jpg",
        };
        var services = new ServiceCollection();
        services.AddHttpClient();
        var sp = services.BuildServiceProvider();
        var httpClientFactory = sp.GetRequiredService<IHttpClientFactory>();
        
        var task = new TileDownloadTask(NullLoggerFactory.Instance, 15, 25732, 18730, plan, httpClientFactory);
        await task.DoGetAsync(CancellationToken.None);

        
    }
}
