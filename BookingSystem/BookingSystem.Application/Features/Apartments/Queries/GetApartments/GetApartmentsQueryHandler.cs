using BookingSystem.Application.Models;
using BookingSystem.Application.Interfaces;
using MediatR;
using BookingSystem.Application.Mapping;

namespace BookingSystem.Application.Features.Apartments.Queries.GetApartments;

public class GetApartmentsQueryHandler(IApartmentRepository apartmentRepository)
    : IRequestHandler<GetApartmentsQuery, IEnumerable<ApartmentModel>>
{
    public async Task<IEnumerable<ApartmentModel>> Handle(GetApartmentsQuery request, CancellationToken cancellationToken)
    {
        var apartments = await apartmentRepository.GetAllAsync(request.Start, request.End, cancellationToken);
        return apartments.Select(apartment => apartment.ToModel());
    }
}
