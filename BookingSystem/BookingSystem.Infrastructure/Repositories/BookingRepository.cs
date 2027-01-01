using BookingSystem.Application.Interfaces;
using BookingSystem.Application.Models;
using BookingSystem.Domain.Entities;
using BookingSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BookingSystem.Infrastructure.Repositories;

public class BookingRepository(AppDbContext context) : IBookingRepository
{
    public async Task<Booking> CreateBookingAsync(Booking booking, CancellationToken cancellationToken = default)
    {
        booking.Id = Guid.NewGuid();
        context.Bookings.Add(booking);
        await context.SaveChangesAsync(cancellationToken);
        return booking;
    }

    public async Task<Booking?> GetBookingByIdAsync(
        Guid bookingId,
        CancellationToken cancellationToken = default)
    {
        return await context.Bookings
            .Include(b => b.Apartment)
            .SingleOrDefaultAsync(b => b.Id == bookingId, cancellationToken);
    }

    public async Task<Booking> UpdateBookingAsync(
        Booking booking,
        CancellationToken cancellationToken = default)
    {
        context.Bookings.Update(booking);
        await context.SaveChangesAsync(cancellationToken);
        return booking;
    }

    public async Task DeleteBookingAsync(
        Booking booking,
        CancellationToken cancellationToken = default)
    {
        context.Bookings.Remove(booking);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<PagedResult<Booking>> GetBookingsByUserIdAsync(
        string userId,
        int page = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        var bookings = context.Bookings
            .Include(b => b.Apartment)
            .Where(b => b.UserId == userId);
        var totalCount = await bookings.CountAsync(cancellationToken);
        var items = await bookings
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<Booking>(items, totalCount, page, pageSize);
    }

    public async Task<bool> IsBookingAvailableAsync(
        Guid apartmentId,
        DateTime startDate,
        DateTime endDate,
        CancellationToken cancellationToken = default,
        Guid? excludedBookingId = null)
    {
        return !await context.Bookings.AnyAsync(
            b => b.ApartmentId == apartmentId &&
                 (!excludedBookingId.HasValue || b.Id != excludedBookingId.Value) &&
                 b.StartDate < endDate &&
                 b.EndDate > startDate,
            cancellationToken);
    }

    public async Task<bool> HasActiveBookingsAsync(Guid apartmentId, CancellationToken cancellationToken = default)
    {
        return await context.Bookings.AnyAsync(
            b => b.ApartmentId == apartmentId && b.EndDate > DateTime.UtcNow,
            cancellationToken);
    }

    public async Task<bool> HasActiveBookingsByUserAsync(
        string userId,
        CancellationToken cancellationToken = default)
    {
        return await context.Bookings.AnyAsync(
            b => b.UserId == userId && b.EndDate > DateTime.UtcNow,
            cancellationToken);
    }
}
