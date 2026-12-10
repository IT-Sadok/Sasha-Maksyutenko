using BookingSystem.Application.Models;
using BookingSystem.Application.Features.Bookings.Commands.CreateBooking;
using BookingSystem.Application.Features.Bookings.Queries.GetMyBookings;
using MediatR;
using System.Security.Claims;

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

        group.MapGet("/", async (IMediator mediator, CancellationToken cancellationToken) =>
        {
            var result = await mediator.Send(new GetMyBookingsQuery(), cancellationToken);
            return Results.Ok(result);
        });

        return app;
    }
}
