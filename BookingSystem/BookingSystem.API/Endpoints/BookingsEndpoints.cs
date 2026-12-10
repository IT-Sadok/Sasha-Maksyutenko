using BookingSystem.Application.DTOs;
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

        group.MapPost("/", async (CreateBookingDTO bookingDTO, IMediator mediator, CancellationToken cancellationToken) =>
        {
            var result = await mediator.Send(
                new CreateBookingCommand(bookingDTO.ApartmentId, bookingDTO.StartDate, bookingDTO.EndDate),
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
