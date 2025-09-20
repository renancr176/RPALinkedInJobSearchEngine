using Microsoft.Extensions.Hosting;

namespace Core;

public class WindowsBackgroundService : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
    }
}