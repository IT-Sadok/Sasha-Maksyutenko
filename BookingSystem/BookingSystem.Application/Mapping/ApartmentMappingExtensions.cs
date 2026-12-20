using BookingSystem.Application.Models;
using BookingSystem.Domain.Entities;

namespace BookingSystem.Application.Mapping;

public static class ApartmentMappingExtensions
{
    public static ApartmentModel ToModel(this Apartment apartment)
    {
        return new ApartmentModel
        {
            Id = apartment.Id,
            Name = apartment.Name,
            Status = apartment.Status,
            Price = apartment.Price,
            NumberOfRooms = apartment.NumberOfRooms,
            Metadata = apartment.Metadata
        };
    }
}
