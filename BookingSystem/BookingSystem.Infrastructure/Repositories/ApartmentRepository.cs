using BookingSystem.Application.Interfaces;
using BookingSystem.Domain.Entities;
using BookingSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BookingSystem.Infrastructure.Repositories;

public class ApartmentRepository(AppDbContext context) : IApartmentRepository
{
    public async Task<Apartment> AddApartmentAsync(Apartment apartment)
    {
        apartment.Id = Guid.NewGuid();
        context.Apartments.Add(apartment);
        await context.SaveChangesAsync();
        return apartment;
    }

    public async Task<IEnumerable<Apartment>> GetAllAsync()
    {
        return await context.Apartments.ToListAsync();
    }

    public async Task<Apartment?> GetApartmentByIdAsync(Guid apartmentId)
    {
        return await context.Apartments.FindAsync(apartmentId);
    }

    public async Task<IEnumerable<Apartment>> GetAvailableApartmentsAsync(DateTime startDate, DateTime endDate)
    {
        return await context.Apartments
            .Where(a => !context.Bookings.Any(b => b.ApartmentId == a.Id && b.StartDate < endDate && b.EndDate > startDate))
            .ToListAsync();
    }
}
