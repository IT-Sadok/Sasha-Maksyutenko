using BookingSystem.Application.Models;
using BookingSystem.Application.Interfaces;
using MediatR;

namespace BookingSystem.Application.Features.Bookings.Queries.GetMyBookings;

public class GetMyBookingsQueryHandler : IRequestHandler<GetMyBookingsQuery, IEnumerable<BookingModel>>
{
    private readonly IBookingRepository _bookingRepository;
    private readonly IUserContextService _userContextService;
    public GetMyBookingsQueryHandler(IBookingRepository bookingRepository, IUserContextService userContextService)
    {
        _bookingRepository = bookingRepository;
        _userContextService = userContextService;
    }
    public async Task<IEnumerable<BookingModel>> Handle(GetMyBookingsQuery request, CancellationToken cancellationToken)
    {
        var userContext = _userContextService.GetUserContext();
        var bookings = await _bookingRepository.GetBookingsByUserIdAsync(userContext.UserId);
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
