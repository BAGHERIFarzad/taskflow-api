using MediatR;
using Microsoft.AspNetCore.Mvc;
using TaskFlow.Application.Features.Tasks.Commands.CreateTask;
using TaskFlow.Application.Features.Tasks.Commands.DeleteTask;
using TaskFlow.Application.Features.Tasks.Commands.UpdateTask;
using TaskFlow.Application.Features.Tasks.Queries.GetAllTasks;
using TaskFlow.Application.Features.Tasks.Queries.GetTaskById;
using TaskFlow.Domain.Enums;

namespace TaskFlow.API.Endpoints;

public static class TaskEndpoints
{
    public static void MapTaskEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/tasks")
            .WithTags("Tasks")
            .RequireAuthorization();

        group.MapGet("/", async (IMediator mediator, CancellationToken ct) =>
        {
            var result = await mediator.Send(new GetAllTasksQuery(), ct);
            return Results.Ok(result.Value);
        })
        .WithName("GetAllTasks")
        .WithSummary("Get all tasks for the authenticated user")
        .Produces(200);

        group.MapGet("/{id:guid}", async (Guid id, IMediator mediator, CancellationToken ct) =>
        {
            var result = await mediator.Send(new GetTaskByIdQuery(id), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound();
        })
        .WithName("GetTaskById")
        .WithSummary("Get a task by ID")
        .Produces(200)
        .Produces(404);

        group.MapPost("/", async (CreateTaskCommand command, IMediator mediator, CancellationToken ct) =>
        {
            var result = await mediator.Send(command, ct);
            return result.IsSuccess
                ? Results.Created($"/api/tasks/{result.Value!.Id}", result.Value)
                : Results.BadRequest(new { result.Error });
        })
        .WithName("CreateTask")
        .WithSummary("Create a new task")
        .Produces(201)
        .Produces(400);

        group.MapPut("/{id:guid}", async (
            Guid id,
            [FromBody] UpdateTaskRequest req,
            IMediator mediator,
            CancellationToken ct) =>
        {
            var command = new UpdateTaskCommand(
                id, req.Title, req.Description, req.Priority, req.Status, req.DueDate);
            var result = await mediator.Send(command, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { result.Error });
        })
        .WithName("UpdateTask")
        .WithSummary("Update an existing task")
        .Produces(200)
        .Produces(400)
        .Produces(404);

        group.MapDelete("/{id:guid}", async (Guid id, IMediator mediator, CancellationToken ct) =>
        {
            await mediator.Send(new DeleteTaskCommand(id), ct);
            return Results.NoContent();
        })
        .WithName("DeleteTask")
        .WithSummary("Delete a task")
        .Produces(204)
        .Produces(404);
    }
}

public sealed record UpdateTaskRequest(
    string Title,
    string? Description,
    TaskPriority Priority,
    TaskStatus Status,
    DateTime? DueDate
);
