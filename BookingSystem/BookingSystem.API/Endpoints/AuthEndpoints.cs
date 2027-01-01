using BookingSystem.Application.Models;
using BookingSystem.Application.Features.Auth.Commands.Login;
using BookingSystem.Application.Features.Auth.Commands.Register;
using BookingSystem.Application.Features.Auth.Commands.DeleteAccount;
using BookingSystem.Application.Features.Auth.Commands.UpdateAccount;
using BookingSystem.Application.Features.Auth.Commands.Logout;
using MediatR;
using BookingSystem.API.Filters;

namespace BookingSystem.API.Endpoints;

public static class AuthEndpoints
{
    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("api/auth");

        group.MapPost("register", async(RegisterRequest registerRequest, IMediator mediator, CancellationToken cancellationToken) => {
            var result = await mediator.Send(
                new RegisterCommand(registerRequest.Name, registerRequest.Email, registerRequest.Password, registerRequest.Role),
                cancellationToken);
            if (!result.IsSuccess)
            {
                return Results.BadRequest(new { error = result.Error });
            }

            return Results.Ok(result.Value);
        }).AddEndpointFilter<ValidationFilter<RegisterRequest>>();

        group.MapPost("login", async(LoginRequest loginRequest, IMediator mediator, CancellationToken cancellationToken) => {
            var result = await mediator.Send(
                new LoginCommand(loginRequest.Email, loginRequest.Password),
                cancellationToken);
            if (!result.IsSuccess)
            {
                return Results.Json(new { error = result.Error }, statusCode: 401);
            }

            return Results.Ok(result.Value);
        }).AddEndpointFilter<ValidationFilter<LoginRequest>>();

        group.MapDelete("account", async (
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            await mediator.Send(new DeleteAccountCommand(), cancellationToken);
            return Results.NoContent();
        }).RequireAuthorization();

        group.MapPut("account", async (
            UpdateAccountRequest updateRequest,
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            var result = await mediator.Send(
                new UpdateAccountCommand(updateRequest.Name, updateRequest.Email),
                cancellationToken);

            return result.IsSuccess
                ? Results.NoContent()
                : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization();

        group.MapPost("logout", async (
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            await mediator.Send(new LogoutCommand(), cancellationToken);
            return Results.NoContent();
        }).RequireAuthorization();

        return app;
    }
}