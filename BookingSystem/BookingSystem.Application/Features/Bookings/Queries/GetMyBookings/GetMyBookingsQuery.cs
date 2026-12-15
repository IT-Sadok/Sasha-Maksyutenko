using BookingSystem.Application.Models;
using MediatR;

namespace BookingSystem.Application.Features.Bookings.Queries.GetMyBookings;

public record GetMyBookingsQuery(int Page = 1, int PageSize = 10)
    : IRequest<PagedResult<BookingModel>>;
