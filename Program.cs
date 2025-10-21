using Demo.Data;
using Demo.HostedServices;
using Demo.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddHostedService<MigrationService>();

builder.Services.AddPooledDbContextFactory<DemoDbContext>((serviceProvider, options) =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("DemoDatabase")!,
        configuration =>
        {
            configuration.MapEnum<AccountDiscriminator>();
        });
            
    if (builder.Environment.IsDevelopment())
    {
        options.EnableDetailedErrors();
        options.EnableSensitiveDataLogging();
    }

    options.AddInterceptors(serviceProvider.GetServices<ISaveChangesInterceptor>());
});

var host = builder.Build();
host.Run();