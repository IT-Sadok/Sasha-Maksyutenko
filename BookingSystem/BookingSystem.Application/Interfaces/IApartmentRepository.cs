using BookingSystem.Domain.Entities;
using BookingSystem.Application.Models;

namespace BookingSystem.Application.Interfaces;

public interface IApartmentRepository
{
    Task<Apartment?> GetApartmentByIdAsync(Guid apartmentId, CancellationToken cancellationToken = default);
    Task<PagedResult<Apartment>> GetAllAsync(
        DateTime? startDate = null,
        DateTime? endDate = null,
        int page = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default);
    Task<Apartment> AddApartmentAsync(Apartment apartment, CancellationToken cancellationToken = default);
    Task<Apartment> UpdateApartmentAsync(Apartment apartment, CancellationToken cancellationToken = default);
    Task DeleteAsync(Apartment apartment, CancellationToken cancellationToken = default);
    Task<bool> HasApartmentsWithActiveBookingsAsync(string hostId, CancellationToken cancellationToken = default);
}
