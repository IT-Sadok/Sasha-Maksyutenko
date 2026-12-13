using BookingSystem.Application.Models;
using BookingSystem.Application.Interfaces;
using BookingSystem.Application.Mapping;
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
            request.EndDate,
            cancellationToken);
        if (!isAvailable)
        {
            throw new Exception("The apartment is not available for the selected dates.");
        }

        var apartment = await apartmentRepository.GetApartmentByIdAsync(request.ApartmentId, cancellationToken)
            ?? throw new Exception("The apartment was not found.");
        var totalPrice = (request.EndDate - request.StartDate).Days * apartment.Price;
        var booking = await bookingRepository.CreateBookingAsync(new Booking
        {
            UserId = userContext.UserId,
            ApartmentId = request.ApartmentId,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            TotalPrice = totalPrice,
        }, cancellationToken);

        return booking.ToModel(apartment.Name);
    }
}
