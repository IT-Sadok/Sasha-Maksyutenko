using BookingSystem.Application.Interfaces;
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
    IConfiguration configuration)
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
        using var stream = File.OpenRead(filePath);

        await foreach (var user in JsonSerializer.DeserializeAsyncEnumerable<UserImportModel>(stream, JsonOptions))
        {
            if (user is null) continue;
            var existingUser = await context.Users.FirstOrDefaultAsync(u => u.ExternalId == user.Id);
            if (existingUser != null)
            {
                skippedUsers++;
                foreach (var apt in user.Apartments)
                {
                    var existingApt = await context.Apartments.AnyAsync(a => a.ExternalId == apt.Id);
                    if (existingApt)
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
                        HostId = existingUser.Id,
                        Status = ApartmentStatus.Available
                    });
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
                await userManager.AddToRoleAsync(appUser, user.Role);
                userCount++;
                foreach (var apt in user.Apartments)
                {
                    var existingApt = await context.Apartments.AnyAsync(a => a.ExternalId == apt.Id);
                    if (existingApt)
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
                    apartmentCount++;
                }
            }
            if ((userCount + skippedUsers) % _batchSize == 0)
            {
                await unitOfWork.BeginTransactionAsync();
                await context.SaveChangesAsync();
                await unitOfWork.CommitAsync();
                logger.LogInformation("Processed {Count} users...", userCount + skippedUsers);
            }
        }

        await unitOfWork.BeginTransactionAsync();
        await context.SaveChangesAsync();
        await unitOfWork.CommitAsync();

        logger.LogInformation("Import complete! Users created: {Created}, skipped: {Skipped}",
            userCount, skippedUsers);
        logger.LogInformation("Apartments created: {Created}, skipped: {Skipped}",
            apartmentCount, skippedApartments);
    }
}
