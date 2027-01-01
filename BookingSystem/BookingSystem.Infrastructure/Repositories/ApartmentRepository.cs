using BookingSystem.Application.Interfaces;
using BookingSystem.Application.Models;
using BookingSystem.Domain.Entities;
using BookingSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BookingSystem.Infrastructure.Repositories;

public class ApartmentRepository(AppDbContext context) : IApartmentRepository
{
    public async Task<Apartment> AddApartmentAsync(Apartment apartment, CancellationToken cancellationToken = default)
    {
        if (apartment.Id == Guid.Empty)
        {
            apartment.Id = Guid.NewGuid();
        }

        context.Apartments.Add(apartment);
        await context.SaveChangesAsync(cancellationToken);
        return apartment;
    }

    public async Task<Apartment> UpdateApartmentAsync(
        Apartment apartment,
        CancellationToken cancellationToken = default)
    {
        context.Apartments.Update(apartment);
        await context.SaveChangesAsync(cancellationToken);
        return apartment;
    }

    public async Task DeleteAsync(
        Apartment apartment,
        CancellationToken cancellationToken = default)
    {
        context.Apartments.Remove(apartment);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<PagedResult<Apartment>> GetAllAsync(
        DateTime? startDate = null,
        DateTime? endDate = null,
        int page = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        var apartments = context.Apartments.AsQueryable();

        if (startDate.HasValue && endDate.HasValue)
        {
            apartments = apartments.Where(a => !context.Bookings.Any(b =>
                b.ApartmentId == a.Id &&
                b.StartDate < endDate.Value &&
                b.EndDate > startDate.Value));
        }

        var totalCount = await apartments.CountAsync(cancellationToken);
        var items = await apartments
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<Apartment>(items, totalCount, page, pageSize);
    }

    public async Task<Apartment?> GetApartmentByIdAsync(Guid apartmentId, CancellationToken cancellationToken = default)
    {
        return await context.Apartments.FindAsync([apartmentId], cancellationToken);
    }

    public async Task<bool> HasApartmentsWithActiveBookingsAsync(
        string hostId,
        CancellationToken cancellationToken = default)
    {
        return await context.Apartments.AnyAsync(
            apartment => apartment.HostId == hostId &&
                context.Bookings.Any(booking =>
                    booking.ApartmentId == apartment.Id &&
                    booking.EndDate > DateTime.UtcNow),
            cancellationToken);
    }

}
