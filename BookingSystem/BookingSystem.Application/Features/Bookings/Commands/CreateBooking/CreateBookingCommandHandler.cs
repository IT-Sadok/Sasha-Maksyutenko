using BookingSystem.Application.DTOs;
using BookingSystem.Application.Interfaces;
using BookingSystem.Domain.Entities;
using MediatR;

namespace BookingSystem.Application.Features.Bookings.Commands.CreateBooking
{
    public class CreateBookingCommandHandler : IRequestHandler<CreateBookingCommand, BookingDTO>
    {
        private readonly IBookingRepository _bookingRepository;
        private readonly IApartmentRepository _apartmentRepository;
        public CreateBookingCommandHandler(IBookingRepository bookingRepository, IApartmentRepository apartmentRepository)
        {
            _bookingRepository = bookingRepository;
            _apartmentRepository = apartmentRepository;
        }
        public async Task<BookingDTO> Handle(CreateBookingCommand request, CancellationToken cancellationToken)
        {
            var isAvailable = await _bookingRepository.IsBookingAvailable(
               request.ApartmentId,
               request.StartDate,
               request.EndDate);
            if (!isAvailable)
            {
                throw new Exception("The apartment is not available for the selected dates.");
            }

            var apartment = await _apartmentRepository.GetApartmentById(request.ApartmentId)
                ?? throw new Exception("The apartment was not found.");
            var totalPrice = (request.EndDate - request.StartDate).Days * apartment.Price;
            var booking = await _bookingRepository.CreateBooking(new Booking
            {
                UserId = request.UserId,
                ApartmentId = request.ApartmentId,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                TotalPrice = totalPrice,
            });

            return new BookingDTO
            {
                Id = booking.Id,
                UserId = booking.UserId,
                ApartmentId = booking.ApartmentId,
                StartDate = booking.StartDate,
                EndDate = booking.EndDate,
                TotalPrice = booking.TotalPrice,
                ApartmentName = apartment.Name
            };
        }
    }
}
