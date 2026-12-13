
using BookingSystem.Domain.Entities;

namespace BookingSystem.Application.Interfaces;

public interface IBookingRepository
{
    Task<Booking> CreateBookingAsync(Booking booking, CancellationToken cancellationToken = default);
    Task<IEnumerable<Booking>> GetBookingsByUserIdAsync(string userId, CancellationToken cancellationToken = default);
    Task<bool> IsBookingAvailableAsync(Guid apartmentId, DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default);
}
