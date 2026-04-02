using MediatR;
using TaskFlow.Application.Features.Auth.Commands.Login;
using TaskFlow.Application.Features.Auth.Commands.Register;

namespace TaskFlow.API.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/auth").WithTags("Auth");

        group.MapPost("/register", async (
            RegisterCommand command,
            IMediator mediator,
            CancellationToken ct) =>
        {
            var result = await mediator.Send(command, ct);
            return result.IsSuccess
                ? Results.Created("/api/auth/me", result.Value)
                : Results.BadRequest(new { result.Error });
        })
        .WithName("Register")
        .WithSummary("Register a new user")
        .Produces(201)
        .Produces(400);

        group.MapPost("/login", async (
            LoginCommand command,
            IMediator mediator,
            CancellationToken ct) =>
        {
            var result = await mediator.Send(command, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.Unauthorized();
        })
        .WithName("Login")
        .WithSummary("Authenticate and receive a JWT token")
        .Produces(200)
        .Produces(401);
    }
}
