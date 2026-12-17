using BookingSystem.Application.Interfaces;
using BookingSystem.DataMigration.Interfaces;
using BookingSystem.DataMigration.Models;
using BookingSystem.Domain.Entities;
using BookingSystem.Domain.Enums;
using BookingSystem.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace BookingSystem.DataMigration.Services;

public class DataImportService(
    AppDbContext context,
    UserManager<ApplicationUser> userManager,
    IUnitOfWork unitOfWork,
    ILogger<DataImportService> logger,
    IConfiguration configuration):IDataImportService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly int _batchSize = configuration.GetValue<int>("Import:BatchSize", 100);

    public async Task ImportAsync(string filePath)
    {
        var userCount = 0;
        var apartmentCount = 0;
        var skippedUsers = 0;
        var skippedApartments = 0;
        var processedUserIds = new HashSet<string>();
        var processedApartmentIds = new HashSet<string>();

        var existingUsers = await context.Users
            .Where(u => u.ExternalId != null)
            .ToDictionaryAsync(u => u.ExternalId!, u => u.Id);

        var existingApartmentIds = await context.Apartments
            .Where(a => a.ExternalId != null)
            .Select(a => a.ExternalId!)
            .ToHashSetAsync();

        using var stream = File.OpenRead(filePath);

        await unitOfWork.BeginTransactionAsync();

        await foreach (var user in JsonSerializer.DeserializeAsyncEnumerable<UserImportModel>(stream, JsonOptions))
        {
            if (user is null) continue;
            if (processedUserIds.Contains(user.Id))
            {
                skippedUsers++;
                continue;
            }
            if (existingUsers.TryGetValue(user.Id, out var existingUserId))
            {
                processedUserIds.Add(user.Id);
                skippedUsers++;
                foreach (var apt in user.Apartments)
                {
                    if (processedApartmentIds.Contains(apt.Id) || existingApartmentIds.Contains(apt.Id))
                    {
                        skippedApartments++;
                        continue;
                    }
                    context.Apartments.Add(new Apartment
                    {
                        Id = Guid.NewGuid(),
                        ExternalId = apt.Id,
                        Name = apt.Name,
                        Price = apt.Price,
                        NumberOfRooms = apt.NumberOfRooms,
                        HostId = existingUserId,
                        Status = ApartmentStatus.Available
                    });
                    processedApartmentIds.Add(apt.Id);
                    apartmentCount++;
                }
            }
            else
            {
                var appUser = new ApplicationUser
                {
                    ExternalId = user.Id,
                    Name = user.Name,
                    UserName = user.Email,
                    Email = user.Email
                };
                var result = await userManager.CreateAsync(appUser, user.Password);
                if (!result.Succeeded)
                {
                    logger.LogWarning("Failed to create user {Email}: {Errors}",
                        user.Email, string.Join(", ", result.Errors.Select(e => e.Description)));
                    continue;
                }
                processedUserIds.Add(user.Id);
                await userManager.AddToRoleAsync(appUser, user.Role);
                userCount++;
                foreach (var apt in user.Apartments)
                {
                    if (processedApartmentIds.Contains(apt.Id) || existingApartmentIds.Contains(apt.Id))
                    {
                        skippedApartments++;
                        continue;
                    }
                    context.Apartments.Add(new Apartment
                    {
                        Id = Guid.NewGuid(),
                        ExternalId = apt.Id,
                        Name = apt.Name,
                        Price = apt.Price,
                        NumberOfRooms = apt.NumberOfRooms,
                        HostId = appUser.Id,
                        Status = ApartmentStatus.Available
                    });
                    processedApartmentIds.Add(apt.Id);
                    apartmentCount++;
                }
            }
            if ((userCount + skippedUsers) % _batchSize == 0)
            {
                await context.SaveChangesAsync();
                context.ChangeTracker.Clear();
                logger.LogInformation("Processed {Count} users...", userCount + skippedUsers);
            }
        }

        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();
        await unitOfWork.CommitAsync();

        logger.LogInformation("Import complete! Users created: {Created}, skipped: {Skipped}",
            userCount, skippedUsers);
        logger.LogInformation("Apartments created: {Created}, skipped: {Skipped}",
            apartmentCount, skippedApartments);
    }
}
