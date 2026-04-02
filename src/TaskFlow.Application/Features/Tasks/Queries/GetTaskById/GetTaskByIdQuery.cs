using MediatR;
using TaskFlow.Application.Common;
using TaskFlow.Application.Common.Interfaces;
using TaskFlow.Domain.Exceptions;

namespace TaskFlow.Application.Features.Tasks.Queries.GetTaskById;

public sealed record GetTaskByIdQuery(Guid Id) : IRequest<Result<TaskDto>>;

public sealed class GetTaskByIdQueryHandler(
    ITaskRepository taskRepository,
    ICurrentUserService currentUser)
    : IRequestHandler<GetTaskByIdQuery, Result<TaskDto>>
{
    public async Task<Result<TaskDto>> Handle(GetTaskByIdQuery request, CancellationToken ct)
    {
        if (!currentUser.IsAuthenticated || currentUser.UserId is null)
            throw new UnauthorizedException();

        var task = await taskRepository.GetByIdAsync(request.Id, ct)
            ?? throw new NotFoundException(nameof(TaskFlow.Domain.Entities.TaskItem), request.Id);

        if (task.UserId != currentUser.UserId.Value)
            throw new UnauthorizedException("You do not have access to this task.");

        return Result<TaskDto>.Success(task.ToDto());
    }
}
