

using BookingSystem.Application.Models;
using MediatR;

namespace BookingSystem.Application.Features.Apartments.Queries.GetApartments;

public record GetApartmentsQuery(DateTime? Start=null, DateTime? End=null) : IRequest<IEnumerable<ApartmentModel>>;
