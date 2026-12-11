using BookingSystem.Application.Models;
using BookingSystem.Application.Interfaces;
using MediatR;
using BookingSystem.Application.Mapping;

namespace BookingSystem.Application.Features.Bookings.Queries.GetMyBookings;

public class GetMyBookingsQueryHandler(IBookingRepository bookingRepository, IUserContextService userContextService)
    : IRequestHandler<GetMyBookingsQuery, IEnumerable<BookingModel>>
{
    public async Task<IEnumerable<BookingModel>> Handle(GetMyBookingsQuery request, CancellationToken cancellationToken)
    {
        var userContext = userContextService.GetUserContext();
        var bookings = await bookingRepository.GetBookingsByUserIdAsync(userContext.UserId, cancellationToken);
        return bookings.Select(booking => booking.ToModel());
    }
}
