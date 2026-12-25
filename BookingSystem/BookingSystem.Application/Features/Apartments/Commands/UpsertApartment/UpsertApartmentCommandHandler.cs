
using BookingSystem.Application.Interfaces;
using BookingSystem.Application.Mapping;
using BookingSystem.Application.Models;
using BookingSystem.Domain.Entities;
using MediatR;

namespace BookingSystem.Application.Features.Apartments.Commands.UpsertApartment;

public class UpsertApartmentCommandHandler(
    IApartmentRepository apartmentRepository,
    IUserContextService userContextService)
    : IRequestHandler<UpsertApartmentCommand, ApartmentModel>
{
    public async Task<ApartmentModel> Handle(
        UpsertApartmentCommand request,
        CancellationToken cancellationToken)
    {
        var userContext = userContextService.GetUserContext();
        var existing = await apartmentRepository.GetApartmentByIdAsync(request.Id, cancellationToken);

        if (existing is null)
        {
            var apartment = await apartmentRepository.AddApartmentAsync(new Apartment
            {
                Id = request.Id,
                Name = request.Name,
                Price = request.Price,
                NumberOfRooms = request.NumberOfRooms,
                Status = request.Status,
                Metadata = request.Metadata,
                HostId = userContext.UserId
            }, cancellationToken);

            return apartment.ToModel();
        }

        if (existing.HostId != userContext.UserId)
        {
            throw new UnauthorizedAccessException("The host does not own this apartment.");
        }

        existing.Name = request.Name;
        existing.Price = request.Price;
        existing.NumberOfRooms = request.NumberOfRooms;
        existing.Status = request.Status;
        existing.Metadata = request.Metadata;

        var updatedApartment = await apartmentRepository.UpdateApartmentAsync(existing, cancellationToken);
        return updatedApartment.ToModel();
    }
}
