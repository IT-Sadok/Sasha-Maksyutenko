using BookingSystem.Application.Models;
using BookingSystem.Application.Interfaces;
using MediatR;

namespace BookingSystem.Application.Features.Apartments.Queries.GetApartments;

public class GetApartmentsQueryHandler(IApartmentRepository apartmentRepository)
    : IRequestHandler<GetApartmentsQuery, IEnumerable<ApartmentModel>>
{
    public async Task<IEnumerable<ApartmentModel>> Handle(GetApartmentsQuery request, CancellationToken cancellationToken)
    {
        if (request.Start.HasValue != request.End.HasValue)
        {
            throw new ArgumentException("Both start and end must be provided together.");
        }

        var apartments = await apartmentRepository.GetAllAsync(request.Start, request.End);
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
