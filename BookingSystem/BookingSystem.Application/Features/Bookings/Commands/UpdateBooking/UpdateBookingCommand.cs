using BookingSystem.Application.Models;
using MediatR;

namespace BookingSystem.Application.Features.Bookings.Commands.UpdateBooking;

public record UpdateBookingCommand(Guid Id, DateTime StartDate, DateTime EndDate)
    : IRequest<BookingModel>;
