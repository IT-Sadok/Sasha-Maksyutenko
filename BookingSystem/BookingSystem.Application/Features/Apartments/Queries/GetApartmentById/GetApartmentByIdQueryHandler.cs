using BookingSystem.Application.Models;
using BookingSystem.Application.Interfaces;
using MediatR;

namespace BookingSystem.Application.Features.Apartments.Queries.GetApartmentById;

public class GetApartmentByIdQueryHandler : IRequestHandler<GetApartmentByIdQuery, ApartmentModel?>
{
    private readonly IApartmentRepository _apartmentRepository;
    public GetApartmentByIdQueryHandler(IApartmentRepository apartmentRepository)
    {
        _apartmentRepository = apartmentRepository;
    }
    public async Task<ApartmentModel?> Handle(GetApartmentByIdQuery request, CancellationToken cancellationToken)
    {
        var apartment = await _apartmentRepository.GetApartmentByIdAsync(request.Id);
        return apartment == null ? null : new ApartmentModel
        {
            Id = apartment.Id,
            Name = apartment.Name,
            Status = apartment.Status,
            Price = apartment.Price,
            NumberOfRooms = apartment.NumberOfRooms,
            HostId = apartment.HostId,
        };
    }
}
