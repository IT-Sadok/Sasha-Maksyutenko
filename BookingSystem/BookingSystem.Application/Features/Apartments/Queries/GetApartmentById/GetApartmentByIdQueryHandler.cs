using BookingSystem.Application.Models;
using BookingSystem.Application.Interfaces;
using BookingSystem.Application.Mapping;
using MediatR;

namespace BookingSystem.Application.Features.Apartments.Queries.GetApartmentById;

public class GetApartmentByIdQueryHandler(IApartmentRepository apartmentRepository)
    : IRequestHandler<GetApartmentByIdQuery, ApartmentModel?>
{
    public async Task<ApartmentModel?> Handle(GetApartmentByIdQuery request, CancellationToken cancellationToken)
    {
        var apartment = await apartmentRepository.GetApartmentByIdAsync(request.Id, cancellationToken);
        return apartment?.ToModel();
    }
}
