using BookingSystem.Application.Models;
using BookingSystem.Application.Interfaces;
using BookingSystem.Domain.Entities;
using MediatR;

namespace BookingSystem.Application.Features.Apartments.Commands.CreateApartment;

public class CreateApartmentCommandHandler(IApartmentRepository apartmentRepository, IUserContextService userContextService)
    : IRequestHandler<CreateApartmentCommand, ApartmentModel>
{
    public async Task<ApartmentModel> Handle(CreateApartmentCommand request, CancellationToken cancellationToken)
    {
        var userContext = userContextService.GetUserContext();
        var apartment = await apartmentRepository.AddApartmentAsync(new Apartment
        {
            Name = request.Name,
            Price = request.Price,
            NumberOfRooms = request.NumberOfRooms,
            Status = request.Status,
            HostId = userContext.UserId
        });
        return new ApartmentModel
        {
            Id = apartment.Id,
            Name = apartment.Name,
            Status = apartment.Status,
            Price = apartment.Price,
            NumberOfRooms = apartment.NumberOfRooms,
            HostId = apartment.HostId
        };
    }
}
