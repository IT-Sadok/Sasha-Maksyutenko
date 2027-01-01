using BookingSystem.Application.Exceptions;
using BookingSystem.Application.Interfaces;
using BookingSystem.Application.Mapping;
using BookingSystem.Application.Models;
using MediatR;

namespace BookingSystem.Application.Features.Bookings.Commands.UpdateBooking;

public class UpdateBookingCommandHandler(
    IBookingRepository bookingRepository,
    IUserContextService userContextService,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateBookingCommand, BookingModel>
{
    public async Task<BookingModel> Handle(
        UpdateBookingCommand request,
        CancellationToken cancellationToken)
    {
        if (request.StartDate >= request.EndDate)
        {
            throw new ArgumentException("The start date must be earlier than the end date.");
        }

        await unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            var booking = await bookingRepository.GetBookingByIdAsync(
                request.Id,
                cancellationToken);

            if (booking is null)
            {
                throw new NotFoundException($"Booking with id '{request.Id}' was not found.");
            }

            if (booking.UserId != userContextService.GetUserContext().UserId)
            {
                throw new UnauthorizedException("The user does not own this booking.");
            }

            var isAvailable = await bookingRepository.IsBookingAvailableAsync(
                booking.ApartmentId,
                request.StartDate,
                request.EndDate,
                cancellationToken,
                request.Id);

            if (!isAvailable)
            {
                throw new ConflictException("The apartment is not available for the selected dates.");
            }

            booking.StartDate = request.StartDate;
            booking.EndDate = request.EndDate;
            booking.TotalPrice = (request.EndDate - request.StartDate).Days * booking.Apartment.Price;

            var updatedBooking = await bookingRepository.UpdateBookingAsync(
                booking,
                cancellationToken);

            await unitOfWork.CommitAsync(cancellationToken);
            return updatedBooking.ToModel();
        }
        catch
        {
            await unitOfWork.RollbackAsync(cancellationToken);
            throw;
        }
    }
}
