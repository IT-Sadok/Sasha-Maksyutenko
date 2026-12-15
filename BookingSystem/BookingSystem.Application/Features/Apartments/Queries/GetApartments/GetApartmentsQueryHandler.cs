using BookingSystem.Application.Models;
using BookingSystem.Application.Interfaces;
using MediatR;
using BookingSystem.Application.Mapping;

namespace BookingSystem.Application.Features.Apartments.Queries.GetApartments;

public class GetApartmentsQueryHandler(IApartmentRepository apartmentRepository)
    : IRequestHandler<GetApartmentsQuery, PagedResult<ApartmentModel>>
{
    public async Task<PagedResult<ApartmentModel>> Handle(GetApartmentsQuery request, CancellationToken cancellationToken)
    {
        var result = await apartmentRepository.GetAllAsync(
            request.Start,
            request.End,
            request.Page,
            request.PageSize,
            cancellationToken);

        return new PagedResult<ApartmentModel>(
            result.Items.Select(apartment => apartment.ToModel()),
            result.TotalCount,
            result.Page,
            result.PageSize);
    }
}
