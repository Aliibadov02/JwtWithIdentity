using JwtWithIdentity.Datas;
using JwtWithIdentity.Helpers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace JwtWithIdentity.BackgroundServices;

public class ExpireBGService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;

    public ExpireBGService(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            using var scope = _scopeFactory.CreateScope();

            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var emailHelper = scope.ServiceProvider.GetRequiredService<IEmailHelper>();

            var now = DateTime.UtcNow;

            var items = await db.ToDoItems
                .Include(x => x.User)
                .Where(x =>
                    !x.IsMailSent &&
                    x.ExpireDate != null &&
                    x.ExpireDate > now &&
                    x.ExpireDate <= now.AddDays(1))
                .ToListAsync(stoppingToken);

            foreach (var item in items)
            {
                if (item.User?.Email is null) continue;

                await emailHelper.SendEmailAsync(
                    item.User.Email,
                    "ToDo Expire Warning",
                    $"Your todo '{item.Title}' will expire soon: {item.ExpireDate:yyyy-MM-dd HH:mm}"
                );

                item.IsMailSent = true;
            }

            await db.SaveChangesAsync(stoppingToken);

            await Task.Delay(TimeSpan.FromMinutes(10), stoppingToken);
        }
    }
}