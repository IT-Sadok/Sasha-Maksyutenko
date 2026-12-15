using BookingSystem.Application.Models;
using BookingSystem.Application.Interfaces;
using MediatR;
using BookingSystem.Application.Mapping;

namespace BookingSystem.Application.Features.Bookings.Queries.GetMyBookings;

public class GetMyBookingsQueryHandler(IBookingRepository bookingRepository, IUserContextService userContextService)
    : IRequestHandler<GetMyBookingsQuery, PagedResult<BookingModel>>
{
    public async Task<PagedResult<BookingModel>> Handle(GetMyBookingsQuery request, CancellationToken cancellationToken)
    {
        var userContext = userContextService.GetUserContext();
        var result = await bookingRepository.GetBookingsByUserIdAsync(
            userContext.UserId,
            request.Page,
            request.PageSize,
            cancellationToken);

        return new PagedResult<BookingModel>(
            result.Items.Select(booking => booking.ToModel()),
            result.TotalCount,
            result.Page,
            result.PageSize);
    }
}
