
using BookingSystem.Domain.Entities;
using BookingSystem.Application.Models;

namespace BookingSystem.Application.Interfaces;

public interface IBookingRepository
{
    Task<Booking> CreateBookingAsync(Booking booking, CancellationToken cancellationToken = default);
    Task<Booking?> GetBookingByIdAsync(Guid bookingId, CancellationToken cancellationToken = default);
    Task<Booking> UpdateBookingAsync(Booking booking, CancellationToken cancellationToken = default);
    Task DeleteBookingAsync(Booking booking, CancellationToken cancellationToken = default);
    Task<PagedResult<Booking>> GetBookingsByUserIdAsync(
        string userId,
        int page = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default);
    Task<bool> IsBookingAvailableAsync(
        Guid apartmentId,
        DateTime startDate,
        DateTime endDate,
        CancellationToken cancellationToken = default,
        Guid? excludedBookingId = null);
    Task<bool> HasActiveBookingsAsync(Guid apartmentId, CancellationToken cancellationToken = default);
    Task<bool> HasActiveBookingsByUserAsync(string userId, CancellationToken cancellationToken = default);
}
