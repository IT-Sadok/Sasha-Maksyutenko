using BookingSystem.Application.Models;
using BookingSystem.Application.Interfaces;
using BookingSystem.Domain.Entities;
using MediatR;

namespace BookingSystem.Application.Features.Bookings.Commands.CreateBooking;

public class CreateBookingCommandHandler(
    IBookingRepository bookingRepository,
    IApartmentRepository apartmentRepository,
    IUserContextService userContextService) : IRequestHandler<CreateBookingCommand, BookingModel>
{
    public async Task<BookingModel> Handle(CreateBookingCommand request, CancellationToken cancellationToken)
    {
        var userContext = userContextService.GetUserContext();
        var isAvailable = await bookingRepository.IsBookingAvailableAsync(
           request.ApartmentId,
           request.StartDate,
           request.EndDate);
        if (!isAvailable)
        {
            throw new Exception("The apartment is not available for the selected dates.");
        }

        var apartment = await apartmentRepository.GetApartmentByIdAsync(request.ApartmentId)
            ?? throw new Exception("The apartment was not found.");
        var totalPrice = (request.EndDate - request.StartDate).Days * apartment.Price;
        var booking = await bookingRepository.CreateBookingAsync(new Booking
        {
            UserId = userContext.UserId,
            ApartmentId = request.ApartmentId,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            TotalPrice = totalPrice,
        });

        return new BookingModel
        {
            Id = booking.Id,
            UserId = booking.UserId,
            ApartmentId = booking.ApartmentId,
            StartDate = booking.StartDate,
            EndDate = booking.EndDate,
            TotalPrice = booking.TotalPrice,
            ApartmentName = apartment.Name
        };
    }
}
