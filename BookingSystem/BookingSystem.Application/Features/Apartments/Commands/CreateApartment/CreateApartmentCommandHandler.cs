using BookingSystem.Application.DTOs;
using BookingSystem.Application.Interfaces;
using BookingSystem.Domain.Entities;
using MediatR;

namespace BookingSystem.Application.Features.Apartments.Commands.CreateApartment;

public class CreateApartmentCommandHandler : IRequestHandler<CreateApartmentCommand, ApartmentDto>
{
    private readonly IApartmentRepository _apartmentRepository;
    private readonly IUserContextService _userContextService;
    public CreateApartmentCommandHandler(IApartmentRepository apartmentRepository, IUserContextService userContextService)
    {
        _apartmentRepository = apartmentRepository;
        _userContextService = userContextService;
    }
    public async Task<ApartmentDto> Handle(CreateApartmentCommand request, CancellationToken cancellationToken)
    {
        var userContext = _userContextService.GetUserContext();
        var apartment = await _apartmentRepository.AddApartmentAsync(new Apartment
        {
            Name = request.Name,
            Price = request.Price,
            NumberOfRooms = request.NumberOfRooms,
            IsAvailable = request.IsAvailable,
            HostId = userContext.UserId
        });
        return new ApartmentDto
        {
            Id = apartment.Id,
            Name = apartment.Name,
            IsAvailable = apartment.IsAvailable,
            Price = apartment.Price,
            NumberOfRooms = apartment.NumberOfRooms,
            HostId = apartment.HostId
        };
    }
}
