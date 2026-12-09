using BookingSystem.Application.DTOs;
using BookingSystem.Application.Interfaces;
using MediatR;

namespace BookingSystem.Application.Features.Bookings.Queries.GetMyBookings
{
    public class GetMyBookingsQueryHandler : IRequestHandler<GetMyBookingsQuery, IEnumerable<BookingDTO>>
    {
        private readonly IBookingRepository _bookingRepository;
        public GetMyBookingsQueryHandler(IBookingRepository bookingRepository)
        {
            _bookingRepository = bookingRepository;
        }
        public async Task<IEnumerable<BookingDTO>> Handle(GetMyBookingsQuery request, CancellationToken cancellationToken)
        {
            var bookings = await _bookingRepository.GetBookingsByUserId(request.UserId);
            return bookings.Select(booking => new BookingDTO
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
}
