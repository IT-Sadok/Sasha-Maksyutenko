using BookingSystem.Application.DTOs;
using MediatR;

namespace BookingSystem.Application.Features.Bookings.Queries.GetMyBookings;

public record GetMyBookingsQuery()
    : IRequest<IEnumerable<BookingDTO>>;