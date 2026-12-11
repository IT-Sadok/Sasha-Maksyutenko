using BookingSystem.Application.Models;
using MediatR;

namespace BookingSystem.Application.Features.Bookings.Commands.CreateBooking;

public record CreateBookingCommand(Guid ApartmentId, DateTime StartDate, DateTime EndDate)
    : IRequest<BookingModel>;
