using BookingSystem.Domain.Entities;

namespace BookingSystem.Application.Interfaces;

public interface IApartmentRepository
{
    Task<Apartment> GetApartmentByIdAsync(Guid apartmentId);
    Task<IEnumerable<Apartment>> GetAllAsync(DateTime? startDate = null, DateTime? endDate = null);
    Task<Apartment> AddApartmentAsync(Apartment apartment);
}
