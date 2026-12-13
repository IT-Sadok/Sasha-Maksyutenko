using BookingSystem.Domain.Entities;

namespace BookingSystem.Application.Interfaces;

public interface IApartmentRepository
{
    Task<Apartment?> GetApartmentByIdAsync(Guid apartmentId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Apartment>> GetAllAsync(DateTime? startDate = null, DateTime? endDate = null, CancellationToken cancellationToken = default);
    Task<Apartment> AddApartmentAsync(Apartment apartment, CancellationToken cancellationToken = default);
}
