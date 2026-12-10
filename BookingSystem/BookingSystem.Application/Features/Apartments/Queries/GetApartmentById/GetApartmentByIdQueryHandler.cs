using BookingSystem.Application.Models;
using BookingSystem.Application.Interfaces;
using MediatR;

namespace BookingSystem.Application.Features.Apartments.Queries.GetApartmentById;

public class GetApartmentByIdQueryHandler(IApartmentRepository apartmentRepository)
    : IRequestHandler<GetApartmentByIdQuery, ApartmentModel?>
{
    public async Task<ApartmentModel?> Handle(GetApartmentByIdQuery request, CancellationToken cancellationToken)
    {
        var apartment = await apartmentRepository.GetApartmentByIdAsync(request.Id);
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
