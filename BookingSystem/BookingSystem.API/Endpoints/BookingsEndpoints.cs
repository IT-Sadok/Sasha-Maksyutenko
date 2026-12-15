using BookingSystem.Application.Models;
using BookingSystem.Application.Features.Bookings.Commands.CreateBooking;
using BookingSystem.Application.Features.Bookings.Queries.GetMyBookings;
using MediatR;

namespace BookingSystem.API.Endpoints;

public static class BookingsEndpoints
{
    public static IEndpointRouteBuilder MapBookingsEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("api/bookings").RequireAuthorization();

        group.MapPost("/", async (CreateBookingRequest bookingRequest, IMediator mediator, CancellationToken cancellationToken) =>
        {
            var result = await mediator.Send(
                new CreateBookingCommand(bookingRequest.ApartmentId, bookingRequest.StartDate, bookingRequest.EndDate),
                cancellationToken);
            return Results.Ok(result);
        });

        group.MapGet("/", async (IMediator mediator, CancellationToken cancellationToken, int page = 1, int pageSize = 10) =>
        {
            var result = await mediator.Send(new GetMyBookingsQuery(page, pageSize), cancellationToken);
            return Results.Ok(result);
        });

        return app;
    }
}
