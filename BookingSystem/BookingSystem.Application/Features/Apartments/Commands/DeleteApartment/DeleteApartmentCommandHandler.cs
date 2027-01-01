using BookingSystem.Application.Exceptions;
using BookingSystem.Application.Interfaces;
using MediatR;

namespace BookingSystem.Application.Features.Apartments.Commands.DeleteApartment;

public class DeleteApartmentCommandHandler(
    IApartmentRepository apartmentRepository,
    IBookingRepository bookingRepository,
    IUserContextService userContextService)
    : IRequestHandler<DeleteApartmentCommand>
{
    public async Task Handle(
        DeleteApartmentCommand request,
        CancellationToken cancellationToken)
    {
        var apartment = await apartmentRepository.GetApartmentByIdAsync(
            request.Id,
            cancellationToken);

        if (apartment is null)
        {
            throw new NotFoundException($"Apartment with id '{request.Id}' was not found.");
        }

        var userContext = userContextService.GetUserContext();
        if (apartment.HostId != userContext.UserId)
        {
            throw new UnauthorizedException("The host does not own this apartment.");
        }

        if (await bookingRepository.HasActiveBookingsAsync(request.Id, cancellationToken))
        {
            throw new ConflictException("The apartment cannot be deleted because it has active bookings.");
        }

        await apartmentRepository.DeleteAsync(apartment, cancellationToken);
    }
}
