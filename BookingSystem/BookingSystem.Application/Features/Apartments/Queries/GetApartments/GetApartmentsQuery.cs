

using BookingSystem.Application.Models;
using MediatR;

namespace BookingSystem.Application.Features.Apartments.Queries.GetApartments;

public record GetApartmentsQuery(
    DateTime? Start = null,
    DateTime? End = null,
    int Page = 1,
    int PageSize = 10) : IRequest<PagedResult<ApartmentModel>>;
