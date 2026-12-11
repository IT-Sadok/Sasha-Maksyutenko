using BookingSystem.Application.Interfaces;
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

    public async Task<IEnumerable<Booking>> GetBookingsByUserIdAsync(string userId, CancellationToken cancellationToken = default)
    {
        return await context.Bookings
            .Include(b => b.Apartment)
            .Where(b => b.UserId == userId)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> IsBookingAvailableAsync(Guid apartmentId, DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default)
    {
        startDate = DateTime.SpecifyKind(startDate, DateTimeKind.Utc);
        endDate = DateTime.SpecifyKind(endDate, DateTimeKind.Utc);
        return !await context.Bookings.AnyAsync(b => b.ApartmentId == apartmentId && b.StartDate < endDate && b.EndDate > startDate, cancellationToken);
    }
}
