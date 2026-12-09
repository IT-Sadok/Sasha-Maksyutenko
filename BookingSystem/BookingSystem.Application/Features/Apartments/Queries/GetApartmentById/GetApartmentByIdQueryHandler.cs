
using BookingSystem.Application.DTOs;
using BookingSystem.Application.Interfaces;
using MediatR;

namespace BookingSystem.Application.Features.Apartments.Queries.GetApartmentById
{
    public class GetApartmentByIdQueryHandler : IRequestHandler<GetApartmentByIdQuery, ApartmentDto?>
    {
        private readonly IApartmentRepository _apartmentRepository;
        public GetApartmentByIdQueryHandler(IApartmentRepository apartmentRepository)
        {
            _apartmentRepository = apartmentRepository;
        }
        public async Task<ApartmentDto?> Handle(GetApartmentByIdQuery request, CancellationToken cancellationToken)
        {
            var apartment = await _apartmentRepository.GetApartmentById(request.Id);
            if (apartment == null) return null;
            return new ApartmentDto
            {
                Id = apartment.Id,
                Name = apartment.Name,
                IsAvailable = apartment.IsAvailable,
                Price = apartment.Price,
                NumberOfRooms = apartment.NumberOfRooms,
                HostId = apartment.HostId,
            };
        }
    }
}
