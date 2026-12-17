using BookingSystem.DataMigration.Extensions;
using BookingSystem.DataMigration.Interfaces;
using BookingSystem.Infrastructure.Extensions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var host = Host.CreateDefaultBuilder(args)
    .ConfigureAppConfiguration((context, config) =>
    {
        config.SetBasePath(AppContext.BaseDirectory);
        config.AddJsonFile("appSettings.json", optional: false);
    })
    .ConfigureServices((context, services) =>
    {
        services.AddInfrastructure(context.Configuration);
        services.AddDataMigrationIdentity();
        services.AddDataMigrationServices();
    })
    .Build();

var scope = host.Services.CreateScope();
var importService = scope.ServiceProvider.GetRequiredService<IDataImportService>();

var filePath = args.Length > 0 ? args[0] : "Data/seed-data.json";
await importService.ImportAsync(filePath);
