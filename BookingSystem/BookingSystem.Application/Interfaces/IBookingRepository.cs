
using BookingSystem.Domain.Entities;
using BookingSystem.Application.Models;

namespace BookingSystem.Application.Interfaces;

public interface IBookingRepository
{
    Task<Booking> CreateBookingAsync(Booking booking, CancellationToken cancellationToken = default);
    Task<PagedResult<Booking>> GetBookingsByUserIdAsync(
        string userId,
        int page = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default);
    Task<bool> IsBookingAvailableAsync(Guid apartmentId, DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default);
}
