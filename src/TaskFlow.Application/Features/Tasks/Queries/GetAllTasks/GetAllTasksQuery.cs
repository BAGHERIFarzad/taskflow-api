using MediatR;
using TaskFlow.Application.Common;
using TaskFlow.Application.Common.Interfaces;
using TaskFlow.Domain.Exceptions;

namespace TaskFlow.Application.Features.Tasks.Queries.GetAllTasks;

public sealed record GetAllTasksQuery : IRequest<Result<IReadOnlyList<TaskDto>>>;

public sealed class GetAllTasksQueryHandler(
    ITaskRepository taskRepository,
    ICurrentUserService currentUser)
    : IRequestHandler<GetAllTasksQuery, Result<IReadOnlyList<TaskDto>>>
{
    public async Task<Result<IReadOnlyList<TaskDto>>> Handle(GetAllTasksQuery request, CancellationToken ct)
    {
        if (!currentUser.IsAuthenticated || currentUser.UserId is null)
            throw new UnauthorizedException();

        var tasks = await taskRepository.GetByUserIdAsync(currentUser.UserId.Value, ct);
        var dtos = (IReadOnlyList<TaskDto>)tasks.Select(t => t.ToDto()).ToList();

        return Result<IReadOnlyList<TaskDto>>.Success(dtos);
    }
}
