
using BookingSystem.DataMigration.Interfaces;
using BookingSystem.DataMigration.Services;
using BookingSystem.Domain.Entities;
using BookingSystem.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace BookingSystem.DataMigration.Extensions;

public static class ServiceCollectionExtensions
{
    public static void AddDataMigrationIdentity(this IServiceCollection services)
    {
        services.AddIdentityCore<ApplicationUser>()
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<AppDbContext>();
    }

    public static void AddDataMigrationServices(this IServiceCollection services)
    {
        services.AddScoped<IDataImportService, DataImportService>();
    }
}
