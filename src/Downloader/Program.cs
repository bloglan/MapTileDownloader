using Downloader.Manager;
using Downloader.QueueService;
using NetTopologySuite;
using NetTopologySuite.IO;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddHttpClient();

builder.Services.AddHostedService<QueuedTileDownloader>();

builder.Services.AddScoped<TileDownloadManager>();
builder.Services.AddSingleton<ITileDownloadTaskQueue>(_ =>
{
    return new DefaultTileDownloadTaskQueue(64);
});

var host = builder.Build();

using var scope = host.Services.CreateScope();

WKTReader wKTReader = new(NtsGeometryServices.Instance);
await using var file = File.OpenRead("yunnan-scope.wkt");
var geoScope = wKTReader.Read(file);
geoScope.SRID = 4326;

var downloaderManager = scope.ServiceProvider.GetRequiredService<TileDownloadManager>();
downloaderManager.Plans.Add(new TileDownloadPlan()
{
    Name = "Google Maps Image",
    DataDirectory = "\\\\a-200029003\\f$\\gis\\tiles\\google-image",
    Scope = geoScope,
    MinLevel = 10,
    MaxLevel = 20,
    Override = true,
    TileUrlTemplate = "https://gac-geo.googlecnapps.club/maps/vt?lyrs=s&z={level}&x={x}&y={googleY}",
    FileFormat = "jpg",
});
downloaderManager.Plans.Add(new TileDownloadPlan()
{
    Name = "Tianditu Road",
    DataDirectory = "\\\\a-200029003\\e$\\gis\\tiles\\tianditu-road",
    Scope = geoScope,
    MinLevel = 8,
    MaxLevel = 18,
    Override = false,
    TileUrlTemplate = "https://maps.ynmap.cn/arcgis/rest/services/TdtYn/tdtYnImgLableWGS84/MapServer/tile/{level}/{googleY}/{x}",
    FileFormat = "png",
});
await downloaderManager.StartAsync(CancellationToken.None);
//todo 读取下载计划和进度存档。

//启动服务，开始执行下载。
host.Run();

