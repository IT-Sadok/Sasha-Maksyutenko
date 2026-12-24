using BookingSystem.Application.Features.Apartments.Commands.UpsertApartment;
using BookingSystem.Application.Models;
using BookingSystem.Domain.Entities;

namespace BookingSystem.Application.Mapping;

public static class ApartmentMappingExtensions
{
    public static UpsertApartmentCommand ToUpsertCommand(this ApartmentModel model, Guid id)
    {
        return new UpsertApartmentCommand(
            id, model.Name, model.Price, model.NumberOfRooms, model.Status, model.Metadata);
    }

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
