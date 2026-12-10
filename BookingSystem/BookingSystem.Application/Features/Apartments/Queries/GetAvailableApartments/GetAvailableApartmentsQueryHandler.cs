

using BookingSystem.Application.DTOs;
using BookingSystem.Application.Interfaces;
using MediatR;

namespace BookingSystem.Application.Features.Apartments.Queries.GetAvailableApartments;

public class GetAvailableApartmentsQueryHandler : IRequestHandler<GetAvailableApartmentsQuery, IEnumerable<ApartmentDto>>
{
    private readonly IApartmentRepository _apartmentRepository;
    public GetAvailableApartmentsQueryHandler(IApartmentRepository apartmentRepository)
    {
        _apartmentRepository = apartmentRepository;
    }
    public async Task<IEnumerable<ApartmentDto>> Handle(GetAvailableApartmentsQuery request, CancellationToken cancellationToken)
    {
        var apartments = await _apartmentRepository.GetAvailableApartmentsAsync(request.Start, request.End);
        return apartments.Select(apartment => new ApartmentDto
        {
            Id = apartment.Id,
            Name = apartment.Name,
            IsAvailable = apartment.IsAvailable,
            Price = apartment.Price,
            NumberOfRooms = apartment.NumberOfRooms,
            HostId = apartment.HostId,
        });
    }
}
