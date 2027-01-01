using MediatR;

namespace BookingSystem.Application.Features.Bookings.Commands.DeleteBooking;

public record DeleteBookingCommand(Guid Id) : IRequest;
