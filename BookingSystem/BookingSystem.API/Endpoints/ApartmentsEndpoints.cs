using BookingSystem.Application.Models;
using BookingSystem.Application.Features.Apartments.Commands.CreateApartment;
using BookingSystem.Application.Features.Apartments.Queries.GetApartmentById;
using BookingSystem.Application.Features.Apartments.Queries.GetApartments;
using BookingSystem.Application.Features.Apartments.Queries.GetAvailableApartments;
using BookingSystem.Domain.Enums;
using MediatR;

namespace BookingSystem.API.Endpoints;

public static class ApartmentsEndpoints
{
    public static IEndpointRouteBuilder MapApartmentsEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("api/apartments");

        group.MapPost("/", async (ApartmentModel apartmentModel,IMediator mediator, CancellationToken cancellationToken) =>
        {
            var result = await mediator.Send(
                new CreateApartmentCommand(apartmentModel.Name, apartmentModel.Price, apartmentModel.NumberOfRooms, apartmentModel.Status),
                cancellationToken);
            return Results.Ok(result);
        }).RequireAuthorization();

        group.MapGet("/", async (DateTime? start, DateTime? end, IMediator mediator, CancellationToken cancellationToken) =>
        {
            if (start.HasValue != end.HasValue)
            {
                return Results.BadRequest("Both start and end must be provided together.");
            }

            var apartments = start.HasValue
                ? await mediator.Send(new GetAvailableApartmentsQuery(start.Value, end!.Value), cancellationToken)
                : await mediator.Send(new GetApartmentsQuery(), cancellationToken);
            return Results.Ok(apartments);
        });

        group.MapGet("/{id:guid}", async (Guid id, IMediator mediator, CancellationToken cancellationToken) =>
        {
            var apartment = await mediator.Send(new GetApartmentByIdQuery(id), cancellationToken);
            if (apartment == null)
            {
                return Results.NotFound();
            }
            return Results.Ok(apartment);
        });

        return app;
    }
}
