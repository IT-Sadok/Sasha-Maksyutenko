
using BookingSystem.Domain.Entities;

namespace BookingSystem.Application.Interfaces;

public interface IBookingRepository
{
    Task<Booking> CreateBookingAsync(Booking booking);
    Task<IEnumerable<Booking>> GetBookingsByUserIdAsync(string userId);
    Task<bool> IsBookingAvailableAsync(Guid apartmentId, DateTime startDate, DateTime endDate);
}
