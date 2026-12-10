using BookingSystem.Domain.Entities;

namespace BookingSystem.Application.Interfaces;

public interface IApartmentRepository
{
    Task<Apartment> GetApartmentByIdAsync(Guid apartmentId);
    Task<IEnumerable<Apartment>> GetAllAsync();
    Task<IEnumerable<Apartment>> GetAvailableApartmentsAsync(DateTime startDate, DateTime endDate);
    Task<Apartment> AddApartmentAsync(Apartment apartment);
}
