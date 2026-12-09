using BookingSystem.Application.DTOs;
using BookingSystem.Application.Interfaces;
using BookingSystem.Domain.Entities;
using MediatR;

namespace BookingSystem.Application.Features.Apartments.Commands.CreateApartment
{
    public class CreateApartmentCommandHandler : IRequestHandler<CreateApartmentCommand, ApartmentDto>
    {
        private readonly IApartmentRepository _apartmentRepository;
        public CreateApartmentCommandHandler(IApartmentRepository apartmentRepository)
        {
            _apartmentRepository = apartmentRepository;
        }
        public async Task<ApartmentDto> Handle(CreateApartmentCommand request, CancellationToken cancellationToken)
        {
            var apartment = await _apartmentRepository.AddApartment(new Apartment
            {
                Name = request.Name,
                Price = request.Price,
                NumberOfRooms = request.NumberOfRooms,
                IsAvailable = request.IsAvailable,
                HostId = request.HostId     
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
}
