

using BookingSystem.Application.Models;
using BookingSystem.Application.Interfaces;
using MediatR;

namespace BookingSystem.Application.Features.Apartments.Queries.GetAvailableApartments;

public class GetAvailableApartmentsQueryHandler(IApartmentRepository apartmentRepository)
    : IRequestHandler<GetAvailableApartmentsQuery, IEnumerable<ApartmentModel>>
{
    public async Task<IEnumerable<ApartmentModel>> Handle(GetAvailableApartmentsQuery request, CancellationToken cancellationToken)
    {
        var apartments = await apartmentRepository.GetAvailableApartmentsAsync(request.Start, request.End);
        return apartments.Select(apartment => new ApartmentModel
        {
            Id = apartment.Id,
            Name = apartment.Name,
            Status = apartment.Status,
            Price = apartment.Price,
            NumberOfRooms = apartment.NumberOfRooms,
            HostId = apartment.HostId,
        });
    }
}
