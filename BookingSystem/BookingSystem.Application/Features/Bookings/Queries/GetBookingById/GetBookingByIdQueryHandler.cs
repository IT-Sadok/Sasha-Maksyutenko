using BookingSystem.Application.Exceptions;
using BookingSystem.Application.Interfaces;
using BookingSystem.Application.Mapping;
using BookingSystem.Application.Models;
using MediatR;

namespace BookingSystem.Application.Features.Bookings.Queries.GetBookingById;

public class GetBookingByIdQueryHandler(
    IBookingRepository bookingRepository,
    IUserContextService userContextService)
    : IRequestHandler<GetBookingByIdQuery, BookingModel>
{
    public async Task<BookingModel> Handle(
        GetBookingByIdQuery request,
        CancellationToken cancellationToken)
    {
        var booking = await bookingRepository.GetBookingByIdAsync(
            request.Id,
            cancellationToken);

        if (booking is null)
        {
            throw new NotFoundException($"Booking with id '{request.Id}' was not found.");
        }

        EnsureOwnership(booking.UserId, userContextService.GetUserContext().UserId);
        return booking.ToModel();
    }

    private static void EnsureOwnership(string bookingUserId, string currentUserId)
    {
        if (bookingUserId != currentUserId)
        {
            throw new UnauthorizedException("The user does not own this booking.");
        }
    }
}
