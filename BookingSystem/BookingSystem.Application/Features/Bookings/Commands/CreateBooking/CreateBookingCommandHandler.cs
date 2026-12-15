using BookingSystem.Application.Models;
using BookingSystem.Application.Interfaces;
using BookingSystem.Application.Mapping;
using BookingSystem.Domain.Entities;
using MediatR;

namespace BookingSystem.Application.Features.Bookings.Commands.CreateBooking;

public class CreateBookingCommandHandler(
    IBookingRepository bookingRepository,
    IApartmentRepository apartmentRepository,
    IUserContextService userContextService, IUnitOfWork unitOfWork) : IRequestHandler<CreateBookingCommand, BookingModel>
{
    public async Task<BookingModel> Handle(CreateBookingCommand request, CancellationToken cancellationToken)
    {
        var userContext = userContextService.GetUserContext();
        await unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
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
            await unitOfWork.CommitAsync(cancellationToken);
            return booking.ToModel(apartment.Name);
        }
        catch
        {
            await unitOfWork.RollbackAsync(cancellationToken);
            throw;
        }
    }
}

