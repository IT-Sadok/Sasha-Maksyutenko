using BookingSystem.Application.Models;
using BookingSystem.Application.Features.Apartments.Commands.CreateApartment;
using BookingSystem.Application.Features.Apartments.Commands.UpsertApartment;
using BookingSystem.Application.Features.Apartments.Queries.GetApartmentById;
using BookingSystem.Application.Features.Apartments.Queries.GetApartments;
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

        group.MapPut("/{id:guid}", async (
            Guid id,
            ApartmentModel apartmentModel,
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            var result = await mediator.Send(
                new UpsertApartmentCommand(
                    id,
                    apartmentModel.Name,
                    apartmentModel.Price,
                    apartmentModel.NumberOfRooms,
                    apartmentModel.Status,
                    apartmentModel.Metadata),
                cancellationToken);

            return Results.Ok(result);
        }).RequireAuthorization();

        group.MapGet("/", async (IMediator mediator, CancellationToken cancellationToken, DateTime? start = null, DateTime? end = null, int page = 1, int pageSize = 10) =>
        {
            var apartments = await mediator.Send(new GetApartmentsQuery(start, end, page, pageSize), cancellationToken);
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
