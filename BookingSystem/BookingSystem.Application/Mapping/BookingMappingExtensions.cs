using BookingSystem.Application.Models;
using BookingSystem.Domain.Entities;

namespace BookingSystem.Application.Mapping;

public static class BookingMappingExtensions
{
    public static BookingModel ToModel(this Booking booking)
    {
        return booking.ToModel(booking.Apartment.Name);
    }

    public static BookingModel ToModel(this Booking booking, string apartmentName)
    {
        return new BookingModel
        {
            Id = booking.Id,
            ApartmentId = booking.ApartmentId,
            UserId = booking.UserId,
            StartDate = booking.StartDate,
            EndDate = booking.EndDate,
            TotalPrice = booking.TotalPrice,
            ApartmentName = apartmentName
        };
    }
}
