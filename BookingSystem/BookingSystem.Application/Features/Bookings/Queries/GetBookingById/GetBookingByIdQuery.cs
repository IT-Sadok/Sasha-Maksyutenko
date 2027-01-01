using BookingSystem.Application.Models;
using MediatR;

namespace BookingSystem.Application.Features.Bookings.Queries.GetBookingById;

public record GetBookingByIdQuery(Guid Id) : IRequest<BookingModel>;
