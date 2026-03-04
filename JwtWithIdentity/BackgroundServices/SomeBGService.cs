using JwtWithIdentity.Datas;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;

namespace JwtWithIdentity.BackgroundServices;

public class SomeBGService : BackgroundService
{
    private readonly IDbContextFactory<AppDbContext> _factory;

    public SomeBGService(IDbContextFactory<AppDbContext> factory)
    {
        _factory = factory;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            using var db = await _factory.CreateDbContextAsync(stoppingToken);


            await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
        }
    }
}