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
        booking.StartDate = DateTime.SpecifyKind(booking.StartDate, DateTimeKind.Utc);
        booking.EndDate = DateTime.SpecifyKind(booking.EndDate, DateTimeKind.Utc);
        booking.Id = Guid.NewGuid();
        context.Bookings.Add(booking);
        await context.SaveChangesAsync(cancellationToken);
        return booking;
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

    public async Task<bool> IsBookingAvailableAsync(Guid apartmentId, DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default)
    {
        startDate = DateTime.SpecifyKind(startDate, DateTimeKind.Utc);
        endDate = DateTime.SpecifyKind(endDate, DateTimeKind.Utc);
        return !await context.Bookings.AnyAsync(b => b.ApartmentId == apartmentId && b.StartDate < endDate && b.EndDate > startDate, cancellationToken);
    }
}
