using BookingSystem.Application.Exceptions;
using BookingSystem.Application.Interfaces;
using MediatR;

namespace BookingSystem.Application.Features.Bookings.Commands.DeleteBooking;

public class DeleteBookingCommandHandler(
    IBookingRepository bookingRepository,
    IUserContextService userContextService)
    : IRequestHandler<DeleteBookingCommand>
{
    public async Task Handle(
        DeleteBookingCommand request,
        CancellationToken cancellationToken)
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

        await bookingRepository.DeleteBookingAsync(booking, cancellationToken);
    }
}
