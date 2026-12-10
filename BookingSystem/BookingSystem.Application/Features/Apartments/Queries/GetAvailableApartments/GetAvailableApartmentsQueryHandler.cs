

using BookingSystem.Application.Models;
using BookingSystem.Application.Interfaces;
using MediatR;

namespace BookingSystem.Application.Features.Apartments.Queries.GetAvailableApartments;

public class GetAvailableApartmentsQueryHandler : IRequestHandler<GetAvailableApartmentsQuery, IEnumerable<ApartmentModel>>
{
    private readonly IApartmentRepository _apartmentRepository;
    public GetAvailableApartmentsQueryHandler(IApartmentRepository apartmentRepository)
    {
        _apartmentRepository = apartmentRepository;
    }
    public async Task<IEnumerable<ApartmentModel>> Handle(GetAvailableApartmentsQuery request, CancellationToken cancellationToken)
    {
        var apartments = await _apartmentRepository.GetAvailableApartmentsAsync(request.Start, request.End);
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
