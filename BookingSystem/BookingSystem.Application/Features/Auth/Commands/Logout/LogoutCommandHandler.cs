using MediatR;

namespace BookingSystem.Application.Features.Auth.Commands.Logout;

public class LogoutCommandHandler : IRequestHandler<LogoutCommand>
{
    public Task Handle(
        LogoutCommand request,
        CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}
