using BookingSystem.Application.Models;
using MediatR;

namespace BookingSystem.Application.Features.Bookings.Queries.GetMyBookings;

public record GetMyBookingsQuery()
    : IRequest<IEnumerable<BookingModel>>;
