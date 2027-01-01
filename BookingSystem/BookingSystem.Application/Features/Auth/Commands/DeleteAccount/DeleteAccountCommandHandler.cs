using BookingSystem.Application.Exceptions;
using BookingSystem.Application.Interfaces;
using MediatR;

namespace BookingSystem.Application.Features.Auth.Commands.DeleteAccount;

public class DeleteAccountCommandHandler(
    IUserService userService,
    IUserContextService userContextService,
    IBookingRepository bookingRepository,
    IApartmentRepository apartmentRepository)
    : IRequestHandler<DeleteAccountCommand>
{
    public async Task Handle(
        DeleteAccountCommand request,
        CancellationToken cancellationToken)
    {
        var userId = userContextService.GetUserContext().UserId;
        var user = await userService.FindByIdAsync(userId, cancellationToken);

        if (user is null)
        {
            throw new NotFoundException($"User with id '{userId}' was not found.");
        }

        if (await bookingRepository.HasActiveBookingsByUserAsync(userId, cancellationToken))
        {
            throw new ConflictException(
                "The account cannot be deleted because it has active bookings.");
        }

        if (await apartmentRepository.HasApartmentsWithActiveBookingsAsync(userId, cancellationToken))
        {
            throw new ConflictException(
                "The account cannot be deleted because its apartments have active bookings.");
        }

        var result = await userService.DeleteAsync(user, cancellationToken);
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                string.Join(", ", result.Errors.Select(error => error.Description)));
        }
    }
}
