using BookingSystem.Application.Interfaces;
using BookingSystem.Domain.Entities;
using BookingSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BookingSystem.Infrastructure.Repositories;

public class BookingRepository(AppDbContext context) : IBookingRepository
{
    public async Task<Booking> CreateBookingAsync(Booking booking)
    {
        booking.StartDate = DateTime.SpecifyKind(booking.StartDate, DateTimeKind.Utc);
        booking.EndDate = DateTime.SpecifyKind(booking.EndDate, DateTimeKind.Utc);
        booking.Id = Guid.NewGuid();
        context.Bookings.Add(booking);
        await context.SaveChangesAsync();
        return booking;
    }

    public async Task<IEnumerable<Booking>> GetBookingsByUserIdAsync(string userId)
    {
        return await context.Bookings
            .Include(b => b.Apartment)
            .Where(b => b.UserId == userId)
            .ToListAsync();
    }

    public async Task<bool> IsBookingAvailableAsync(Guid apartmentId, DateTime startDate, DateTime endDate)
    {
        startDate = DateTime.SpecifyKind(startDate, DateTimeKind.Utc);
        endDate = DateTime.SpecifyKind(endDate, DateTimeKind.Utc);
        return !await context.Bookings.AnyAsync(b => b.ApartmentId == apartmentId && b.StartDate < endDate && b.EndDate > startDate);
    }
}
