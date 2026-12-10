using BookingSystem.Application.Models;
using BookingSystem.Application.Interfaces;
using MediatR;

namespace BookingSystem.Application.Features.Bookings.Queries.GetMyBookings;

public class GetMyBookingsQueryHandler(IBookingRepository bookingRepository, IUserContextService userContextService)
    : IRequestHandler<GetMyBookingsQuery, IEnumerable<BookingModel>>
{
    public async Task<IEnumerable<BookingModel>> Handle(GetMyBookingsQuery request, CancellationToken cancellationToken)
    {
        var userContext = userContextService.GetUserContext();
        var bookings = await bookingRepository.GetBookingsByUserIdAsync(userContext.UserId);
        return bookings.Select(booking => new BookingModel
        {
            Id = booking.Id,
            UserId = booking.UserId,
            ApartmentId = booking.ApartmentId,
            StartDate = booking.StartDate,
            EndDate = booking.EndDate,
            TotalPrice = booking.TotalPrice,
            ApartmentName = booking.Apartment.Name
        });
    }
}
