using BookingSystem.Application.DTOs;
using MediatR;

namespace BookingSystem.Application.Features.Bookings.Commands.CreateBooking;

public record CreateBookingCommand(Guid ApartmentId, DateTime StartDate, DateTime EndDate, string UserId)
    : IRequest<BookingDTO>;