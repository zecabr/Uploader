using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Collections.Concurrent;
using System.Threading.Channels;

namespace UploaderIA;

public class Worker : BackgroundService
{
    readonly ILogger<Worker> _logger;
    readonly FileProcessor _processor;
    readonly AppSettings _settings;

    public Worker(ILogger<Worker> logger, FileProcessor processor, IOptions<AppSettings> opts)
    {
        _logger = logger;
        _processor = processor;
        _settings = opts.Value;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Uploader Worker started. Watching: {path}", _settings.WatchFolder);

        Directory.CreateDirectory(_settings.WatchFolder);
        Directory.CreateDirectory(_settings.ProcessedFolder);
        Directory.CreateDirectory(_settings.ErrorFolder);

        using var watcher = new FileSystemWatcher(_settings.WatchFolder);
        watcher.IncludeSubdirectories = false;
        watcher.EnableRaisingEvents = true;
        watcher.Created += async (_, e) => await OnFileCreated(e.FullPath);

        // Scan loop to catch missed files and re-check periodically
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var files = Directory.GetFiles(_settings.WatchFolder);
                foreach (var f in files)
                {
                    await OnFileCreated(f);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during scan");
            }

            await Task.Delay(_settings.ScanIntervalMs, stoppingToken);
        }
    }

    async Task OnFileCreated(string path)
    {
        try
        {
            // Sometimes file is still being written — wait a bit and check locks
            for (int i = 0; i < 10; i++)
            {
                if (IsFileReady(path)) break;
                await Task.Delay(500);
            }

            await _processor.ProcessAsync(path);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed processing file {file}", path);
        }
    }

    static bool IsFileReady(string filename)
    {
        try
        {
            using var stream = File.Open(filename, FileMode.Open, FileAccess.Read, FileShare.None);
            return true;
        }
        catch
        {
            return false;
        }
    }
}
