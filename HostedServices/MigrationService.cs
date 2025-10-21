using Demo.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Demo.HostedServices;

public class MigrationService : IHostedService
{
    private readonly IServiceScopeFactory _serviceScope;

    public MigrationService(IServiceScopeFactory serviceScope)
    {
        _serviceScope = serviceScope;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await using var scope = _serviceScope.CreateAsyncScope();
        var factory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<DemoDbContext>>();

        await using var dbContext = await factory.CreateDbContextAsync(cancellationToken);
        
        await dbContext.Database.MigrateAsync(cancellationToken);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}