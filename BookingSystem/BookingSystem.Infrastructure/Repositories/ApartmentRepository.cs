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

    public async Task<IEnumerable<Apartment>> GetAllAsync(DateTime? startDate = null, DateTime? endDate = null)
    {
        var apartments = context.Apartments.AsQueryable();

        if (startDate.HasValue && endDate.HasValue)
        {
            apartments = apartments.Where(a => !context.Bookings.Any(b =>
                b.ApartmentId == a.Id &&
                b.StartDate < endDate.Value &&
                b.EndDate > startDate.Value));
        }

        return await apartments.ToListAsync();
    }

    public async Task<Apartment?> GetApartmentByIdAsync(Guid apartmentId)
    {
        return await context.Apartments.FindAsync(apartmentId);
    }

}
