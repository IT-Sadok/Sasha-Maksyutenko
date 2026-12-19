using BookingSystem.Application.Interfaces;
using BookingSystem.Application.Models;
using BookingSystem.Domain.Entities;
using BookingSystem.Domain.Enums;
using BookingSystem.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace BookingSystem.API.Services;

public class DataImportBackgroundService(
    IServiceScopeFactory serviceScopeFactory,
    IConfiguration configuration,
    ILogger<DataImportBackgroundService> logger) : BackgroundService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly int _batchSize = Math.Max(configuration.GetValue<int>("Import:BatchSize", 100), 1);
    private readonly string _filePath = configuration["Import:FilePath"] ?? "Data/seed-data.json";

    protected override async Task ExecuteAsync(CancellationToken cancellationToken)
    {
        var filePath = Path.IsPathRooted(_filePath)
            ? _filePath
            : Path.Combine(AppContext.BaseDirectory, _filePath);

        if (!File.Exists(filePath))
        {
            logger.LogWarning("Data import file was not found: {FilePath}", filePath);
            return;
        }

        using var scope = serviceScopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

        var userCount = 0;
        var apartmentCount = 0;
        var skippedUsers = 0;
        var skippedApartments = 0;
        var processedUserIds = new HashSet<string>();
        var processedApartmentIds = new HashSet<string>();
        HashSet<string> existingApartmentIds = [];

        await SetImportStatusAsync(context, true, cancellationToken);
        try
        {
            var existingUsers = await context.Users
                .Where(u => u.ExternalId != null)
                .ToDictionaryAsync(u => u.ExternalId!, u => u.Id, cancellationToken);

            existingApartmentIds = await context.Apartments
                .Where(a => a.ExternalId != null)
                .Select(a => a.ExternalId!)
                .ToHashSetAsync(cancellationToken);

            await using var stream = File.OpenRead(filePath);

            await unitOfWork.BeginTransactionAsync(cancellationToken);

            await foreach (var user in JsonSerializer.DeserializeAsyncEnumerable<UserImportModel>(
                stream, JsonOptions, cancellationToken))
            {
                cancellationToken.ThrowIfCancellationRequested();

                if (user is null)
                {
                    continue;
                }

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
                        AddApartmentIfNew(apt, existingUserId);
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
                    var roleResult = await userManager.AddToRoleAsync(appUser, user.Role);
                    if (!roleResult.Succeeded)
                    {
                        logger.LogWarning("Failed to assign role {Role} to user {Email}: {Errors}",
                            user.Role, user.Email,
                            string.Join(", ", roleResult.Errors.Select(e => e.Description)));
                    }

                    userCount++;
                    foreach (var apt in user.Apartments)
                    {
                        AddApartmentIfNew(apt, appUser.Id);
                    }
                }

                if ((userCount + skippedUsers) % _batchSize == 0)
                {
                    await context.SaveChangesAsync(cancellationToken);
                    context.ChangeTracker.Clear();
                    logger.LogInformation("Processed {Count} users...", userCount + skippedUsers);
                }
            }

            await context.SaveChangesAsync(cancellationToken);
            context.ChangeTracker.Clear();
            await unitOfWork.CommitAsync(cancellationToken);

            logger.LogInformation("Import complete! Users created: {Created}, skipped: {Skipped}",
                userCount, skippedUsers);
            logger.LogInformation("Apartments created: {Created}, skipped: {Skipped}",
                apartmentCount, skippedApartments);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            await unitOfWork.RollbackAsync(CancellationToken.None);
            logger.LogInformation("Data import was cancelled.");
        }
        catch (Exception exception)
        {
            await unitOfWork.RollbackAsync(CancellationToken.None);
            logger.LogError(exception, "Data import failed.");
            throw;
        }
        finally
        {
            using var statusScope = serviceScopeFactory.CreateScope();
            var statusContext = statusScope.ServiceProvider.GetRequiredService<AppDbContext>();
            await SetImportStatusAsync(statusContext, false, CancellationToken.None);
        }

        void AddApartmentIfNew(ApartmentImportModel apartment, string hostId)
        {
            if (processedApartmentIds.Contains(apartment.Id) || existingApartmentIds.Contains(apartment.Id))
            {
                skippedApartments++;
                return;
            }

            context.Apartments.Add(new Apartment
            {
                Id = Guid.NewGuid(),
                ExternalId = apartment.Id,
                Name = apartment.Name,
                Price = apartment.Price,
                NumberOfRooms = apartment.NumberOfRooms,
                HostId = hostId,
                Status = ApartmentStatus.Available
            });
            processedApartmentIds.Add(apartment.Id);
            apartmentCount++;
        }

        static async Task SetImportStatusAsync(
            AppDbContext context,
            bool isImporting,
            CancellationToken cancellationToken)
        {
            var importStatus = await context.ImportStatuses
                .SingleOrDefaultAsync(status => status.Id == 1, cancellationToken);

            if (importStatus is null)
            {
                importStatus = new ImportStatus { Id = 1 };
                context.ImportStatuses.Add(importStatus);
            }

            importStatus.IsImporting = isImporting;
            importStatus.LastUpdated = DateTime.UtcNow;
            await context.SaveChangesAsync(cancellationToken);
            context.ChangeTracker.Clear();
        }
    }
}
