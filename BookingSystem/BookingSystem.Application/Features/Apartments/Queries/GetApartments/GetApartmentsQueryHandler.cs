using BookingSystem.Application.Models;
using BookingSystem.Application.Interfaces;
using MediatR;

namespace BookingSystem.Application.Features.Apartments.Queries.GetApartments;

public class GetApartmentsQueryHandler : IRequestHandler<GetApartmentsQuery, IEnumerable<ApartmentModel>>
{
    private readonly IApartmentRepository _apartmentRepository;
    public GetApartmentsQueryHandler(IApartmentRepository apartmentRepository)
    {
        _apartmentRepository = apartmentRepository;
    }
    public async Task<IEnumerable<ApartmentModel>> Handle(GetApartmentsQuery request, CancellationToken cancellationToken)
    {
        var apartments = await _apartmentRepository.GetAllAsync();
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
