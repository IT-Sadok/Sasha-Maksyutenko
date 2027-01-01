using BookingSystem.Application.Common;
using BookingSystem.Application.Exceptions;
using BookingSystem.Application.Interfaces;
using MediatR;

namespace BookingSystem.Application.Features.Auth.Commands.UpdateAccount;

public class UpdateAccountCommandHandler(
    IUserService userService,
    IUserContextService userContextService)
    : IRequestHandler<UpdateAccountCommand, Result>
{
    public async Task<Result> Handle(
        UpdateAccountCommand request,
        CancellationToken cancellationToken)
    {
        if (request.Name is null && request.Email is null)
        {
            throw new ArgumentException("At least one field must be provided.");
        }

        var userId = userContextService.GetUserContext().UserId;
        var user = await userService.FindByIdAsync(userId, cancellationToken);

        if (user is null)
        {
            throw new NotFoundException($"User with id '{userId}' was not found.");
        }

        if (request.Name is not null)
        {
            user.Name = request.Name;
        }

        if (request.Email is not null)
        {
            user.Email = request.Email;
            user.UserName = request.Email;
        }

        var result = await userService.UpdateAsync(user, cancellationToken);
        return result.Succeeded
            ? Result.Success()
            : Result.Failure(string.Join(", ", result.Errors.Select(error => error.Description)));
    }
}
